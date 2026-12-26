BEGIN TRANSACTION;
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
    SET IDENTITY_INSERT [blg].[Post] ON;
INSERT INTO [blg].[Post] ([Id], [Author_Id], [Category_Id], [Content], [Description], [Modified], [PostedOn], [Published], [Rank], [ShortDescription], [Title], [UrlSlug])
VALUES ('07a35405-be1e-40b9-b243-ef4f9d2da431', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', 'fc3cb34b-53c9-4342-a139-9ecf6b134008', N'WindowsSshServer', N'Set up Windows 11''s built-in OpenSSH Server feature, use PowerShell 7 as the SSH shell, and fix the Codex launcher for remote sessions.', '2026-10-03T00:00:00.0000000', '2021-12-25T00:00:00.0000000', CAST(1 AS bit), 55, N'Windows OpenSSH and PowerShell over SSH', N'SSH server on Windows', N'windows-ssh-server');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
    SET IDENTITY_INSERT [blg].[Post] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
    SET IDENTITY_INSERT [blg].[PostTag] ON;
INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
VALUES ('07a35405-be1e-40b9-b243-ef4f9d2da431', '2a0b3209-f46c-45fe-b7d6-8824a09f9504'),
('07a35405-be1e-40b9-b243-ef4f9d2da431', '45485ccf-cc1c-40c2-ac9b-c74a17cc2711');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
    SET IDENTITY_INSERT [blg].[PostTag] OFF;

INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261226142815_AddWindowsSshServerPost', N'10.0.15');

COMMIT;
GO

