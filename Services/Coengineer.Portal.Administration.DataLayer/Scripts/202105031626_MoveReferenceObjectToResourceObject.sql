DECLARE @Tbl_Jobs NVARCHAR(MAX) = 'Jobs';
DECLARE @Col_ResourceObject NVARCHAR(MAX) = 'ResourceObject';

IF (EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE [TABLE_NAME] = @Tbl_Jobs)) BEGIN
  IF (EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE [TABLE_NAME] = @Tbl_Jobs AND [COLUMN_NAME] = @Col_ResourceObject)) BEGIN
    IF (EXISTS(SELECT 1 FROM [dbo].[Jobs] WHERE [ResourceObject] IS NULL)) BEGIN
      ALTER TABLE [dbo].[Jobs]
      ALTER COLUMN [ResourceObject] NVARCHAR(MAX) NULL;

      UPDATE    [dbo].[Jobs]
      SET       [ResourceObject] = [ReferenceObject];

      UPDATE    [dbo].[Jobs]
      SET       [ReferenceObject] = NULL;
    END;
  END;
END;
