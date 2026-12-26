BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160931_AddDoraPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
        SET IDENTITY_INSERT [blg].[Post] ON;
    EXEC(N'INSERT INTO [blg].[Post] ([Id], [Author_Id], [Category_Id], [Content], [Description], [Modified], [PostedOn], [Published], [Rank], [ShortDescription], [Title], [UrlSlug])
    VALUES (''ba35a94b-5d7b-4763-86b1-b6bb8c8104e7'', ''50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6'', ''09a8afe4-d726-43f6-9878-41ca1a4d5b39'', N''Dora'', N''Use the four DORA metrics and release batch size to spot waterfall-style handoffs and help assess whether your team is acheiving continuous delivery, shipping smaller changes safely.'', ''2022-12-31T00:00:00.0000000'', ''2019-12-28T00:00:00.0000000'', CAST(1 AS bit), 40, N''Use DORA to ship smaller changes'', N''DORA'', N''dora'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
        SET IDENTITY_INSERT [blg].[Post] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160931_AddDoraPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] ON;
    EXEC(N'INSERT INTO [blg].[Tag] ([Id], [Description], [Name])
    VALUES (''af9d459c-cd32-434f-b500-fc2c0f917ef7'', N''DevOps Research and Assessment and software delivery metrics'', N''DORA'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160931_AddDoraPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''ba35a94b-5d7b-4763-86b1-b6bb8c8104e7'', ''af9d459c-cd32-434f-b500-fc2c0f917ef7'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226160931_AddDoraPost'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226160931_AddDoraPost', N'10.0.15');
END;

COMMIT;
GO

