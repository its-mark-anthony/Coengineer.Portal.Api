-- Delete Internal Supervisor and remove some permissions from roles

DELETE
FROM      [dbo].[Roles]
WHERE     [Name] = 'InternalSupervisor';

DELETE
FROM      [dbo].[RolePermissions]
WHERE     [Id] IN (
  SELECT      rp.[Id]
  FROM        [dbo].[Roles] r
  INNER JOIN  [dbo].[RolePermissions] rp
    ON        rp.[RoleId] = r.[Id]
  INNER JOIN  [dbo].[Permissions] p
    ON        p.[Id] = rp.[PermissionId]
  WHERE       r.[Name] = 'InternalUser'
              AND p.[Name] IN ('ProjectManage', 'ProjectEdit') );

DELETE
FROM      [dbo].[RolePermissions]
WHERE     [Id] IN (
  SELECT      rp.[Id]
  FROM        [dbo].[Roles] r
  INNER JOIN  [dbo].[RolePermissions] rp
    ON        rp.[RoleId] = r.[Id]
  INNER JOIN  [dbo].[Permissions] p
    ON        p.[Id] = rp.[PermissionId]
  WHERE       r.[Name] = 'InternalUser'
              AND p.[Name] IN ('ReportManage', 'ReportEdit', 'ReportView') );

DELETE
FROM      [dbo].[RolePermissions]
WHERE     [Id] IN (
  SELECT      rp.[Id]
  FROM        [dbo].[Roles] r
  INNER JOIN  [dbo].[RolePermissions] rp
    ON        rp.[RoleId] = r.[Id]
  INNER JOIN  [dbo].[Permissions] p
    ON        p.[Id] = rp.[PermissionId]
  WHERE       r.[Name] = 'InternalManager'
              AND p.[Name] IN ('RoleManage', 'RoleEdit', 'RoleView') );
