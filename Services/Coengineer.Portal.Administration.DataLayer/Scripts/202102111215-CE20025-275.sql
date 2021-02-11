-- Create Settings for existing Companies and Users, add UserEdit for Timesheet and Time-off User Roles
BEGIN
  DECLARE @CompanyId UNIQUEIDENTIFIER,
          @UserId UNIQUEIDENTIFIER;

  DECLARE companies_cursor CURSOR FOR
  SELECT  [Id]
  FROM    [dbo].[Companies];

  OPEN companies_cursor
  FETCH NEXT FROM companies_cursor INTO @CompanyId;
  WHILE @@FETCH_STATUS = 0
  BEGIN
    DECLARE @CompanySettingCategoryId UNIQUEIDENTIFIER = NEWID(),
            @SettingCategoryIdForCompany UNIQUEIDENTIFIER = NEWID();

    INSERT INTO [dbo].[SettingCategories] ([Id], [CreatedOn], [Name], [Description], [DisplayOrder])
    VALUES(@SettingCategoryIdForCompany, CONVERT(DATETIME2, GETUTCDATE(), 126), 'Timesheet Settings', 'Settings related to timesheet entry', 1);

    INSERT INTO [dbo].[CompanySettingCategories] ([Id], [CreatedOn], [CompanyId], [SettingCategoryId])
    VALUES (@CompanySettingCategoryId, CONVERT(DATETIME2, GETUTCDATE(), 126), @CompanyId, @SettingCategoryIdForCompany);

    INSERT INTO [dbo].[Settings] ([Id], [CreatedOn], [SettingCategoryId], [DisplayOrder], [Code], [Name], [Description], [Type], [Value])
    VALUES(NEWID(), CONVERT(DATETIME2, GETUTCDATE(), 126), @SettingCategoryIdForCompany, 1, 'company.timesheet.overdue-status', 'Timesheet Overdue Offset Days', 'Offset days past the timesheet week to consider a timesheet as overdued', 2, '0');
    INSERT INTO [dbo].[Settings] ([Id], [CreatedOn], [SettingCategoryId], [DisplayOrder], [Code], [Name], [Description], [Type], [Value])
    VALUES(NEWID(), CONVERT(DATETIME2, GETUTCDATE(), 126), @SettingCategoryIdForCompany, 2, 'company.timesheet.week-sunday-start', 'Start Week as Sunday', 'Sets Sunday as the first day of the week', 7, 'False');
    INSERT INTO [dbo].[Settings] ([Id], [CreatedOn], [SettingCategoryId], [DisplayOrder], [Code], [Name], [Description], [Type], [Value])
    VALUES(NEWID(), CONVERT(DATETIME2, GETUTCDATE(), 126), @SettingCategoryIdForCompany, 3, 'company.timesheet.24h-format', 'Use 24 Hours Format', 'Uses 24 hours format', 7, 'False');
    INSERT INTO [dbo].[Settings] ([Id], [CreatedOn], [SettingCategoryId], [DisplayOrder], [Code], [Name], [Description], [Type], [Value]) 
    VALUES(NEWID(), CONVERT(DATETIME2, GETUTCDATE(), 126), @SettingCategoryIdForCompany, 4, 'company.timesheet.incomplete-time-warning', 'Incomplete Timesheet Total Hours Warning', 'Warns user when submitting a timesheet with less that the required total hours per week', 7, 'False');

    FETCH NEXT FROM companies_cursor  INTO @CompanyId;
  END

  CLOSE companies_cursor;
  DEALLOCATE companies_cursor;

  DECLARE user_cursor CURSOR FOR
  SELECT  [Id]
  FROM    [dbo].[Users];

  OPEN user_cursor
  FETCH NEXT FROM user_cursor INTO @UserId;
  WHILE @@FETCH_STATUS = 0
  BEGIN
    DECLARE @UserSettingCategoryId UNIQUEIDENTIFIER = NEWID(),
            @SettingCategoryIdForUser UNIQUEIDENTIFIER = NEWID();

    INSERT INTO [dbo].[SettingCategories] ([Id], [CreatedOn], [Name], [Description], [DisplayOrder])
    VALUES(@SettingCategoryIdForUser, CONVERT(DATETIME2, GETUTCDATE(), 126), 'Email Notification', 'Settings to turn on or off email notifications', 1);

    INSERT INTO [dbo].[UserSettingCategories] ([Id], [CreatedOn], [UserId], [SettingCategoryId])
    VALUES (@UserSettingCategoryId, CONVERT(DATETIME2, GETUTCDATE(), 126), @UserId, @SettingCategoryIdForUser);

    INSERT INTO [dbo].[Settings] ([Id], [CreatedOn], [SettingCategoryId], [DisplayOrder], [Code], [Name], [Description], [Type], [Value])
    VALUES(NEWID(), CONVERT(DATETIME2, GETUTCDATE(), 126), @SettingCategoryIdForUser, 1, 'user.notification-email.timesheet', 'Timesheet Notification', 'Receive notification on your registered email when timesheet is overdued', 7, 'False');
    INSERT INTO [dbo].[Settings] ([Id], [CreatedOn], [SettingCategoryId], [DisplayOrder], [Code], [Name], [Description], [Type], [Value])
    VALUES(NEWID(), CONVERT(DATETIME2, GETUTCDATE(), 126), @SettingCategoryIdForUser, 2, 'user.notification-email.timeoff', 'Timeoff Notification', 'Receive notification on your registered email when timeoff is approved/rejected', 7, 'False');

    FETCH NEXT FROM user_cursor INTO @UserId;
  END;

  CLOSE user_cursor;
  DEALLOCATE user_cursor;

  INSERT INTO [dbo].[RolePermissions] ([RoleId], [PermissionId], [Id], [CreatedOn])
    VALUES ((SELECT [Id] FROM [dbo].[Roles] WHERE [Name] = 'TimesheetUser'),
            (SELECT [Id] FROM [dbo].[Permissions] WHERE [Name] = 'UserEdit'),
            NEWID(),
            CONVERT(DATETIME2, GETUTCDATE(), 126));

    INSERT INTO [dbo].[RolePermissions] ([RoleId], [PermissionId], [Id], [CreatedOn])
    VALUES ((SELECT [Id] FROM [dbo].[Roles] WHERE [Name] = 'TimeoffUser'),
            (SELECT [Id] FROM [dbo].[Permissions] WHERE [Name] = 'UserEdit'),
            NEWID(),
            CONVERT(DATETIME2, GETUTCDATE(), 126));
END;
