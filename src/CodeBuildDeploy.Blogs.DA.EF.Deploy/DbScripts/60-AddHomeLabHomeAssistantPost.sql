BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228153346_AddHomeLabHomeAssistantPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
        SET IDENTITY_INSERT [blg].[Post] ON;
    EXEC(N'INSERT INTO [blg].[Post] ([Id], [Author_Id], [Category_Id], [Content], [Description], [Modified], [PostedOn], [Published], [Rank], [ShortDescription], [Title], [UrlSlug])
    VALUES (''fe4df39c-4233-482d-850d-e98aabe6c14e'', ''50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6'', ''42eac5c9-5d16-49d4-869d-bf050cdaa0e0'', N''HomeLabHomeAssistant'', N''How the HomeLab uses a custom Home Assistant dashboard to bring together Hue lighting, radiator controls, Aqara blinds, Zigbee sensors, Nest Protect alarms and Frigate cameras.'', ''2026-11-22T00:00:00.0000000'', ''2022-12-19T00:00:00.0000000'', CAST(1 AS bit), 60, N''Custom dashboard and smart home devices'', N''Home Assistant'', N''homelab-home-assistant'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
        SET IDENTITY_INSERT [blg].[Post] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228153346_AddHomeLabHomeAssistantPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] ON;
    EXEC(N'INSERT INTO [blg].[Tag] ([Id], [Description], [Name])
    VALUES (''aaf6114c-a21b-4f55-980f-0754e9db8c96'', N''Philips Hue smart lighting and bridge integration'', N''Philips Hue''),
    (''c378fb64-d34a-4e87-890b-70c784a1a546'', N''Zigbee devices, coordinators and Zigbee2MQTT'', N''Zigbee''),
    (''ce420bd2-3495-4c1a-bea9-0e0bce3945ae'', N''Home Assistant smart home automation and dashboards'', N''Home Assistant'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228153346_AddHomeLabHomeAssistantPost'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''fe4df39c-4233-482d-850d-e98aabe6c14e'', ''04e9a93b-dd12-4217-99cb-ece19c0b567f''),
    (''fe4df39c-4233-482d-850d-e98aabe6c14e'', ''a4c739d4-219a-447e-9c38-7e4be5d57f1b''),
    (''fe4df39c-4233-482d-850d-e98aabe6c14e'', ''aaf6114c-a21b-4f55-980f-0754e9db8c96''),
    (''fe4df39c-4233-482d-850d-e98aabe6c14e'', ''c378fb64-d34a-4e87-890b-70c784a1a546''),
    (''fe4df39c-4233-482d-850d-e98aabe6c14e'', ''ce420bd2-3495-4c1a-bea9-0e0bce3945ae'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228153346_AddHomeLabHomeAssistantPost'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261228153346_AddHomeLabHomeAssistantPost', N'10.0.15');
END;

COMMIT;
GO
