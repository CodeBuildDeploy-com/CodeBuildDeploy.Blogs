BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226144245_AddKmsconTagToWindowsSshPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] ON;
    EXEC(N'INSERT INTO [blg].[Tag] ([Id], [Description], [Name])
    VALUES (''ffce6d7e-cf8e-47ca-ae51-64e84db7be33'', N''Linux userspace virtual console'', N''kmscon'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226144245_AddKmsconTagToWindowsSshPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''07a35405-be1e-40b9-b243-ef4f9d2da431'', ''ffce6d7e-cf8e-47ca-ae51-64e84db7be33'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226144245_AddKmsconTagToWindowsSshPost'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226144245_AddKmsconTagToWindowsSshPost', N'10.0.15');
END;

COMMIT;
GO

