BEGIN TRANSACTION;
UPDATE [blg].[Post] SET [Modified] = '2024-06-08T00:00:00.0000000'
WHERE [Id] = '3e54714a-521d-484c-871c-a85ab52642ea';
SELECT @@ROWCOUNT;


INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261222191912_UpdateTrunkBasedDevModifiedDate', N'10.0.15');

COMMIT;
GO

