BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226144038_AddWorkstationSetupTags'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''26d005b9-5505-4646-9194-cd8358817ac8'', ''2a0b3209-f46c-45fe-b7d6-8824a09f9504''),
    (''26d005b9-5505-4646-9194-cd8358817ac8'', ''45485ccf-cc1c-40c2-ac9b-c74a17cc2711''),
    (''26d005b9-5505-4646-9194-cd8358817ac8'', ''6961e675-7008-46a5-a75d-1c473ada45ea''),
    (''c5fecdc6-549a-41ce-ad63-fc8db2ab4e01'', ''03bbd02b-0b2c-4eff-9874-8561b8bbcafa''),
    (''c5fecdc6-549a-41ce-ad63-fc8db2ab4e01'', ''45485ccf-cc1c-40c2-ac9b-c74a17cc2711'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226144038_AddWorkstationSetupTags'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] ON;
    EXEC(N'INSERT INTO [blg].[Tag] ([Id], [Description], [Name])
    VALUES (''260bdd07-b95f-469b-a58a-ff3c02223ff7'', N''Windows Subsystem for Linux'', N''WSL''),
    (''3e206ed5-3029-4883-bd83-34ee90c96745'', N''Oh My Posh shell prompt themes'', N''Oh My Posh''),
    (''7000cfed-9064-4de6-a9d2-2cddd72af083'', N''GNOME desktop and shell customization'', N''GNOME''),
    (''88131551-e717-47f9-b33d-b985427ae9ee'', N''Secure Shell and OpenSSH'', N''SSH''),
    (''f185d5ed-dd0f-44ad-a693-d8b95d23ec54'', N''OpenAI Codex and its command-line interface'', N''Codex'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226144038_AddWorkstationSetupTags'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''07a35405-be1e-40b9-b243-ef4f9d2da431'', ''88131551-e717-47f9-b33d-b985427ae9ee''),
    (''07a35405-be1e-40b9-b243-ef4f9d2da431'', ''f185d5ed-dd0f-44ad-a693-d8b95d23ec54''),
    (''0b7fe257-0429-4da1-94a2-89dbaa0aa583'', ''260bdd07-b95f-469b-a58a-ff3c02223ff7''),
    (''26d005b9-5505-4646-9194-cd8358817ac8'', ''260bdd07-b95f-469b-a58a-ff3c02223ff7''),
    (''26d005b9-5505-4646-9194-cd8358817ac8'', ''f185d5ed-dd0f-44ad-a693-d8b95d23ec54''),
    (''c5fecdc6-549a-41ce-ad63-fc8db2ab4e01'', ''260bdd07-b95f-469b-a58a-ff3c02223ff7''),
    (''c5fecdc6-549a-41ce-ad63-fc8db2ab4e01'', ''3e206ed5-3029-4883-bd83-34ee90c96745''),
    (''d1ef2a8d-07bd-49cf-a785-a727567e9fc9'', ''260bdd07-b95f-469b-a58a-ff3c02223ff7''),
    (''e0e88c62-c3bf-4ad4-8875-f57f89bc918c'', ''7000cfed-9064-4de6-a9d2-2cddd72af083'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226144038_AddWorkstationSetupTags'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226144038_AddWorkstationSetupTags', N'10.0.15');
END;

COMMIT;
GO

