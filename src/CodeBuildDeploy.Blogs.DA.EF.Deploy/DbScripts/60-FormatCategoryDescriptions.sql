BEGIN TRANSACTION;
UPDATE [blg].[Category] SET [Description] = CONCAT(CAST(N'Articles talking about how we like to deliver software here at CodeBuildDeploy, using the CodeBuildDeploy software as an example / POC delivery project.' AS nvarchar(max)), nchar(10), nchar(10), N'Includes key areas and concepts such as Continuous Delivery, DevOps Cultures, Automation, Continuous Improvement, Software Engineering Practices and all things Software Delivery.')
WHERE [Id] = '09a8afe4-d726-43f6-9878-41ca1a4d5b39';
SELECT @@ROWCOUNT;


UPDATE [blg].[Category] SET [Description] = CONCAT(CAST(N'Working from home is a big part of software delivery today. A HomeLab gives me a place to try out the tools and practices I use to build, deploy and run software.' AS nvarchar(max)), nchar(10), nchar(10), N'Here’s how I set up my network, run development environments on Proxmox and connect the lab to Azure for CodeBuildDeploy.')
WHERE [Id] = '42eac5c9-5d16-49d4-869d-bf050cdaa0e0';
SELECT @@ROWCOUNT;


UPDATE [blg].[Category] SET [Description] = CONCAT(CAST(N'An engineers workstation setup is an imperative part of their capability to deliver software effectively, comfortably and productively.' AS nvarchar(max)), nchar(10), nchar(10), N'This section details the setups of the CodeBuildDeploy family. It includes articles on how to setup tools that we find useful.')
WHERE [Id] = 'fc3cb34b-53c9-4342-a139-9ecf6b134008';
SELECT @@ROWCOUNT;


INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261217200430_FormatCategoryDescriptions', N'10.0.15');

COMMIT;
GO
