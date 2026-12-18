BEGIN TRANSACTION;
ALTER TABLE [blg].[Post] ADD [Rank] int NULL;

UPDATE [blg].[Post] SET [Rank] = 40
WHERE [Id] = '0b7fe257-0429-4da1-94a2-89dbaa0aa583';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Rank] = 60
WHERE [Id] = '26d005b9-5505-4646-9194-cd8358817ac8';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Rank] = 70
WHERE [Id] = '30c34d37-a663-4879-a294-e1b78431d611';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Rank] = 30
WHERE [Id] = '3e54714a-521d-484c-871c-a85ab52642ea';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Rank] = 20
WHERE [Id] = '5229849a-3b83-4b6e-b75d-f0a2153e2a08';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Rank] = 20
WHERE [Id] = '6181d9cc-ef13-42b3-aa66-ef2dc5b54fae';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Rank] = 30
WHERE [Id] = '79a91732-fb8b-4e43-aded-1112b6ed61a9';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Rank] = 20
WHERE [Id] = 'c5fecdc6-549a-41ce-ad63-fc8db2ab4e01';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Rank] = 50
WHERE [Id] = 'ca8d885a-3a24-4c5b-bb33-61a7956b8996';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Rank] = 10
WHERE [Id] = 'cd018418-5306-418e-9469-d137d38f3395';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Rank] = 30
WHERE [Id] = 'd1ef2a8d-07bd-49cf-a785-a727567e9fc9';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Rank] = 10
WHERE [Id] = 'd8632d22-eb92-41a6-b3c4-dc1235846084';
SELECT @@ROWCOUNT;


UPDATE [blg].[Post] SET [Rank] = 10
WHERE [Id] = 'e0e88c62-c3bf-4ad4-8875-f57f89bc918c';
SELECT @@ROWCOUNT;


INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261218084848_AddPostRank', N'10.0.15');

COMMIT;
GO
