namespace MedExchange.BAL.Domains.TemplateVariable.Concretes.Services
{
    public class TemplateVariablesService : ITemplateVariablesService
    {
        private readonly ITemplateVariablesUnitOfWork _templateVariablesUnitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IGenericService _genericService;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        public TemplateVariablesService(ITemplateVariablesUnitOfWork templateVariablesUnitOfWork, ICurrentUser currentUser, IGenericService genericService, IEntityUnitOfWork entityUnitOfWork)
        {
            _templateVariablesUnitOfWork = templateVariablesUnitOfWork;
            _currentUser = currentUser;
            _genericService = genericService;
            _entityUnitOfWork = entityUnitOfWork;
        }

        public async Task<OneOf<List<TemplateVariablesForReadDto>,Response>> GetAllVariablesAsync(Guid entityId)
        {
                var entity = await _entityUnitOfWork.ReadRecordByExpressionAsync(e => e.Id == entityId);
                if (entity is null)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Entity));

                var variables = await _templateVariablesUnitOfWork.GetAllVariablesAsync(entityId);

                // Add practice information as template variables
                var practiceVariables = CreatePracticeVariables(entity, entityId);
                variables.AddRange(practiceVariables);

                return variables;
        }

        public async Task<OneOf<TemplateVariablesForReadDto, Response>> AddVariableAsync(TemplateVariablesForCreateDto dto)
        {
            var entityId = Guid.Parse(_currentUser.GetEntityId());

            var validationResponse = await ValidateTemplateVariableKeyAsync(dto.Key, dto.Value, entityId);
            if (validationResponse != null)
                return validationResponse;

            var variable = new TemplateVariables
            {
                Id = Guid.NewGuid(),
                Key = dto.Key,
                Value = dto.Value,
                EntityId = entityId,
                IsSystem = false,
            };

            var createdVariable = await _templateVariablesUnitOfWork.CreateAsync(variable);

            if (createdVariable is null)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrong);
            }

            return new TemplateVariablesForReadDto
            {
                Id = createdVariable.Id,
                Key = createdVariable.Key,
                Value = createdVariable.Value,
                EntityId = createdVariable.EntityId
            };
        }

        public async Task<OneOf<TemplateVariablesForReadDto, Response>> UpdateVariableAsync(Guid id, TemplateVariablesForUpdateDto dto)
        {
            var entityId = Guid.Parse(_currentUser.GetEntityId());

            var variable = await _templateVariablesUnitOfWork.ReadRecordByExpressionAsync(tv => tv.EntityId == entityId && tv.Id == id);
            if (variable == null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.TemplateVariable));

            var validationResponse = await ValidateTemplateVariableKeyAsync(dto.Key, dto.Value, entityId, id);
            if (validationResponse != null)
                return validationResponse;

            variable.Key = dto.Key;
            variable.Value = dto.Value;

            var updatedVariable = await _templateVariablesUnitOfWork.UpdateAsync(variable);

            if (updatedVariable is null)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrong);
            }

            return new TemplateVariablesForReadDto
            {
                Id = updatedVariable.Id,
                Key = updatedVariable.Key,
                Value = updatedVariable.Value,
                EntityId = updatedVariable.EntityId
            };
        }

        public async Task<Response> DeleteVariableAsync(Guid id)
        {
            var entityId = Guid.Parse(_currentUser.GetEntityId());

            var variable = await _templateVariablesUnitOfWork.ReadRecordByExpressionAsync(tv => tv.EntityId == entityId && tv.Id == id);
            if (variable == null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.TemplateVariable));

            var deleted = await _templateVariablesUnitOfWork.DeleteAsync(id);

            if (deleted is null)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrong);
            }
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Deleted(ResponseMessages.TemplateVariable));
        }

        private async Task<Response?> ValidateTemplateVariableKeyAsync(string key, string value, Guid entityId, Guid? excludeId = null)
        {
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(value))
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrong);
            }

            var reservedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "practice.name",
                "practice.supportContact.name",
                "practice.supportContact.phone",
                "practice.supportContact.email",
                "system.date",
                "system.timestamp",
                "order.orderingprovider.name",
                "order.orderprovider.npi"
            };

            var trimmedKey = key.Trim();

            if (reservedKeys.Contains(trimmedKey.ToLower()))
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ReservedTemplateVariableKey);
            }

            if (trimmedKey.StartsWith("%{") || trimmedKey.EndsWith("}"))
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidVariableKey);
            }

            if (!Regex.IsMatch(trimmedKey, @"^[A-Za-z0-9._-]+$"))
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidVariableKey);
            }

            var existing = await _templateVariablesUnitOfWork.ReadRecordByExpressionAsync(
                tv => tv.EntityId == entityId && tv.Key.ToLower().Trim() == trimmedKey.ToLower() &&
                      (!excludeId.HasValue || tv.Id != excludeId.Value));

            if (existing != null)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.TemplateVariableKeyAlreadyExists);
            }

            return null;
        }

        private static List<TemplateVariablesForReadDto> CreatePracticeVariables(Entity entity, Guid entityId)
        {
            return new List<TemplateVariablesForReadDto>
            {
                new()
                {
                    Id = Guid.Empty,
                    Key = "practice.name",
                    Value = entity.Name ?? string.Empty,
                    EntityId = entityId,
                    IsReadOnly = true
                },
                new()
                {
                    Id = Guid.Empty,
                    Key = "practice.supportcontact.name",
                    Value = entity.TechnicalSupportName ?? string.Empty,
                    EntityId = entityId,
                    IsReadOnly = true
                },
                new()
                {
                    Id = Guid.Empty,
                    Key = "practice.supportcontact.phone",
                    Value = entity.TechnicalSupportPhoneNumber ?? string.Empty,
                    EntityId = entityId,
                    IsReadOnly = true
                },
                new()
                {
                    Id = Guid.Empty,
                    Key = "practice.supportcontact.email",
                    Value = entity.TechnicalSupportEmail ?? string.Empty,
                    EntityId = entityId,
                    IsReadOnly = true
                }
            };
        }

    }
}
