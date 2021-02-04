-- Insert General Setting Manage Permission and assign them to System Admin, Internal Admin and Manager Roles
INSERT INTO [dbo].[Permissions] ([Id], [CreatedOn], [CreatorId], [CreatedBy], [UpdatedOn], [UpdaterId], [UpdatedBy], [Name], [Description], [Code])
VALUES (NEWID(), CAST(GETDATE() AS datetimeoffset(7)), NULL, NULL, NULL, NULL, NULL, 'GeneralSettingManage', 'Can Manage General Settings', 32);

INSERT INTO [dbo].[RolePermissions] ([RoleId], [PermissionId], [Id], [CreatedOn], [CreatorId], [CreatedBy], [UpdatedOn], [UpdaterId], [UpdatedBy])
VALUES (
  (SELECT [Id] FROM [dbo].[Roles] WHERE [Name] = 'SystemAdministrator'),
  (SELECT [Id] FROM [dbo].[Permissions] WHERE [Name] = 'GeneralSettingManage'),
  NEWID(), CAST(GETDATE() AS datetimeoffset(7)), NULL, NULL, NULL, NULL, NULL);

INSERT INTO [dbo].[RolePermissions] ([RoleId], [PermissionId], [Id], [CreatedOn], [CreatorId], [CreatedBy], [UpdatedOn], [UpdaterId], [UpdatedBy])
VALUES (
  (SELECT [Id] FROM [dbo].[Roles] WHERE [Name] = 'InternalAdministrator'),
  (SELECT [Id] FROM [dbo].[Permissions] WHERE [Name] = 'GeneralSettingManage'),
  NEWID(), CAST(GETDATE() AS datetimeoffset(7)), NULL, NULL, NULL, NULL, NULL);

INSERT INTO [dbo].[RolePermissions] ([RoleId], [PermissionId], [Id], [CreatedOn], [CreatorId], [CreatedBy], [UpdatedOn], [UpdaterId], [UpdatedBy])
VALUES (
  (SELECT [Id] FROM [dbo].[Roles] WHERE [Name] = 'InternalManager'),
  (SELECT [Id] FROM [dbo].[Permissions] WHERE [Name] = 'GeneralSettingManage'),
  NEWID(), CAST(GETDATE() AS datetimeoffset(7)), NULL, NULL, NULL, NULL, NULL);
