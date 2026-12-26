BEGIN TRANSACTION;
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
    SET IDENTITY_INSERT [blg].[Post] ON;
INSERT INTO [blg].[Post] ([Id], [Author_Id], [Category_Id], [Content], [Description], [Modified], [PostedOn], [Published], [Rank], [ShortDescription], [Title], [UrlSlug])
VALUES ('84c2efc6-ba79-427b-bcf2-aa95f9c04909', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', '42eac5c9-5d16-49d4-869d-bf050cdaa0e0', N'HomeLabManagementDevice', N'A Beelink BT3 Pro running Debian provides a local console and SSH access for maintaining the HomeLab, with zsh, kmscon, Git and Codex.', '2026-11-15T00:00:00.0000000', '2026-01-03T00:00:00.0000000', CAST(1 AS bit), 40, N'A Beelink BT3 Pro for HomeLab maintenance', N'Management Device', N'homelab-management-device');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
    SET IDENTITY_INSERT [blg].[Post] OFF;

INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261226133053_AddHomeLabManagementDevice', N'10.0.15');

COMMIT;
GO

