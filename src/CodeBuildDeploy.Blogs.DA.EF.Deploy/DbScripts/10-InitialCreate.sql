IF OBJECT_ID(N'[blg].[__EFMigrationsHistory]') IS NULL
BEGIN
    IF SCHEMA_ID(N'blg') IS NULL EXEC(N'CREATE SCHEMA [blg];');
    CREATE TABLE [blg].[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF SCHEMA_ID(N'blg') IS NULL EXEC(N'CREATE SCHEMA [blg];');

CREATE TABLE [blg].[Author] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(40) NOT NULL,
    [Biography] nvarchar(2000) NULL,
    [AvatarPath] nvarchar(200) NULL,
    [LinkedInUrl] nvarchar(400) NULL,
    [TwitterUrl] nvarchar(400) NULL,
    [FacebookUrl] nvarchar(400) NULL,
    CONSTRAINT [PK_Author] PRIMARY KEY ([Id])
);

CREATE TABLE [blg].[Category] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [Rank] int NULL,
    [Description] nvarchar(400) NOT NULL,
    CONSTRAINT [PK_Category] PRIMARY KEY ([Id])
);

CREATE TABLE [blg].[Tag] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [Description] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Tag] PRIMARY KEY ([Id])
);

CREATE TABLE [blg].[Post] (
    [Id] uniqueidentifier NOT NULL,
    [UrlSlug] nvarchar(50) NOT NULL,
    [Title] nvarchar(50) NOT NULL,
    [ShortDescription] nvarchar(50) NOT NULL,
    [Description] nvarchar(300) NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [Published] bit NOT NULL,
    [Rank] int NULL,
    [PostedOn] datetime2 NOT NULL,
    [Modified] datetime2 NULL,
    [Author_Id] uniqueidentifier NOT NULL,
    [Category_Id] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Post] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Post_Author_Author_Id] FOREIGN KEY ([Author_Id]) REFERENCES [blg].[Author] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Post_Category_Category_Id] FOREIGN KEY ([Category_Id]) REFERENCES [blg].[Category] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [blg].[PostTag] (
    [Post_Id] uniqueidentifier NOT NULL,
    [Tag_Id] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_PostTag] PRIMARY KEY ([Post_Id], [Tag_Id]),
    CONSTRAINT [FK_PostTag_Post_Post_Id] FOREIGN KEY ([Post_Id]) REFERENCES [blg].[Post] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_PostTag_Tag_Tag_Id] FOREIGN KEY ([Tag_Id]) REFERENCES [blg].[Tag] ([Id]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AvatarPath', N'Biography', N'FacebookUrl', N'LinkedInUrl', N'Name', N'TwitterUrl') AND [object_id] = OBJECT_ID(N'[blg].[Author]'))
    SET IDENTITY_INSERT [blg].[Author] ON;
INSERT INTO [blg].[Author] ([Id], [AvatarPath], [Biography], [FacebookUrl], [LinkedInUrl], [Name], [TwitterUrl])
VALUES ('1e7c80bb-eaaa-4d36-9e28-573bf9c0e3d4', N'/img/about/andrew.white.png', CONCAT(CAST(N'A highly motivated Senior Software Engineer, Andrew has a wide range of commercial experience in designing, developing, deploying, maintaining, and supporting a variety of systems. He is focused on quality of delivery, continually looking for opportunities to improve across the full software delivery lifecycle.' AS nvarchar(max)), nchar(10), nchar(10), N'Andrew has extensive knowledge of the Microsoft development ecosystem having worked with all versions of the .NET platform to develop enterprise applications.'), NULL, NULL, N'Andy White', NULL),
('50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', N'/img/about/me-profile-sm.jpg', N'I am a senior software engineering and technical leader / Microsoft technologies technical architect, with a strong passion for continuous delivery. I am a firm believer in empowered teams with true DevOps cultures. I encourage responsibility over role, high quality and full stack engineers, showing ownership of the software and its behaviour, end to end, from requirements maturing all the way through to its continual and successful running in Production.', N'https://www.facebook.com/m4rkpollard', N'https://www.linkedin.com/in/mark-pollard-351aa163', N'Mark Pollard', N'https://twitter.com/m4rk5');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AvatarPath', N'Biography', N'FacebookUrl', N'LinkedInUrl', N'Name', N'TwitterUrl') AND [object_id] = OBJECT_ID(N'[blg].[Author]'))
    SET IDENTITY_INSERT [blg].[Author] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name', N'Rank') AND [object_id] = OBJECT_ID(N'[blg].[Category]'))
    SET IDENTITY_INSERT [blg].[Category] ON;
INSERT INTO [blg].[Category] ([Id], [Description], [Name], [Rank])
VALUES ('09a8afe4-d726-43f6-9878-41ca1a4d5b39', CONCAT(CAST(N'Articles talking about how we like to deliver software here at CodeBuildDeploy, using the CodeBuildDeploy software as an example / POC delivery project.' AS nvarchar(max)), nchar(10), nchar(10), N'Includes key areas and concepts such as Continuous Delivery, DevOps Cultures, Automation, Continuous Improvement, Software Engineering Practices and all things Software Delivery.'), N'Software Delivery', 10),
('42eac5c9-5d16-49d4-869d-bf050cdaa0e0', CONCAT(CAST(N'Working from home is a big part of software delivery today. A HomeLab gives me a place to try out the tools and practices I use to build, deploy and run software.' AS nvarchar(max)), nchar(10), nchar(10), N'Here’s how I set up my network, run development environments on Proxmox and connect the lab to Azure for CodeBuildDeploy.'), N'HomeLab Setup', 20),
('fc3cb34b-53c9-4342-a139-9ecf6b134008', CONCAT(CAST(N'An engineers workstation setup is an imperative part of their capability to deliver software effectively, comfortably and productively.' AS nvarchar(max)), nchar(10), nchar(10), N'This section details the setups of the CodeBuildDeploy family. It includes articles on how to setup tools that we find useful.'), N'Workstation Setup', 30);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name', N'Rank') AND [object_id] = OBJECT_ID(N'[blg].[Category]'))
    SET IDENTITY_INSERT [blg].[Category] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
    SET IDENTITY_INSERT [blg].[Tag] ON;
INSERT INTO [blg].[Tag] ([Id], [Description], [Name])
VALUES ('03bbd02b-0b2c-4eff-9874-8561b8bbcafa', N'Linux Operating System''', N'Linux'),
('04e9a93b-dd12-4217-99cb-ece19c0b567f', N'Proxmox Virtual Environment', N'Proxmox'),
('1e82ea7d-e3a9-4911-b8c0-2a632bbba34a', N'Linux Containers', N'LXC'),
('260bdd07-b95f-469b-a58a-ff3c02223ff7', N'Windows Subsystem for Linux', N'WSL'),
('2a0b3209-f46c-45fe-b7d6-8824a09f9504', N'PowerShell Core and Windows PowerShell', N'PowerShell'),
('313135f2-aa40-481b-9646-0e30052b5462', N'Microsoft .Net Framework', N'.NET'),
('37519618-949c-48dd-a099-9f991b950ada', N'Kubernetes / K8s, used for automating deployment, scaling, and management of containers', N'Kubernetes'),
('3e206ed5-3029-4883-bd83-34ee90c96745', N'Oh My Posh shell prompt themes', N'Oh My Posh'),
('41f7feda-af81-4e8c-85bf-0c33188bfeb3', N'Packaging and deploying Kubernetes applications', N'Helm'),
('451c526e-fa0e-42ca-a347-912131719bd5', N'NGINX and Nginx Proxy Manager', N'NGINX'),
('45485ccf-cc1c-40c2-ac9b-c74a17cc2711', N'Windows Operating System', N'Windows'),
('48306da3-dab0-4b0e-b063-0acbaf126891', N'Tracking and planning of project issues', N'Issue Management'),
('4d956b78-210d-400a-bd9a-d1278da64252', N'Debian Linux distribution', N'Debian'),
('5feaaaff-76c9-4376-8ba7-af5314f4721d', N'Infrastructure as code with Terraform', N'Terraform'),
('6961e675-7008-46a5-a75d-1c473ada45ea', N'Git Source Control', N'Git'),
('7000cfed-9064-4de6-a9d2-2cddd72af083', N'GNOME desktop and shell customization', N'GNOME'),
('716cfff3-594a-4074-875b-d5b958807910', N'WireGuard VPN tunnels', N'WireGuard'),
('73dd1c87-742e-4154-b88d-7c2077b90151', N'Unix based Operating System', N'UNIX'),
('79215531-adc8-4635-8777-b1a859eee870', N'Routing, switching and network infrastructure', N'Network'),
('79adf12b-1c17-42c9-9d44-5cce1b9f3c82', N'Ansible Automation', N'Ansible'),
('88131551-e717-47f9-b33d-b985427ae9ee', N'Secure Shell and OpenSSH', N'SSH'),
('8df60d46-9a9d-46e1-b90d-d9bac8110ef7', N'Docker Containers', N'Containers'),
('9b4f494d-7621-483b-87a9-fbb68d480ff9', N'ZFS filesystems, storage pools and snapshots', N'ZFS'),
('9dd59d5f-d44e-4cc1-b16b-ef4ed12688e6', N'FriendlyElec firmware based on OpenWrt', N'FriendlyWrt'),
('a4c739d4-219a-447e-9c38-7e4be5d57f1b', N'Frigate network video recorder and local object detection', N'Frigate'),
('a5b98f7f-be9e-4bf7-9645-db7c5a1aa1f2', N'Network-wide DNS filtering', N'Pi-hole'),
('aaf6114c-a21b-4f55-980f-0754e9db8c96', N'Philips Hue smart lighting and bridge integration', N'Philips Hue'),
('af9d459c-cd32-434f-b500-fc2c0f917ef7', N'DevOps Research and Assessment and software delivery metrics', N'DORA'),
('becbd21d-f175-48fa-a0b1-473920a72709', N'Domain Name System and recursive resolvers', N'DNS'),
('c378fb64-d34a-4e87-890b-70c784a1a546', N'Zigbee devices, coordinators and Zigbee2MQTT', N'Zigbee'),
('ce420bd2-3495-4c1a-bea9-0e0bce3945ae', N'Home Assistant smart home automation and dashboards', N'Home Assistant'),
('e13f38d0-5517-41f5-bdab-89b743709e90', N'Z shell and shell configuration', N'zsh'),
('f02e7311-6c1c-497b-a9f9-7a55132c517b', N'Azure DevOps pipelines and deployments', N'Azure DevOps'),
('f185d5ed-dd0f-44ad-a693-d8b95d23ec54', N'OpenAI Codex and its command-line interface', N'Codex'),
('f4547542-2b7f-4f9e-8a30-01850657a6b2', N'Azure Cloud', N'Azure'),
('f5bc44bf-f42e-447d-8bed-ee6aa59061e3', N'Python scripting language', N'Python'),
('f7e79415-98c9-46ab-a51e-7afd7fbd9c8a', N'Microsoft ASP.NET', N'ASP.NET'),
('fcf1a051-9d46-4f51-bc17-4f19aa7ee28f', N'Google Coral Edge TPU accelerators', N'Coral'),
('ffce6d7e-cf8e-47ca-ae51-64e84db7be33', N'Linux userspace virtual console', N'kmscon');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[blg].[Tag]'))
    SET IDENTITY_INSERT [blg].[Tag] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
    SET IDENTITY_INSERT [blg].[Post] ON;
INSERT INTO [blg].[Post] ([Id], [Author_Id], [Category_Id], [Content], [Description], [Modified], [PostedOn], [Published], [Rank], [ShortDescription], [Title], [UrlSlug])
VALUES ('07a35405-be1e-40b9-b243-ef4f9d2da431', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', 'fc3cb34b-53c9-4342-a139-9ecf6b134008', N'WindowsSshServer', N'Set up Windows 11''s built-in OpenSSH Server feature, use PowerShell 7 as the SSH shell, and fix the Codex launcher for remote sessions.', '2026-10-03T00:00:00.0000000', '2021-12-25T00:00:00.0000000', CAST(1 AS bit), 55, N'Windows OpenSSH and PowerShell over SSH', N'SSH server on Windows', N'windows-ssh-server'),
('0b7fe257-0429-4da1-94a2-89dbaa0aa583', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', 'fc3cb34b-53c9-4342-a139-9ecf6b134008', N'WSLInterop', N'Read how to seamlessly call Linux commands, such as grep, directly from Powershell on you Windows machine.', '2021-09-26T00:00:00.0000000', '2019-10-09T00:00:00.0000000', CAST(1 AS bit), 40, N'Linux commands on Windows', N'WSL Interop', N'WSLInterop'),
('26d005b9-5505-4646-9194-cd8358817ac8', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', 'fc3cb34b-53c9-4342-a139-9ecf6b134008', N'Tools', N'This section lists the tools I frequently use. Some are development tools others utility tools making general day to day working easier.', '2026-12-22T00:00:00.0000000', '2015-03-31T00:00:00.0000000', CAST(1 AS bit), 60, N'My favourite software tools', N'Tools', N'Tools'),
('3e54714a-521d-484c-871c-a85ab52642ea', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', '09a8afe4-d726-43f6-9878-41ca1a4d5b39', N'TrunkBasedDev', N'Trunk Based Development is a branching strategy that operates with no long-running branches. Commits are made directly on main and releases come from builds of main.', '2024-06-08T00:00:00.0000000', '2021-10-11T00:00:00.0000000', CAST(1 AS bit), 30, N'Trunk Based Development', N'Trunk Based Development', N'TrunkBasedDev'),
('5229849a-3b83-4b6e-b75d-f0a2153e2a08', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', '42eac5c9-5d16-49d4-869d-bf050cdaa0e0', N'HomeLabProxmoxCluster', N'The HomeLabs three-node Proxmox cluster, runs home automation, media services, surveillance and workstations', '2026-12-22T00:00:00.0000000', '2026-01-03T00:00:00.0000000', CAST(1 AS bit), 20, N'HomeLab Proxmox cluster setup', N'Proxmox cluster', N'homelab-proxmox-cluster'),
('6181d9cc-ef13-42b3-aa66-ef2dc5b54fae', '1e7c80bb-eaaa-4d36-9e28-573bf9c0e3d4', '09a8afe4-d726-43f6-9878-41ca1a4d5b39', N'ZeroBugs', N'It is impossible for software engineers to continuously produce bug-free, production ready code. Bugs will always exist. This article is about how we effectively handle such issues, acheiving a state of zero bugs backlog.', '2024-06-18T00:00:00.0000000', '2024-06-18T00:00:00.0000000', CAST(1 AS bit), 20, N'Delete all the bugs from your backlog, now!', N'Zero Bugs', N'ZeroBugs'),
('79a91732-fb8b-4e43-aded-1112b6ed61a9', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', '42eac5c9-5d16-49d4-869d-bf050cdaa0e0', N'HomeLabAzureInfrastructure', N'Azure subscriptions extend the HomeLab over WireGuard, with public HTTPS handled by the NanoPi. CodeBuildDeploy uses Terraform to configure its Azure environment on that shared infrastructure.', '2026-12-22T00:00:00.0000000', '2026-11-22T00:00:00.0000000', CAST(1 AS bit), 30, N'Private Azure resources for the HomeLab', N'Azure Infrastructure', N'homelab-azure-infrastructure'),
('84c2efc6-ba79-427b-bcf2-aa95f9c04909', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', '42eac5c9-5d16-49d4-869d-bf050cdaa0e0', N'HomeLabManagementDevice', N'A Beelink BT3 Pro running Debian provides a local console and SSH access for maintaining the HomeLab, with zsh, kmscon, Git and Codex.', '2026-11-15T00:00:00.0000000', '2026-01-03T00:00:00.0000000', CAST(1 AS bit), 40, N'A Beelink BT3 Pro for HomeLab maintenance', N'Management Device', N'homelab-management-device'),
('ba35a94b-5d7b-4763-86b1-b6bb8c8104e7', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', '09a8afe4-d726-43f6-9878-41ca1a4d5b39', N'Dora', N'Use the four DORA metrics and release batch size to spot waterfall-style handoffs and help assess whether your team is acheiving continuous delivery, shipping smaller changes safely.', '2022-12-31T00:00:00.0000000', '2019-12-28T00:00:00.0000000', CAST(1 AS bit), 40, N'Use DORA to ship smaller changes', N'DORA', N'dora'),
('c5fecdc6-549a-41ce-ad63-fc8db2ab4e01', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', 'fc3cb34b-53c9-4342-a139-9ecf6b134008', N'MyShell', N'Having fun customizing my terminal and making my prompt look awesome, with Oh my Posh 3 and Nerd fonts.', '2026-12-22T00:00:00.0000000', '2024-06-10T00:00:00.0000000', CAST(1 AS bit), 20, N'Having fun customizing my PowerShell terminal', N'Oh MY Shell', N'MyShell'),
('ca8d885a-3a24-4c5b-bb33-61a7956b8996', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', 'fc3cb34b-53c9-4342-a139-9ecf6b134008', N'PowerShellRemoting', N'This section talks about how to enable and work with powershell remoting.', '2015-05-31T00:00:00.0000000', '2015-05-31T00:00:00.0000000', CAST(1 AS bit), 50, N'Enable and work with powershell remoting', N'PowerShell Remoting', N'PowerShellRemoting'),
('cd018418-5306-418e-9469-d137d38f3395', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', '42eac5c9-5d16-49d4-869d-bf050cdaa0e0', N'HomeLabNetworkAndEdge', N'The heart of the HomeLab setup is a NanoPI R6s router, running FriendlyElecs OpenWRT variant, WireGuard, Docker, Pi-Hole, NGinx, a secondary PI-Hole on a Raspberry PI 3, all supporting both the 2.5Gb office and 1Gb house networks', '2026-12-22T00:00:00.0000000', '2026-03-29T00:00:00.0000000', CAST(1 AS bit), 10, N'Homelab routing, DNS and private ingress', N'Network and edge', N'homelab-network-and-edge'),
('d1ef2a8d-07bd-49cf-a785-a727567e9fc9', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', 'fc3cb34b-53c9-4342-a139-9ecf6b134008', N'WslAnsible', N'Read how to setup Ansible on Windows Subsystem for Linux, including setting up for seamlessly calling from windows powershell.', '2021-09-25T00:00:00.0000000', '2019-10-09T00:00:00.0000000', CAST(1 AS bit), 30, N'Setting up Ansible on WSL', N'Ansible on WSL', N'WslAnsible'),
('d59f4784-4144-4ead-a1b7-ee829a52903b', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', '42eac5c9-5d16-49d4-869d-bf050cdaa0e0', N'HomeLabFrigate', N'How the HomeLab runs ten cameras with Frigate on a Debian 13 VM, using Docker, Radeon video decoding, USB Coral detection and a tuned Frigate+ model.', '2026-11-22T00:00:00.0000000', '2026-01-03T00:00:00.0000000', CAST(1 AS bit), 50, N'Frigate on Debian with Coral and Radeon', N'Home surveillance with Frigate', N'homelab-frigate'),
('d8632d22-eb92-41a6-b3c4-dc1235846084', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', '09a8afe4-d726-43f6-9878-41ca1a4d5b39', N'DevOpsCLI', N'A container configured with all the CLI tools, scripts and extensions, a full stack DevOps cultured engineer needs for managing Azure environments resources such as AKS clusters.', '2026-12-22T00:00:00.0000000', '2024-06-18T00:00:00.0000000', CAST(1 AS bit), 10, N'Azure Envs CLI container for DevOps teams', N'Azure Envs CLI container', N'devops-cli-azenvs'),
('e0e88c62-c3bf-4ad4-8875-f57f89bc918c', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', 'fc3cb34b-53c9-4342-a139-9ecf6b134008', N'MacThemeOnUbuntu', N'How I set up WhiteSur on Ubuntu 26.04 and wrote a Bash command to switch GNOME Shell, GTK apps and icons together.', '2026-12-22T00:00:00.0000000', '2026-12-13T00:00:00.0000000', CAST(1 AS bit), 10, N'Switching WhiteSur between light and dark', N'Mac theme on Ubuntu', N'mac-theme-on-ubuntu'),
('fe4df39c-4233-482d-850d-e98aabe6c14e', '50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6', '42eac5c9-5d16-49d4-869d-bf050cdaa0e0', N'HomeLabHomeAssistant', N'How the HomeLab uses a custom Home Assistant dashboard to bring together Hue lighting, radiator controls, Aqara blinds, Zigbee sensors, Nest Protect alarms and Frigate cameras.', '2026-11-22T00:00:00.0000000', '2022-12-19T00:00:00.0000000', CAST(1 AS bit), 60, N'Custom dashboard and smart home devices', N'Home Assistant', N'homelab-home-assistant');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Author_Id', N'Category_Id', N'Content', N'Description', N'Modified', N'PostedOn', N'Published', N'Rank', N'ShortDescription', N'Title', N'UrlSlug') AND [object_id] = OBJECT_ID(N'[blg].[Post]'))
    SET IDENTITY_INSERT [blg].[Post] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
    SET IDENTITY_INSERT [blg].[PostTag] ON;
INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
VALUES ('07a35405-be1e-40b9-b243-ef4f9d2da431', '2a0b3209-f46c-45fe-b7d6-8824a09f9504'),
('07a35405-be1e-40b9-b243-ef4f9d2da431', '45485ccf-cc1c-40c2-ac9b-c74a17cc2711'),
('07a35405-be1e-40b9-b243-ef4f9d2da431', '88131551-e717-47f9-b33d-b985427ae9ee'),
('07a35405-be1e-40b9-b243-ef4f9d2da431', 'f185d5ed-dd0f-44ad-a693-d8b95d23ec54'),
('07a35405-be1e-40b9-b243-ef4f9d2da431', 'ffce6d7e-cf8e-47ca-ae51-64e84db7be33'),
('0b7fe257-0429-4da1-94a2-89dbaa0aa583', '03bbd02b-0b2c-4eff-9874-8561b8bbcafa'),
('0b7fe257-0429-4da1-94a2-89dbaa0aa583', '260bdd07-b95f-469b-a58a-ff3c02223ff7'),
('0b7fe257-0429-4da1-94a2-89dbaa0aa583', '2a0b3209-f46c-45fe-b7d6-8824a09f9504'),
('0b7fe257-0429-4da1-94a2-89dbaa0aa583', '45485ccf-cc1c-40c2-ac9b-c74a17cc2711'),
('0b7fe257-0429-4da1-94a2-89dbaa0aa583', '73dd1c87-742e-4154-b88d-7c2077b90151'),
('26d005b9-5505-4646-9194-cd8358817ac8', '260bdd07-b95f-469b-a58a-ff3c02223ff7'),
('26d005b9-5505-4646-9194-cd8358817ac8', '2a0b3209-f46c-45fe-b7d6-8824a09f9504'),
('26d005b9-5505-4646-9194-cd8358817ac8', '45485ccf-cc1c-40c2-ac9b-c74a17cc2711'),
('26d005b9-5505-4646-9194-cd8358817ac8', '6961e675-7008-46a5-a75d-1c473ada45ea'),
('26d005b9-5505-4646-9194-cd8358817ac8', 'f185d5ed-dd0f-44ad-a693-d8b95d23ec54'),
('3e54714a-521d-484c-871c-a85ab52642ea', '6961e675-7008-46a5-a75d-1c473ada45ea'),
('5229849a-3b83-4b6e-b75d-f0a2153e2a08', '03bbd02b-0b2c-4eff-9874-8561b8bbcafa'),
('5229849a-3b83-4b6e-b75d-f0a2153e2a08', '04e9a93b-dd12-4217-99cb-ece19c0b567f'),
('5229849a-3b83-4b6e-b75d-f0a2153e2a08', '1e82ea7d-e3a9-4911-b8c0-2a632bbba34a'),
('5229849a-3b83-4b6e-b75d-f0a2153e2a08', '8df60d46-9a9d-46e1-b90d-d9bac8110ef7'),
('5229849a-3b83-4b6e-b75d-f0a2153e2a08', '9b4f494d-7621-483b-87a9-fbb68d480ff9'),
('6181d9cc-ef13-42b3-aa66-ef2dc5b54fae', '48306da3-dab0-4b0e-b063-0acbaf126891'),
('79a91732-fb8b-4e43-aded-1112b6ed61a9', '37519618-949c-48dd-a099-9f991b950ada'),
('79a91732-fb8b-4e43-aded-1112b6ed61a9', '41f7feda-af81-4e8c-85bf-0c33188bfeb3'),
('79a91732-fb8b-4e43-aded-1112b6ed61a9', '5feaaaff-76c9-4376-8ba7-af5314f4721d'),
('79a91732-fb8b-4e43-aded-1112b6ed61a9', '8df60d46-9a9d-46e1-b90d-d9bac8110ef7'),
('79a91732-fb8b-4e43-aded-1112b6ed61a9', 'f02e7311-6c1c-497b-a9f9-7a55132c517b'),
('79a91732-fb8b-4e43-aded-1112b6ed61a9', 'f4547542-2b7f-4f9e-8a30-01850657a6b2'),
('84c2efc6-ba79-427b-bcf2-aa95f9c04909', '03bbd02b-0b2c-4eff-9874-8561b8bbcafa'),
('84c2efc6-ba79-427b-bcf2-aa95f9c04909', '3e206ed5-3029-4883-bd83-34ee90c96745'),
('84c2efc6-ba79-427b-bcf2-aa95f9c04909', '4d956b78-210d-400a-bd9a-d1278da64252'),
('84c2efc6-ba79-427b-bcf2-aa95f9c04909', '6961e675-7008-46a5-a75d-1c473ada45ea'),
('84c2efc6-ba79-427b-bcf2-aa95f9c04909', '88131551-e717-47f9-b33d-b985427ae9ee'),
('84c2efc6-ba79-427b-bcf2-aa95f9c04909', 'e13f38d0-5517-41f5-bdab-89b743709e90'),
('84c2efc6-ba79-427b-bcf2-aa95f9c04909', 'f185d5ed-dd0f-44ad-a693-d8b95d23ec54'),
('84c2efc6-ba79-427b-bcf2-aa95f9c04909', 'ffce6d7e-cf8e-47ca-ae51-64e84db7be33'),
('ba35a94b-5d7b-4763-86b1-b6bb8c8104e7', 'af9d459c-cd32-434f-b500-fc2c0f917ef7'),
('c5fecdc6-549a-41ce-ad63-fc8db2ab4e01', '03bbd02b-0b2c-4eff-9874-8561b8bbcafa'),
('c5fecdc6-549a-41ce-ad63-fc8db2ab4e01', '260bdd07-b95f-469b-a58a-ff3c02223ff7'),
('c5fecdc6-549a-41ce-ad63-fc8db2ab4e01', '2a0b3209-f46c-45fe-b7d6-8824a09f9504'),
('c5fecdc6-549a-41ce-ad63-fc8db2ab4e01', '3e206ed5-3029-4883-bd83-34ee90c96745'),
('c5fecdc6-549a-41ce-ad63-fc8db2ab4e01', '45485ccf-cc1c-40c2-ac9b-c74a17cc2711');
INSERT INTO [blg].[PostTag] ([Post_Id], [Tag_Id])
VALUES ('ca8d885a-3a24-4c5b-bb33-61a7956b8996', '2a0b3209-f46c-45fe-b7d6-8824a09f9504'),
('ca8d885a-3a24-4c5b-bb33-61a7956b8996', '45485ccf-cc1c-40c2-ac9b-c74a17cc2711'),
('cd018418-5306-418e-9469-d137d38f3395', '03bbd02b-0b2c-4eff-9874-8561b8bbcafa'),
('cd018418-5306-418e-9469-d137d38f3395', '451c526e-fa0e-42ca-a347-912131719bd5'),
('cd018418-5306-418e-9469-d137d38f3395', '716cfff3-594a-4074-875b-d5b958807910'),
('cd018418-5306-418e-9469-d137d38f3395', '79215531-adc8-4635-8777-b1a859eee870'),
('cd018418-5306-418e-9469-d137d38f3395', '8df60d46-9a9d-46e1-b90d-d9bac8110ef7'),
('cd018418-5306-418e-9469-d137d38f3395', '9dd59d5f-d44e-4cc1-b16b-ef4ed12688e6'),
('cd018418-5306-418e-9469-d137d38f3395', 'a5b98f7f-be9e-4bf7-9645-db7c5a1aa1f2'),
('cd018418-5306-418e-9469-d137d38f3395', 'becbd21d-f175-48fa-a0b1-473920a72709'),
('d1ef2a8d-07bd-49cf-a785-a727567e9fc9', '03bbd02b-0b2c-4eff-9874-8561b8bbcafa'),
('d1ef2a8d-07bd-49cf-a785-a727567e9fc9', '260bdd07-b95f-469b-a58a-ff3c02223ff7'),
('d1ef2a8d-07bd-49cf-a785-a727567e9fc9', '2a0b3209-f46c-45fe-b7d6-8824a09f9504'),
('d1ef2a8d-07bd-49cf-a785-a727567e9fc9', '45485ccf-cc1c-40c2-ac9b-c74a17cc2711'),
('d1ef2a8d-07bd-49cf-a785-a727567e9fc9', '73dd1c87-742e-4154-b88d-7c2077b90151'),
('d1ef2a8d-07bd-49cf-a785-a727567e9fc9', '79adf12b-1c17-42c9-9d44-5cce1b9f3c82'),
('d59f4784-4144-4ead-a1b7-ee829a52903b', '03bbd02b-0b2c-4eff-9874-8561b8bbcafa'),
('d59f4784-4144-4ead-a1b7-ee829a52903b', '04e9a93b-dd12-4217-99cb-ece19c0b567f'),
('d59f4784-4144-4ead-a1b7-ee829a52903b', '4d956b78-210d-400a-bd9a-d1278da64252'),
('d59f4784-4144-4ead-a1b7-ee829a52903b', '8df60d46-9a9d-46e1-b90d-d9bac8110ef7'),
('d59f4784-4144-4ead-a1b7-ee829a52903b', 'a4c739d4-219a-447e-9c38-7e4be5d57f1b'),
('d59f4784-4144-4ead-a1b7-ee829a52903b', 'fcf1a051-9d46-4f51-bc17-4f19aa7ee28f'),
('d8632d22-eb92-41a6-b3c4-dc1235846084', '03bbd02b-0b2c-4eff-9874-8561b8bbcafa'),
('d8632d22-eb92-41a6-b3c4-dc1235846084', '37519618-949c-48dd-a099-9f991b950ada'),
('d8632d22-eb92-41a6-b3c4-dc1235846084', '45485ccf-cc1c-40c2-ac9b-c74a17cc2711'),
('d8632d22-eb92-41a6-b3c4-dc1235846084', '73dd1c87-742e-4154-b88d-7c2077b90151'),
('d8632d22-eb92-41a6-b3c4-dc1235846084', '8df60d46-9a9d-46e1-b90d-d9bac8110ef7'),
('d8632d22-eb92-41a6-b3c4-dc1235846084', 'f4547542-2b7f-4f9e-8a30-01850657a6b2'),
('e0e88c62-c3bf-4ad4-8875-f57f89bc918c', '03bbd02b-0b2c-4eff-9874-8561b8bbcafa'),
('e0e88c62-c3bf-4ad4-8875-f57f89bc918c', '7000cfed-9064-4de6-a9d2-2cddd72af083'),
('fe4df39c-4233-482d-850d-e98aabe6c14e', '04e9a93b-dd12-4217-99cb-ece19c0b567f'),
('fe4df39c-4233-482d-850d-e98aabe6c14e', 'a4c739d4-219a-447e-9c38-7e4be5d57f1b'),
('fe4df39c-4233-482d-850d-e98aabe6c14e', 'aaf6114c-a21b-4f55-980f-0754e9db8c96'),
('fe4df39c-4233-482d-850d-e98aabe6c14e', 'c378fb64-d34a-4e87-890b-70c784a1a546'),
('fe4df39c-4233-482d-850d-e98aabe6c14e', 'ce420bd2-3495-4c1a-bea9-0e0bce3945ae');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Post_Id', N'Tag_Id') AND [object_id] = OBJECT_ID(N'[blg].[PostTag]'))
    SET IDENTITY_INSERT [blg].[PostTag] OFF;

CREATE INDEX [IX_Post_Author_Id] ON [blg].[Post] ([Author_Id]);

CREATE INDEX [IX_Post_Category_Id] ON [blg].[Post] ([Category_Id]);

CREATE INDEX [IX_PostTag_Tag_Id] ON [blg].[PostTag] ([Tag_Id]);

INSERT INTO [blg].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240523111930_InitialCreate', N'10.0.15');

COMMIT;
GO

