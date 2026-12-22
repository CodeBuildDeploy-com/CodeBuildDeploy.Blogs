BEGIN TRANSACTION;
DELETE FROM [blg].[Post]
WHERE [Id] = '30c34d37-a663-4879-a294-e1b78431d611';
SELECT @@ROWCOUNT;


INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261222165057_RemoveLibraries', N'10.0.15');

COMMIT;
GO

