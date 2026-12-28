BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228180808_AddHomeLabImmichPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
        SET IDENTITY_INSERT [blg].[Post] ON;
    EXEC(N'INSERT INTO [blg].[Post] ([Id], [Author_Id], [Category_Id], [Content], [Description], [Modified], [PostedOn], [Published], [Rank], [ShortDescription], [Title], [UrlSlug])
    VALUES (''8adbdd78-c595-4cab-b316-a981fbc87110'', ''50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6'', ''42eac5c9-5d16-49d4-869d-bf050cdaa0e0'', N''HomeLabImmich'', N''How the HomeLab runs Immich in a Proxmox container, indexes a NAS-backed photo library and uses Python to rebuild albums from the existing folder structure.'', ''2026-01-03T00:00:00.0000000'', ''2026-01-03T00:00:00.0000000'', CAST(1 AS bit), 70, N''NAS photo library and Python album imports'', N''Immich'', N''homelab-immich'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
        SET IDENTITY_INSERT [blg].[Post] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228180808_AddHomeLabImmichPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] ON;
    EXEC(N'INSERT INTO [blg].[Tag] ([Id], [Description], [Name])
    VALUES (''fecef25a-9a1e-4ea8-b987-fec7597b6a00'', N''Immich photo and video management'', N''Immich'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228180808_AddHomeLabImmichPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''8adbdd78-c595-4cab-b316-a981fbc87110'', ''03bbd02b-0b2c-4eff-9874-8561b8bbcafa''),
    (''8adbdd78-c595-4cab-b316-a981fbc87110'', ''04e9a93b-dd12-4217-99cb-ece19c0b567f''),
    (''8adbdd78-c595-4cab-b316-a981fbc87110'', ''f5bc44bf-f42e-447d-8bed-ee6aa59061e3''),
    (''8adbdd78-c595-4cab-b316-a981fbc87110'', ''fecef25a-9a1e-4ea8-b987-fec7597b6a00'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228180808_AddHomeLabImmichPost'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261228180808_AddHomeLabImmichPost', N'10.0.15');
END;

COMMIT;
GO
