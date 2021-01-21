-- Negate existing Allow Time Entry

UPDATE    [dbo].[Tasks]
SET       [AllowTimeEntry] = 1 ^ [AllowTimeEntry];
