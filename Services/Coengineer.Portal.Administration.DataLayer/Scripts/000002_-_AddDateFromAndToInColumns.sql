-- Insert Data
INSERT INTO [dbo].[Columns] ([Id], [CreatedOn], [Field], [Name], [Type], [EntityType]) VALUES (NEWID(), CONVERT(DATETIME2, '2021-01-13 08:27:07.2511844', 126), 'dateFrom', 'Date From', 3, 6);
INSERT INTO [dbo].[Columns] ([Id], [CreatedOn], [Field], [Name], [Type], [EntityType]) VALUES (NEWID(), CONVERT(DATETIME2, '2021-01-13 08:27:07.2511844', 126), 'dateTo', 'Date To', 3, 6);
INSERT INTO [dbo].[Columns] ([Id], [CreatedOn], [Field], [Name], [Type], [EntityType]) VALUES (NEWID(), CONVERT(DATETIME2, '2021-01-13 08:27:07.2511844', 126), 'dateFrom', 'Date From', 3, 7);
INSERT INTO [dbo].[Columns] ([Id], [CreatedOn], [Field], [Name], [Type], [EntityType]) VALUES (NEWID(), CONVERT(DATETIME2, '2021-01-13 08:27:07.2511844', 126), 'dateTo', 'Date To', 3, 7);

INSERT INTO [dbo].[ModuleTemplateFilters] (Id, CreatedOn, DisplayOrder, FieldName, ModuleTemplateFilterGroupId, ColumnId)
VALUES (
  NEWID(),
  CONVERT(DATETIME2, '2021-01-13 08:27:07.2511844', 126),
  6,
  'dateFrom',
  (SELECT [Id] FROM [dbo].[ModuleTemplateFilterGroups] WHERE [Name] = 'Timesheet Period'),
  (SELECT [Id] FROM [dbo].[Columns] WHERE [Field] = 'dateFrom' AND [EntityType] = 6)
);
INSERT INTO [dbo].[ModuleTemplateFilters] (Id, CreatedOn, DisplayOrder, FieldName, ModuleTemplateFilterGroupId, ColumnId)
VALUES (
  NEWID(),
  CONVERT(DATETIME2, '2021-01-13 08:27:07.2511844', 126),
  7,
  'dateFrom',
  (SELECT [Id] FROM [dbo].[ModuleTemplateFilterGroups] WHERE [Name] = 'Timesheet Period'),
  (SELECT [Id] FROM [dbo].[Columns] WHERE [Field] = 'dateTo' AND [EntityType] = 6)
);
INSERT INTO [dbo].[ModuleTemplateFilters] (Id, CreatedOn, DisplayOrder, FieldName, ModuleTemplateFilterGroupId, ColumnId)
VALUES (
  NEWID(),
  CONVERT(DATETIME2, '2021-01-13 08:27:07.2511844', 126),
  6,
  'dateFrom',
  (SELECT [Id] FROM [dbo].[ModuleTemplateFilterGroups] WHERE [Name] = 'Timeoff Period'),
  (SELECT [Id] FROM [dbo].[Columns] WHERE [Field] = 'dateFrom' AND [EntityType] = 7)
);
INSERT INTO [dbo].[ModuleTemplateFilters] (Id, CreatedOn, DisplayOrder, FieldName, ModuleTemplateFilterGroupId, ColumnId)
VALUES (
  NEWID(),
  CONVERT(DATETIME2, '2021-01-13 08:27:07.2511844', 126),
  7,
  'dateFrom',
  (SELECT [Id] FROM [dbo].[ModuleTemplateFilterGroups] WHERE [Name] = 'Timeoff Period'),
  (SELECT [Id] FROM [dbo].[Columns] WHERE [Field] = 'dateTo' AND [EntityType] = 7)
);

UPDATE    [dbo].[ModuleTemplateFilters]
SET       [DisplayOrder] = [DisplayOrder] + 2
WHERE     [DisplayOrder] > 5
          AND [FieldName] NOT IN ('dateFrom', 'dateTo');
