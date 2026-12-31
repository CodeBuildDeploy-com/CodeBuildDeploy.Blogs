BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230235421_UpdateHomeLabCategoryDescription'
)
BEGIN
    EXEC(N'UPDATE [blg].[Category] SET [Description] = CONCAT(CAST(N''Working from home is a big part of software delivery today. A HomeLab gives me a place to try out the tools and practices I use to build, deploy and run software.'' AS nvarchar(max)), nchar(10), nchar(10), N''Here’s how I set up my network, run my software on Proxmox and connect the lab to Azure for CodeBuildDeploy.'')
    WHERE [Id] = ''42eac5c9-5d16-49d4-869d-bf050cdaa0e0'';
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230235421_UpdateHomeLabCategoryDescription'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261230235421_UpdateHomeLabCategoryDescription', N'10.0.15');
END;

COMMIT;
GO
