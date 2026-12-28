BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228150128_AddHomeLabFrigatePost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
        SET IDENTITY_INSERT [blg].[Post] ON;
    EXEC(N'INSERT INTO [blg].[Post] ([Id], [Author_Id], [Category_Id], [Content], [Description], [Modified], [PostedOn], [Published], [Rank], [ShortDescription], [Title], [UrlSlug])
    VALUES (''d59f4784-4144-4ead-a1b7-ee829a52903b'', ''50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6'', ''42eac5c9-5d16-49d4-869d-bf050cdaa0e0'', N''HomeLabFrigate'', N''How the HomeLab runs ten cameras with Frigate on a Debian 13 VM, using Docker, Radeon video decoding, USB Coral detection and a tuned Frigate+ model.'', ''2026-11-22T00:00:00.0000000'', ''2026-01-03T00:00:00.0000000'', CAST(1 AS bit), 50, N''Frigate on Debian with Coral and Radeon'', N''Home surveillance with Frigate'', N''homelab-frigate'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
        SET IDENTITY_INSERT [blg].[Post] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228150128_AddHomeLabFrigatePost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] ON;
    EXEC(N'INSERT INTO [blg].[Tag] ([Id], [Description], [Name])
    VALUES (''a4c739d4-219a-447e-9c38-7e4be5d57f1b'', N''Frigate network video recorder and local object detection'', N''Frigate''),
    (''fcf1a051-9d46-4f51-bc17-4f19aa7ee28f'', N''Google Coral Edge TPU accelerators'', N''Coral'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228150128_AddHomeLabFrigatePost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''d59f4784-4144-4ead-a1b7-ee829a52903b'', ''03bbd02b-0b2c-4eff-9874-8561b8bbcafa''),
    (''d59f4784-4144-4ead-a1b7-ee829a52903b'', ''04e9a93b-dd12-4217-99cb-ece19c0b567f''),
    (''d59f4784-4144-4ead-a1b7-ee829a52903b'', ''4d956b78-210d-400a-bd9a-d1278da64252''),
    (''d59f4784-4144-4ead-a1b7-ee829a52903b'', ''8df60d46-9a9d-46e1-b90d-d9bac8110ef7''),
    (''d59f4784-4144-4ead-a1b7-ee829a52903b'', ''a4c739d4-219a-447e-9c38-7e4be5d57f1b''),
    (''d59f4784-4144-4ead-a1b7-ee829a52903b'', ''fcf1a051-9d46-4f51-bc17-4f19aa7ee28f'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228150128_AddHomeLabFrigatePost'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261228150128_AddHomeLabFrigatePost', N'10.0.15');
END;

COMMIT;
GO
