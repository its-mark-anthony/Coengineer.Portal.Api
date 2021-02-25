-- Insert Job View Permission
INSERT INTO [dbo].[Permissions] ([Id], [CreatedOn], [CreatorId], [CreatedBy], [UpdatedOn], [UpdaterId], [UpdatedBy], [Name], [Description], [Code])
VALUES (NEWID(), 
    CAST(GETDATE() AS datetimeoffset(7)), 
    (SELECT [Id] FROM [dbo].[Users] WHERE [Email]='ce-admin@coengineer.com.au'), 
    (SELECT CONCAT(FirstName, ' ', LastName) FROM [dbo].[Users] WHERE [Email]='ce-admin@coengineer.com.au'), 
    NULL, NULL, NULL, 'JobView', 'Can View Job Notifications', 33);

-- Assign Job View Permission to all Roles
INSERT INTO [dbo].[RolePermissions] ([RoleId], [PermissionId], [Id], [CreatedOn], [CreatorId], [CreatedBy], [UpdatedOn], [UpdaterId], [UpdatedBy])
SELECT Roles.Id, 
    (SELECT [Id] FROM [dbo].[Permissions] WHERE [Name] = 'JobView'), 
    NEWID(), 
    CAST(GETDATE() AS datetimeoffset(7)), 
    (SELECT [Id] FROM [dbo].[Users] WHERE [Email]='ce-admin@coengineer.com.au'), 
    (SELECT CONCAT(FirstName, ' ', LastName) FROM [dbo].[Users] WHERE [Email]='ce-admin@coengineer.com.au'), 
    NULL, NULL, NULL FROM Roles;
