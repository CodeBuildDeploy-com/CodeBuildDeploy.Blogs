BEGIN TRANSACTION;
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
    SET IDENTITY_INSERT [blg].[Post] ON;
INSERT INTO [blg].[Post] ([Id], [Author_Id], [Category_Id], [Content], [Description], [Modified], [PostedOn], [Published], [ShortDescription], [Title], [UrlSlug])
VALUES ('e0e88c62-c3bf-4ad4-8875-f57f89bc918c', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', 'fc3cb34b-53c9-4342-a139-9ecf6b134008', N'MacThemeOnUbuntu', N'How I set up WhiteSur on Ubuntu 26.04 and wrote a Bash command to switch GNOME Shell, GTK apps and icons together.', NULL, '2026-12-13T00:00:00.0000000', CAST(1 AS bit), N'Switching WhiteSur between light and dark', N'Mac theme on Ubuntu', N'mac-theme-on-ubuntu');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
    SET IDENTITY_INSERT [blg].[Post] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
    SET IDENTITY_INSERT [blg].[PostTag] ON;
INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
VALUES ('e0e88c62-c3bf-4ad4-8875-f57f89bc918c', '03bbd02b-0b2c-4eff-9874-8561b8bbcafa');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
    SET IDENTITY_INSERT [blg].[PostTag] OFF;

INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261216182944_AddMacThemeOnUbuntu', N'10.0.15');

COMMIT;
GO
