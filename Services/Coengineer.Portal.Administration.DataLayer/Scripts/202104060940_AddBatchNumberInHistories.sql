DECLARE @Tbl_History NVARCHAR(MAX) = 'ApprovalHistories';
DECLARE @Col_BatchNumber NVARCHAR(MAX) = 'BatchNumber';
DECLARE @Col_EntityStatus NVARCHAR(MAX) = 'EntityStatus';
DECLARE @Col_Status NVARCHAR(MAX) = 'Status';
DECLARE @Col_UserId NVARCHAR(MAX) = 'UserId';

IF (EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE [TABLE_NAME] = @Tbl_History)) BEGIN
  IF (NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE [TABLE_NAME] = @Tbl_History AND [COLUMN_NAME] = @Col_BatchNumber)) BEGIN
    ALTER TABLE [dbo].[ApprovalHistories]
    ADD [BatchNumber] INT NOT NULL CONSTRAINT DF_ApprovalHistories_BatchNumber DEFAULT 1;

    ALTER TABLE [dbo].[ApprovalHistories]
    DROP CONSTRAINT DF_ApprovalHistories_BatchNumber;
  END;

  IF (NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE [TABLE_NAME] = @Tbl_History AND [COLUMN_NAME] = @Col_EntityStatus)) BEGIN
    ALTER TABLE [dbo].[ApprovalHistories]
    ADD [EntityStatus] INT NOT NULL CONSTRAINT DF_ApprovalHistories_EntityStatus DEFAULT 0;

    ALTER TABLE [dbo].[ApprovalHistories]
    DROP CONSTRAINT DF_ApprovalHistories_EntityStatus;
  END;

  IF (EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE [TABLE_NAME] = @Tbl_History AND [COLUMN_NAME] = @Col_Status)) BEGIN
    EXEC sp_rename 'ApprovalHistories.Status', 'ActionStatus', 'COLUMN';
  END;

  IF (NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE [TABLE_NAME] = @Tbl_History AND [COLUMN_NAME] = @Col_UserId)) BEGIN
    ALTER TABLE [dbo].[ApprovalHistories]
    ADD [UserId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_ApprovalHistories_UserId DEFAULT '00000000-0000-0000-0000-000000000000';

    ALTER TABLE [dbo].[ApprovalHistories]
    DROP CONSTRAINT DF_ApprovalHistories_UserId;
  END;
END;
