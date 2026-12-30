BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230154027_AddOpenCodeServerlessDeepSeekPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
        SET IDENTITY_INSERT [blg].[Post] ON;
    EXEC(N'INSERT INTO [blg].[Post] ([Id], [Author_Id], [Category_Id], [Content], [Description], [Modified], [PostedOn], [Published], [Rank], [ShortDescription], [Title], [UrlSlug])
    VALUES (''b71ce019-8929-456a-a4da-101585f13d92'', ''50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6'', ''fc3cb34b-53c9-4342-a139-9ecf6b134008'', N''OpenCodeServerlessDeepSeek'', N''Install OpenCode on Windows, configure Microsoft Foundry and Fireworks AI, and switch between serverless DeepSeek models in the terminal.'', ''2026-12-30T00:00:00.0000000'', ''2026-12-30T00:00:00.0000000'', CAST(1 AS bit), 70, N''OpenCode on Windows with Microsoft Foundry and Fireworks AI'', N''OpenCode with serverless DeepSeek models'', N''opencode-serverless-deepseek'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
        SET IDENTITY_INSERT [blg].[Post] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230154027_AddOpenCodeServerlessDeepSeekPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''b71ce019-8929-456a-a4da-101585f13d92'', ''45485ccf-cc1c-40c2-ac9b-c74a17cc2711''),
    (''b71ce019-8929-456a-a4da-101585f13d92'', ''f4547542-2b7f-4f9e-8a30-01850657a6b2'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230154027_AddOpenCodeServerlessDeepSeekPost'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261230154027_AddOpenCodeServerlessDeepSeekPost', N'10.0.15');
END;

COMMIT;
GO
