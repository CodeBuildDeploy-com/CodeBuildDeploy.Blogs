BEGIN TRANSACTION;
UPDATE [blg].[Post] SET [Modified] = '2026-12-22T00:00:00.0000000'
WHERE [Id] = '26d005b9-5505-4646-9194-cd8358817ac8';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Modified] = '2026-12-22T00:00:00.0000000'
WHERE [Id] = 'c5fecdc6-549a-41ce-ad63-fc8db2ab4e01';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Modified] = '2026-12-22T00:00:00.0000000'
WHERE [Id] = 'd8632d22-eb92-41a6-b3c4-dc1235846084';
SELECT @@ROWCOUNT;


INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261222171725_UpdatePostModifiedDates', N'10.0.15');

COMMIT;
GO

