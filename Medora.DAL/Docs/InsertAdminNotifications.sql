USE [MedxServices]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- Only run this SP if you are installing MedX for the first time, or have a new DB.
CREATE PROCEDURE InsertAdminNotifications
AS
BEGIN
    SET NOCOUNT ON;

    -- Delete old admin-specific notifications
    DELETE FROM UserNotifications
    WHERE CreatedAt < GETUTCDATE()
    AND IsAdmin = 1;

    -- Insert admin-specific notifications with manually generated Ids
    INSERT INTO UserNotifications (Id, ApplicationUserId, NotificationId, IsAdmin, CreatedAt, IsDeleted)
    SELECT 
        NEWID(), -- Generate a unique GUID for the Id column
        Id AS ApplicationUserId, 
        NotificationId, 
        1 AS IsAdmin, 
        GETUTCDATE() AS CreatedAt,
        0 AS IsDeleted
    FROM (
        SELECT Id, '5f13a1ec-7498-47ac-94c3-1c4706fc1e10' AS NotificationId FROM [MedxServices].[identity].[Users] WHERE IsAdmin = 1
        UNION ALL
        SELECT Id, '48e15b52-2918-444a-b588-2c265a4c919f' FROM [MedxServices].[identity].[Users] WHERE IsAdmin = 1
        UNION ALL
        SELECT Id, 'df35aa5f-f3d9-4e72-b341-c6cb7776d498' FROM [MedxServices].[identity].[Users] WHERE IsAdmin = 1
        UNION ALL
        SELECT Id, '7deb5e68-d36d-4dca-8d44-d899d4f5f15c' FROM [MedxServices].[identity].[Users] WHERE IsAdmin = 1
    ) AS AdminNotifications;
END;



