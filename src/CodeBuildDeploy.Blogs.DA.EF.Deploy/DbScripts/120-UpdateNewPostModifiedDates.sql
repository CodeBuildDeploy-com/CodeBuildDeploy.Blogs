BEGIN TRANSACTION;
UPDATE [blg].[Post] SET [Modified] = '2026-12-22T00:00:00.0000000'
WHERE [Id] = '5229849a-3b83-4b6e-b75d-f0a2153e2a08';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Modified] = '2026-12-22T00:00:00.0000000'
WHERE [Id] = '79a91732-fb8b-4e43-aded-1112b6ed61a9';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Modified] = '2026-12-22T00:00:00.0000000'
WHERE [Id] = 'cd018418-5306-418e-9469-d137d38f3395';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Modified] = '2026-12-22T00:00:00.0000000'
WHERE [Id] = 'e0e88c62-c3bf-4ad4-8875-f57f89bc918c';
SELECT @@ROWCOUNT;


INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261222192357_UpdateNewPostModifiedDates', N'10.0.15');

COMMIT;
GO

