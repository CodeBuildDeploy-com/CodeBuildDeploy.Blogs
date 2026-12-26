BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185756_AddManagementDeviceTags'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''84c2efc6-ba79-427b-bcf2-aa95f9c04909'', ''03bbd02b-0b2c-4eff-9874-8561b8bbcafa''),
    (''84c2efc6-ba79-427b-bcf2-aa95f9c04909'', ''3e206ed5-3029-4883-bd83-34ee90c96745''),
    (''84c2efc6-ba79-427b-bcf2-aa95f9c04909'', ''6961e675-7008-46a5-a75d-1c473ada45ea''),
    (''84c2efc6-ba79-427b-bcf2-aa95f9c04909'', ''88131551-e717-47f9-b33d-b985427ae9ee''),
    (''84c2efc6-ba79-427b-bcf2-aa95f9c04909'', ''f185d5ed-dd0f-44ad-a693-d8b95d23ec54''),
    (''84c2efc6-ba79-427b-bcf2-aa95f9c04909'', ''ffce6d7e-cf8e-47ca-ae51-64e84db7be33'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185756_AddManagementDeviceTags'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] ON;
    EXEC(N'INSERT INTO [blg].[Tag] ([Id], [Description], [Name])
    VALUES (''4d956b78-210d-400a-bd9a-d1278da64252'', N''Debian Linux distribution'', N''Debian''),
    (''e13f38d0-5517-41f5-bdab-89b743709e90'', N''Z shell and shell configuration'', N''zsh'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185756_AddManagementDeviceTags'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''84c2efc6-ba79-427b-bcf2-aa95f9c04909'', ''4d956b78-210d-400a-bd9a-d1278da64252''),
    (''84c2efc6-ba79-427b-bcf2-aa95f9c04909'', ''e13f38d0-5517-41f5-bdab-89b743709e90'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226185756_AddManagementDeviceTags'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226185756_AddManagementDeviceTags', N'10.0.15');
END;

COMMIT;
GO
