DECLARE @TableTimesheets NVARCHAR(MAX) = 'Timesheets';
DECLARE @ColumnStatus NVARCHAR(MAX) = 'Status';
DECLARE @ColumnApprovalSequenceNumber NVARCHAR(MAX) = 'ApprovalSequenceNumber';

IF (EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE [TABLE_NAME] = @TableTimesheets)) BEGIN
  IF (EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE [TABLE_NAME] = @TableTimesheets AND [COLUMN_NAME] = @ColumnStatus)) BEGIN
    ALTER TABLE [dbo].[Timesheets]
    DROP COLUMN [Status];
  END;

  IF (EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE [TABLE_NAME] = @TableTimesheets AND [COLUMN_NAME] = @ColumnApprovalSequenceNumber)) BEGIN
    ALTER TABLE [dbo].[Timesheets]
    DROP COLUMN [ApprovalSequenceNumber];
  END;
END
