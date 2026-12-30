BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230183539_AddAiTag'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] ON;
    EXEC(N'INSERT INTO [blg].[Tag] ([Id], [Description], [Name])
    VALUES (''2017a12c-71c7-4230-9939-10b865e9b916'', N''Artificial intelligence, coding agents, and machine learning in practice'', N''AI'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230183539_AddAiTag'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''2017a12c-71c7-4230-9939-10b865e9b916''),
    (''07a35405-be1e-40b9-b243-ef4f9d2da431'', ''2017a12c-71c7-4230-9939-10b865e9b916''),
    (''26d005b9-5505-4646-9194-cd8358817ac8'', ''2017a12c-71c7-4230-9939-10b865e9b916''),
    (''84c2efc6-ba79-427b-bcf2-aa95f9c04909'', ''2017a12c-71c7-4230-9939-10b865e9b916''),
    (''b71ce019-8929-456a-a4da-101585f13d92'', ''2017a12c-71c7-4230-9939-10b865e9b916''),
    (''d59f4784-4144-4ead-a1b7-ee829a52903b'', ''2017a12c-71c7-4230-9939-10b865e9b916'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230183539_AddAiTag'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261230183539_AddAiTag', N'10.0.15');
END;

COMMIT;
GO
