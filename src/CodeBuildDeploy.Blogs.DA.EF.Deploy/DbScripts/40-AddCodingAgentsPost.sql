BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230180638_AddCodingAgentsPost'
)
BEGIN
    EXEC(N'UPDATE [blg].[Post] SET [Rank] = 5
    WHERE [Id] = ''b71ce019-8929-456a-a4da-101585f13d92'';
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230180638_AddCodingAgentsPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
        SET IDENTITY_INSERT [blg].[Post] ON;
    EXEC(N'INSERT INTO [blg].[Post] ([Id], [Author_Id], [Category_Id], [Content], [Description], [Modified], [PostedOn], [Published], [Rank], [ShortDescription], [Title], [UrlSlug])
    VALUES (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6'', ''09a8afe4-d726-43f6-9878-41ca1a4d5b39'', N''CodingAgents'', N''How agentic coding works in OpenCode, Claude Code and Codex, how to compare coding models, and when to use cloud inference, a subscription or local hardware.'', ''2026-12-30T00:00:00.0000000'', ''2026-12-30T00:00:00.0000000'', CAST(1 AS bit), 5, N''Terminal agents, coding models and hosting'', N''Coding Agents'', N''coding-agents'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
        SET IDENTITY_INSERT [blg].[Post] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230180638_AddCodingAgentsPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''6961e675-7008-46a5-a75d-1c473ada45ea''),
    (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''f185d5ed-dd0f-44ad-a693-d8b95d23ec54''),
    (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''f4547542-2b7f-4f9e-8a30-01850657a6b2'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230180638_AddCodingAgentsPost'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261230180638_AddCodingAgentsPost', N'10.0.15');
END;

COMMIT;
GO
