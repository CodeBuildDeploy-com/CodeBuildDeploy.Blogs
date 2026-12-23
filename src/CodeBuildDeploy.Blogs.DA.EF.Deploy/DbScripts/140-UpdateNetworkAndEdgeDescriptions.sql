BEGIN TRANSACTION;
UPDATE [blg].[Post] SET [Description] = N'The heart of the HomeLab setup is a NanoPI R6s router, running FriendlyElecs OpenWRT variant, WireGuard, Docker, Pi-Hole, NGinx, a secondary PI-Hole on a Raspberry PI 3, all supporting both the 2.5Gb office and 1Gb house networks', [ShortDescription] = N'Homelab routing, DNS and private ingress'
WHERE [Id] = 'cd018418-5306-418e-9469-d137d38f3395';
SELECT @@ROWCOUNT;


INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261223114529_UpdateNetworkAndEdgeDescriptions', N'10.0.15');

COMMIT;
GO

