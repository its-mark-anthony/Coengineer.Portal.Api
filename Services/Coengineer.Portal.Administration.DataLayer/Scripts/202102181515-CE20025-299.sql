-- Create Approvers for Users with Approval Permission
INSERT INTO [dbo].[Approvers] ([Id], [CreatedOn], [CreatorId], [CreatedBy], [UserId])
SELECT    NEWID(),
          CONVERT(DATETIME2, GETUTCDATE(), 126),
          (SELECT [Id] FROM [dbo].[Users] WHERE [Email] = 'ce-admin@coengineer.com.au'),
          'Administrator Coengineer',
           u.[Id]
FROM        [dbo].[Users] u
INNER JOIN  [dbo].[UserRoles] ur
  ON        ur.[UserId] = u.[Id]
WHERE       ur.[RoleId] IN (
  SELECT      DISTINCT r.[Id]
  FROM        [dbo].[Roles] r
  INNER JOIN  [dbo].[RolePermissions] rp
    ON        rp.[RoleId] = r.[Id]
  INNER JOIN  [dbo].[Permissions] p
    ON        p.[Id] = rp.[PermissionId]
  WHERE       p.[Name] IN ('ApproverView', 'ApproverEdit', 'TimesheetManage', 'TimeoffManage')
) AND u.[Id] NOT IN (
  SELECT      [UserId]
  FROM        [dbo].[Approvers]
);
