BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230233254_RenameCodingAgentsPost'
)
BEGIN
    EXEC(N'UPDATE [blg].[Post] SET [Title] = N''Coding agents and models''
    WHERE [Id] = ''06bb067c-62a0-4f66-8ac7-50dc3e880279'';
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230233254_RenameCodingAgentsPost'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261230233254_RenameCodingAgentsPost', N'10.0.15');
END;

COMMIT;
GO
