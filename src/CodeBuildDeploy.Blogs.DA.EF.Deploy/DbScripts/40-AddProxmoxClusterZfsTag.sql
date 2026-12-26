BEGIN TRANSACTION;
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
    SET IDENTITY_INSERT [blg].[Tag] ON;
INSERT INTO [blg].[Tag] ([Id], [Description], [Name])
VALUES ('9b4f494d-7621-483b-87a9-fbb68d480ff9', N'ZFS filesystems, storage pools and snapshots', N'ZFS');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
    SET IDENTITY_INSERT [blg].[Tag] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
    SET IDENTITY_INSERT [blg].[PostTag] ON;
INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
VALUES ('5229849a-3b83-4b6e-b75d-f0a2153e2a08', '9b4f494d-7621-483b-87a9-fbb68d480ff9');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
    SET IDENTITY_INSERT [blg].[PostTag] OFF;

INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261226134420_AddProxmoxClusterZfsTag', N'10.0.15');

COMMIT;
GO

