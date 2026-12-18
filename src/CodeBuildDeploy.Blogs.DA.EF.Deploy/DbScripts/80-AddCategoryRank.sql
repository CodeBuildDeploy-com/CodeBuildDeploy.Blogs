BEGIN TRANSACTION;
ALTER TABLE [blg].[Category] ADD [Rank] int NULL;

UPDATE [blg].[Category] SET [Rank] = 10
WHERE [Id] = '09a8afe4-d726-43f6-9878-41ca1a4d5b39';
SELECT @@ROWCOUNT;


UPDATE [blg].[Category] SET [Rank] = 20
WHERE [Id] = '42eac5c9-5d16-49d4-869d-bf050cdaa0e0';
SELECT @@ROWCOUNT;


UPDATE [blg].[Category] SET [Rank] = 30
WHERE [Id] = 'fc3cb34b-53c9-4342-a139-9ecf6b134008';
SELECT @@ROWCOUNT;


INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261218090406_AddCategoryRank', N'10.0.15');

COMMIT;
GO
