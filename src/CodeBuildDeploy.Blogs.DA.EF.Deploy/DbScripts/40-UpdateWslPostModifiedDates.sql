BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227131621_UpdateWslPostModifiedDates'
)
BEGIN
    EXEC(N'UPDATE [blg].[Post] SET [Modified] = ''2021-09-26T00:00:00.0000000''
    WHERE [Id] = ''0b7fe257-0429-4da1-94a2-89dbaa0aa583'';
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227131621_UpdateWslPostModifiedDates'
)
BEGIN
    EXEC(N'UPDATE [blg].[Post] SET [Modified] = ''2021-09-25T00:00:00.0000000''
    WHERE [Id] = ''d1ef2a8d-07bd-49cf-a785-a727567e9fc9'';
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227131621_UpdateWslPostModifiedDates'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261227131621_UpdateWslPostModifiedDates', N'10.0.15');
END;

COMMIT;
GO
