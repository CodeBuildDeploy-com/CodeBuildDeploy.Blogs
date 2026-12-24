BEGIN TRANSACTION;
UPDATE [blg].[Post] SET [Description] = N'The HomeLabs three-node Proxmox cluster, runs home automation, media services, surveillance and workstations', [ShortDescription] = N'HomeLab Proxmox cluster setup'
WHERE [Id] = '5229849a-3b83-4b6e-b75d-f0a2153e2a08';
SELECT @@ROWCOUNT;


INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261223172001_UpdateProxmoxClusterDescriptions', N'10.0.15');

COMMIT;
GO

