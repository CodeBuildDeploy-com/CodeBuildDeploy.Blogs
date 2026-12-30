BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230224533_AddAiAndTerminalTopicTags'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] ON;
    EXEC(N'INSERT INTO [blg].[Tag] ([Id], [Description], [Name])
    VALUES (''08b8adf7-7861-4bd9-bad2-4bc17b7244f2'', N''Hosted model inference through Fireworks AI'', N''Fireworks AI''),
    (''538063db-7710-4d42-b977-bd261b228fe1'', N''Anthropic Claude models, Claude Code, and hosted Claude inference'', N''Claude''),
    (''5fe13ace-f069-41d9-90b0-3636d41b1d02'', N''Managed model inference through Amazon Bedrock on AWS'', N''Amazon Bedrock''),
    (''7103c347-df75-4c81-9237-d99eacb932a4'', N''DeepSeek models for coding and reasoning'', N''DeepSeek''),
    (''74a794aa-a6af-4a16-98c9-6beb31a3da14'', N''The OpenCode terminal coding agent and its model providers'', N''OpenCode''),
    (''8893bb21-5df6-4d65-98a7-1ab052ee7708'', N''Google Antigravity and its terminal coding agent'', N''Antigravity''),
    (''a8dddd37-54ca-45ff-b133-95eb8519dd41'', N''Terminal applications, shells, and command-line workflows'', N''Terminal''),
    (''e16eeca7-0dd6-4459-a2fc-e535202baa33'', N''Running AI models locally, including hardware and runtime choices'', N''Local Inference''),
    (''fc29dfc0-ee51-41d3-bdea-3a5bca88149a'', N''Deploying and using AI models in Microsoft Foundry on Azure'', N''Microsoft Foundry''),
    (''fd6823d1-cc1d-49c0-b960-2df7c09acd5b'', N''Google Gemini models, hosted inference, and Google AI plans'', N''Gemini'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
        SET IDENTITY_INSERT [blg].[Tag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230224533_AddAiAndTerminalTopicTags'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] ON;
    EXEC(N'INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
    VALUES (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''08b8adf7-7861-4bd9-bad2-4bc17b7244f2''),
    (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''538063db-7710-4d42-b977-bd261b228fe1''),
    (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''5fe13ace-f069-41d9-90b0-3636d41b1d02''),
    (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''7103c347-df75-4c81-9237-d99eacb932a4''),
    (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''74a794aa-a6af-4a16-98c9-6beb31a3da14''),
    (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''8893bb21-5df6-4d65-98a7-1ab052ee7708''),
    (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''a8dddd37-54ca-45ff-b133-95eb8519dd41''),
    (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''e16eeca7-0dd6-4459-a2fc-e535202baa33''),
    (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''fc29dfc0-ee51-41d3-bdea-3a5bca88149a''),
    (''06bb067c-62a0-4f66-8ac7-50dc3e880279'', ''fd6823d1-cc1d-49c0-b960-2df7c09acd5b''),
    (''07a35405-be1e-40b9-b243-ef4f9d2da431'', ''a8dddd37-54ca-45ff-b133-95eb8519dd41''),
    (''0b7fe257-0429-4da1-94a2-89dbaa0aa583'', ''a8dddd37-54ca-45ff-b133-95eb8519dd41''),
    (''26d005b9-5505-4646-9194-cd8358817ac8'', ''538063db-7710-4d42-b977-bd261b228fe1''),
    (''26d005b9-5505-4646-9194-cd8358817ac8'', ''74a794aa-a6af-4a16-98c9-6beb31a3da14''),
    (''26d005b9-5505-4646-9194-cd8358817ac8'', ''a8dddd37-54ca-45ff-b133-95eb8519dd41''),
    (''26d005b9-5505-4646-9194-cd8358817ac8'', ''fc29dfc0-ee51-41d3-bdea-3a5bca88149a''),
    (''84c2efc6-ba79-427b-bcf2-aa95f9c04909'', ''a8dddd37-54ca-45ff-b133-95eb8519dd41''),
    (''b71ce019-8929-456a-a4da-101585f13d92'', ''08b8adf7-7861-4bd9-bad2-4bc17b7244f2''),
    (''b71ce019-8929-456a-a4da-101585f13d92'', ''7103c347-df75-4c81-9237-d99eacb932a4''),
    (''b71ce019-8929-456a-a4da-101585f13d92'', ''74a794aa-a6af-4a16-98c9-6beb31a3da14''),
    (''b71ce019-8929-456a-a4da-101585f13d92'', ''a8dddd37-54ca-45ff-b133-95eb8519dd41''),
    (''b71ce019-8929-456a-a4da-101585f13d92'', ''fc29dfc0-ee51-41d3-bdea-3a5bca88149a''),
    (''c5fecdc6-549a-41ce-ad63-fc8db2ab4e01'', ''a8dddd37-54ca-45ff-b133-95eb8519dd41''),
    (''ca8d885a-3a24-4c5b-bb33-61a7956b8996'', ''a8dddd37-54ca-45ff-b133-95eb8519dd41''),
    (''d1ef2a8d-07bd-49cf-a785-a727567e9fc9'', ''a8dddd37-54ca-45ff-b133-95eb8519dd41''),
    (''d8632d22-eb92-41a6-b3c4-dc1235846084'', ''a8dddd37-54ca-45ff-b133-95eb8519dd41'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
        SET IDENTITY_INSERT [blg].[PostTag] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [blg].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230224533_AddAiAndTerminalTopicTags'
)
BEGIN
    INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261230224533_AddAiAndTerminalTopicTags', N'10.0.15');
END;

COMMIT;
GO
