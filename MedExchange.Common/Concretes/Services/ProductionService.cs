namespace MedExchange.Common.Concretes.Services
{
    public static class ProductionService
    {
        public static async Task EncryptExistingIdentityData(IApplicationBuilder app)
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                var serviceProvider = serviceScope.ServiceProvider;

                var dataProtectionProvider = serviceProvider.GetRequiredService<IDataProtectionProvider>();
                var dataProtector = dataProtectionProvider.CreateProtector("MedExchange.BAL.IdentificationService");

                var identification = serviceProvider.GetRequiredService<IBaseUnitOfWork<Identifications>>();
                var existingIdentityData = await identification.ReadRecordsByExpressionAsync(i => i.CreatedAt < DateTime.UtcNow);

                foreach (var identityData in existingIdentityData)
                {
                    if (identityData.IdentityImageId != null && Guid.TryParse(identityData.IdentityImageId.ToString(), out _))
                        identityData.IdentityImageId = dataProtector.Protect(identityData.IdentityImageId);
                    if (identityData.SelfieImageId != null && Guid.TryParse(identityData.SelfieImageId.ToString(), out _))
                        identityData.SelfieImageId = dataProtector.Protect(identityData.SelfieImageId);
                }
                await identification.UpdateRangeAsync(existingIdentityData);
            }
        }

        public static async Task<int> EncryptOldProviderVerification(IDataProtector dataProtector, IBaseUnitOfWork<FileDetails> fileDetailsUnitOfWork)
        {
            var encryptedFileCount = 0;
            var files = await fileDetailsUnitOfWork.ReadRecordsByExpressionAsync(fd => fd.FilePropertyName == FilePropertyName.Passport || fd.FilePropertyName == FilePropertyName.DriverLicense || fd.FilePropertyName == FilePropertyName.Selfie);

            foreach (var file in files)
            {
                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), file.FilePath);

                if (!File.Exists(fullPath))
                    continue;

                try
                {
                    // Read file bytes
                    byte[] fileBytes = await File.ReadAllBytesAsync(fullPath);

                    try
                    {
                        _ = dataProtector.Unprotect(fileBytes); // If this succeeds, the file is already encrypted
                        Console.WriteLine($"Skipping already encrypted file: {fullPath}");
                        continue;
                    }
                    catch
                    {
                        // Encrypt file bytes
                        byte[] encryptedBytes = dataProtector.Protect(fileBytes);

                        // Overwrite the file with encrypted data
                        await File.WriteAllBytesAsync(fullPath, encryptedBytes);

                        encryptedFileCount++;
                    }
                    
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error encrypting file {fullPath}: {ex.Message}");
                    continue;
                }
            }
            
            return encryptedFileCount;
        }

        public static async Task CreatingServiceBillableItemsRecords(IApplicationBuilder app)
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                var serviceProvider = serviceScope.ServiceProvider;
                var serviceUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<Entities.Services>>();
                var billableItemsUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<BillableItems>>();
                var serviceBillableItemsUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<ServiceBillableItems>>();

                var servicesWithNoBillableJsons = await serviceUnitOfWork.GetSelectedColumnsByConditionToListAsync(s => !s.ServiceBillableItems.Any(), s => new { s.ServiceJson, s.Id });
                foreach (var service in servicesWithNoBillableJsons)
                {
                    if (!string.IsNullOrEmpty(service.ServiceJson))
                    {
                        var jsonObject = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(service.ServiceJson);

                        var billables = jsonObject?.generalInfo?.billables;
                        if (billables != null)
                        {
                            foreach (var billable in billables)
                            {
                                if (billable.id is not null)
                                {
                                    var billableId = (Guid)billable.id;
                                    var billableExists = await billableItemsUnitOfWork
                                        .IsRecordExistByExpressionAsync(b => b.Id == billableId);
                                    if (billableExists)
                                    {
                                        var serviceBillableItem = new ServiceBillableItems
                                        {
                                            ServiceId = service.Id,
                                            BillableItemId = billable.id,
                                            IsDefault = true
                                        };
                                        await serviceBillableItemsUnitOfWork.CreateAsync(serviceBillableItem);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public static async Task RemoveEntityPrincipalAddressFromServices(IApplicationBuilder app)
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                var serviceProvider = serviceScope.ServiceProvider;
                var serviceUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<Entities.Services>>();
                var addressesUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<Addresses>>();
                var locationsUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<Locations>>();
                var entityUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<Entity>>();
                var serviceLocationsUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<ServiceLocations>>();

                var systemEntities = await entityUnitOfWork.GetSelectedColumnsByConditionToListAsync(e => e.EntityPrincipalAddressId != null, e => new { e.EntityPrincipalAddressId, e.Id, e.Name });

                foreach (var entity in systemEntities)
                {
                    var entityPrincipalAddressId = entity.EntityPrincipalAddressId;
                    var entityPrincipalAddress = await addressesUnitOfWork.ReadByIdAsync(entityPrincipalAddressId);
                    var entityPrincipalLocationId = await locationsUnitOfWork.GetSelectedColumnsByCondition(l => l.AddressId == entityPrincipalAddressId, l => l.Id);

                    var entityServices = await serviceUnitOfWork.GetSelectedColumnsByConditionToListAsync(s => s.EntityId == entity.Id, s => s);

                    bool needNewAddressAndLocation = false;
                    foreach (var service in entityServices)
                    {
                        if (!string.IsNullOrEmpty(service.ServiceJson) && service.ServiceJson.Contains(entityPrincipalLocationId.ToString()))
                        {
                            needNewAddressAndLocation = true;
                            break;
                        }
                    }

                    if (needNewAddressAndLocation)
                    {
                        var mainAddress = new Addresses()
                        {
                            LineOne = entityPrincipalAddress.LineOne,
                            LineTwo = entityPrincipalAddress.LineTwo,
                            State = entityPrincipalAddress.State,
                            City = entityPrincipalAddress.City,
                            ZipCode = entityPrincipalAddress.ZipCode,
                        };
                        var createdAddress = await addressesUnitOfWork.CreateAsync(mainAddress);
                        var createdLocation = await locationsUnitOfWork.CreateAsync(
                            new Locations()
                            {
                                AddressId = createdAddress.Id,
                                Name = $"{entity.Name} - Main Location",
                                EntityId = entity.Id,
                                IsEnabled = true
                            });

                        foreach (var service in entityServices)
                        {
                            if (!string.IsNullOrEmpty(service.ServiceJson) && service.ServiceJson.Contains(entityPrincipalLocationId.ToString()))
                            {
                                service.ServiceJson = service.ServiceJson.Replace(entityPrincipalLocationId.ToString(), createdLocation.Id.ToString());
                                await serviceUnitOfWork.UpdateAsync(service);
                            }
                        }

                        var servicesLocation = await serviceLocationsUnitOfWork.ReadRecordsByExpressionAsync(sl => sl.LocationId == entityPrincipalLocationId);
                        if (servicesLocation.Count > 0)
                        {
                            var newServicesLocations = servicesLocation.Select(sl =>
                            {
                                return new ServiceLocations
                                {
                                    ServiceId = sl.ServiceId,
                                    LocationId = createdLocation.Id,
                                    IsDefault = sl.IsDefault,
                                    IsEnabled = sl.IsEnabled
                                };
                            }).ToList();
                            await serviceLocationsUnitOfWork.DeleteRecordByExpression(sl => sl.LocationId == entityPrincipalLocationId);
                            await serviceLocationsUnitOfWork.AddRangeAsync(newServicesLocations);
                        }
                    }
                }
            }
        }

        public static async Task CreateNotificationsRecords(IApplicationBuilder app)
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                var serviceProvider = serviceScope.ServiceProvider;
                var userNotificationUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<UserNotifications>>();
                var entityUserNotificationsUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<EntityUserNotifications>>();
                var notificationsUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<Notifications>>();
                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var identificationUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<Identifications>>();
                var entityUsersUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<EntityUsers>>();

                await userNotificationUnitOfWork
                    .DeleteRecordByExpression(un => un.CreatedAt < DateTime.UtcNow);
                var users = await
                    userManager
                    .Users
                    .Select(u => new { Id = u.Id, IsAdmin = u.IsAdmin })
                    .ToListAsync();
                var userNotifications = new List<UserNotifications>();

                foreach (var user in users)
                {
                    userNotifications.Add(new UserNotifications
                    {
                        ApplicationUserId = user.Id,
                        NotificationId = Guid.Parse("eafeb749-da5a-41a3-a7a6-ba1e59203584"),
                    });

                    userNotifications.Add(new UserNotifications
                    {
                        ApplicationUserId = user.Id,
                        NotificationId = Guid.Parse("8c1c5659-feb8-4be0-bdbb-54c8639a5949"),
                    });

                    if (await identificationUnitOfWork
                        .IsRecordExistByExpressionAsync(i => i.ApplicationUserId == user.Id && i.ModelType == EntityType.Individual))
                    {
                        userNotifications.Add(new UserNotifications
                        {
                            ApplicationUserId = user.Id,
                            NotificationId = Guid.Parse("ccc12a57-5af1-4124-b06a-4bc3cdd1ee64"),
                        });

                        userNotifications.Add(new UserNotifications
                        {
                            ApplicationUserId = user.Id,
                            NotificationId = Guid.Parse("a27f48d2-02c8-447e-894f-6557bb382fd0"),
                        });
                    }

                    if (user.IsAdmin)
                    {
                        userNotifications.Add(new UserNotifications
                        {
                            ApplicationUserId = user.Id,
                            NotificationId = Guid.Parse("5f13a1ec-7498-47ac-94c3-1c4706fc1e10"),
                            IsAdmin = true
                        });

                        userNotifications.Add(new UserNotifications
                        {
                            ApplicationUserId = user.Id,
                            NotificationId = Guid.Parse("48e15b52-2918-444a-b588-2c265a4c919f"),
                            IsAdmin = true
                        });

                        userNotifications.Add(new UserNotifications
                        {
                            ApplicationUserId = user.Id,
                            NotificationId = Guid.Parse("df35aa5f-f3d9-4e72-b341-c6cb7776d498"),
                            IsAdmin = true
                        });

                        userNotifications.Add(new UserNotifications
                        {
                            ApplicationUserId = user.Id,
                            NotificationId = Guid.Parse("7deb5e68-d36d-4dca-8d44-d899d4f5f15c"),
                            IsAdmin = true
                        });
                    }
                }

                await userNotificationUnitOfWork
                    .AddRangeAsync(userNotifications);

                await entityUserNotificationsUnitOfWork
                    .DeleteRecordByExpression(un => un.CreatedAt < DateTime.UtcNow);
                var entityUserNotifications = new List<EntityUserNotifications>();

                var entityUsers = await
                    entityUsersUnitOfWork
                    .GetSelectedColumnsByConditionToListAsync(eu => eu.IsEnabled == true,
                    eu => new { eu.Id, UserId = eu.ApplicationUserId, IsOwner = eu.IsOwner });

                foreach (var entityUser in entityUsers)
                {
                    entityUserNotifications.Add(new EntityUserNotifications
                    {
                        EntityUserId = entityUser.Id,
                        NotificationId = Guid.Parse("f1d9becb-e1b4-4639-b84f-b98609ba1a23"),
                    });

                    entityUserNotifications.Add(new EntityUserNotifications
                    {
                        EntityUserId = entityUser.Id,
                        NotificationId = Guid.Parse("79ef6224-0c7a-4eff-9d59-4c66cd4d7ba1"),
                    });

                    entityUserNotifications.Add(new EntityUserNotifications
                    {
                        EntityUserId = entityUser.Id,
                        NotificationId = Guid.Parse("e2f7d5d1-579e-4ae0-804f-90de0c74a506"),
                    });

                    if (entityUser.IsOwner)
                    {
                        var entityType = await entityUsersUnitOfWork
                       .GetSelectedColumnsByCondition(eu => eu.Id == entityUser.Id, eu => eu.Entity.EntityType);
                        if (entityType == EntityType.Group)
                        {
                            entityUserNotifications.Add(new EntityUserNotifications
                            {
                                EntityUserId = entityUser.Id,
                                NotificationId = Guid.Parse("14e497a9-c496-4445-a5fd-f0b75836a3fa"),
                            });

                            entityUserNotifications.Add(new EntityUserNotifications
                            {
                                EntityUserId = entityUser.Id,
                                NotificationId = Guid.Parse("22de5e9a-c9ae-40aa-9651-fea342ea94cc"),
                            });
                        }

                        entityUserNotifications.Add(new EntityUserNotifications
                        {
                            EntityUserId = entityUser.Id,
                            NotificationId = Guid.Parse("b5846060-25bf-4664-9a64-7850e5e0ecd1"),
                        });

                        entityUserNotifications.Add(new EntityUserNotifications
                        {
                            EntityUserId = entityUser.Id,
                            NotificationId = Guid.Parse("975dbd04-8fac-43f8-a643-21f05751cba3"),
                        });
                    }

                    var checkUserHasIndividual = await identificationUnitOfWork
                                        .IsRecordExistByExpressionAsync(i => i.ApplicationUserId == entityUser.UserId
                                        && i.ModelType == EntityType.Individual);
                    if (checkUserHasIndividual)
                    {
                        entityUserNotifications.Add(new EntityUserNotifications
                        {
                            EntityUserId = entityUser.Id,
                            NotificationId = Guid.Parse("d48ecfe0-8bb6-4eeb-a987-ec64575cb221"),
                        });

                        entityUserNotifications.Add(new EntityUserNotifications
                        {
                            EntityUserId = entityUser.Id,
                            NotificationId = Guid.Parse("7a09be8c-b053-482f-857c-eb30be0c7816"),
                        });
                    }
                }

                await entityUserNotificationsUnitOfWork
                    .AddRangeAsync(entityUserNotifications);
            }
        }

        public static async Task<int> MovePublicResources(IWebHostEnvironment webHostEnvironment, IBaseUnitOfWork<FileDetails> fileDetailsUnitOfWork)
        {
            var movedFileCount = 0;
            var files = await fileDetailsUnitOfWork.ReadRecordsByExpressionAsync(fd => fd.FilePropertyName != FilePropertyName.UserImage && fd.FilePropertyName != FilePropertyName.EntityLogo);

            foreach (var file in files)
            {
                var wwwRootResourcesPath = Path.Combine(webHostEnvironment.WebRootPath, file.FilePath);
                var projectResourcesPath = Path.Combine(Directory.GetCurrentDirectory(), "Resources");

                if (!Directory.Exists(projectResourcesPath))
                    Directory.CreateDirectory(projectResourcesPath);

                var destinationPath = Path.Combine(projectResourcesPath, file.FilePath.Replace("Resources\\", ""));

                if (File.Exists(wwwRootResourcesPath))
                {
                    File.Move(wwwRootResourcesPath, destinationPath);
                    movedFileCount++;
                }
            }

            return movedFileCount;
        }

        public static async Task MakeExistedUsersConfirmedWithRegistrationCode(IApplicationBuilder app)
        {
            using var serviceScope = app.ApplicationServices.CreateScope();
            var serviceProvider = serviceScope.ServiceProvider;
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var registrationCode = serviceProvider.GetRequiredService<IBaseUnitOfWork<RegisterationCode>>();
            var authService = serviceProvider.GetRequiredService<IAuthService>();
            var invitationUnitOfWork = serviceProvider.GetRequiredService<IBaseUnitOfWork<Invitations>>();
            var users = await userManager.Users.ToListAsync();
            var allCodes = await registrationCode.ReadAsync();
            //select all users that have registration code
            var userIds = users.Where(u => u.IsAdmin == false).Select(u => u.Id).ToList();
            var invitedUsers = await invitationUnitOfWork.GetSelectedColumnsByConditionToListAsync(i => i.InvitedUserEmail!=null && i.ApplicationUserId!=null , i => i.ApplicationUserId);
            var confirmedUsers = allCodes.Where(c => userIds.Contains(c.UserId)).ToList();
            var confirmedUserIds = confirmedUsers.Select(c => c.UserId);
            var excludedUserIds = confirmedUsers.Any()
                ? confirmedUserIds.Union(invitedUsers)
                : invitedUsers;

            var usersToProcess = userIds.Except(excludedUserIds).ToList();
            var codes = new List<RegisterationCode>();
            var unUsedCodes = allCodes.Where(r => r.IsUsed == false).ToList();
            if (unUsedCodes.Any())
            {
                var toRemove = new List<string>();
                foreach (var(unUsedCode, userId) in unUsedCodes.Zip(usersToProcess))

                {
                    unUsedCode.IsUsed = true;
                    unUsedCode.UsedAt = DateTime.UtcNow;
                    unUsedCode.UserId = userId;
                    codes.Add(unUsedCode);
                    toRemove.Add(userId);
                }
                usersToProcess.RemoveAll(userId => toRemove.Contains(userId));
                await registrationCode.UpdateRangeAsync(codes);
                codes.Clear();
            }
            // Generate registration codes for each user
            foreach (var userId in usersToProcess)
            {
                codes.Add( new RegisterationCode
                {
                    Code = await authService.CreateUniqueCode(),
                    IsUsed = true,
                    UsedAt = DateTime.UtcNow,
                    UserId = userId
                });
            }
            await registrationCode.AddRangeAsync(codes);
        }
    }
}