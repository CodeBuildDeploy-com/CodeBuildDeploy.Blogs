BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227120237_UpdateAzureInfrastructureDescriptions'
)
BEGIN
    EXEC(N'UPDATE [blg].[Post] SET [Description] = N''Azure subscriptions extend the HomeLab over WireGuard, with public HTTPS handled by the NanoPi. CodeBuildDeploy uses Terraform to configure its Azure environment on that shared infrastructure.'', [ShortDescription] = N''Private Azure resources for the HomeLab''
    WHERE [Id] = ''79a91732-fb8b-4e43-aded-1112b6ed61a9'';
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227120237_UpdateAzureInfrastructureDescriptions'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261227120237_UpdateAzureInfrastructureDescriptions', N'10.0.15');
END;

COMMIT;
GO
