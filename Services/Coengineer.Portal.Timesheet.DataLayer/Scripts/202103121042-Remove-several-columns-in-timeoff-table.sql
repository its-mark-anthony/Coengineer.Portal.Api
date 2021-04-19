DECLARE @TableTimeoffs NVARCHAR(MAX) = 'Timeoffs';
DECLARE @ColumnDateFrom NVARCHAR(MAX) = 'DateFrom';
DECLARE @ColumnDateTo NVARCHAR(MAX) = 'DateTo';
DECLARE @ColumnStatus NVARCHAR(MAX) = 'Status';
DECLARE @ColumnApprovalSequenceNumber NVARCHAR(MAX) = 'ApprovalSequenceNumber';

IF (EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE [TABLE_NAME] = @TableTimeoffs)) BEGIN
  IF (EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE [TABLE_NAME] = @TableTimeoffs AND [COLUMN_NAME] = @ColumnDateFrom)) BEGIN
    ALTER TABLE [dbo].[Timeoffs]
    DROP COLUMN [DateFrom];
  END;

  IF (EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE [TABLE_NAME] = @TableTimeoffs AND [COLUMN_NAME] = @ColumnDateTo)) BEGIN
    ALTER TABLE [dbo].[Timeoffs]
    DROP COLUMN [DateTo];
  END;

  IF (EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE [TABLE_NAME] = @TableTimeoffs AND [COLUMN_NAME] = @ColumnStatus)) BEGIN
    ALTER TABLE [dbo].[Timeoffs]
    DROP COLUMN [Status];
  END;

  IF (EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE [TABLE_NAME] = @TableTimeoffs AND [COLUMN_NAME] = @ColumnApprovalSequenceNumber)) BEGIN
    ALTER TABLE [dbo].[Timeoffs]
    DROP COLUMN [ApprovalSequenceNumber];
  END;
END
