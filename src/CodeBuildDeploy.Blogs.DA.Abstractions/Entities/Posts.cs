namespace CodeBuildDeploy.Blogs.DA.Entities
{
    public static class Posts
    {
        public static IEnumerable<Post> GetDefault()
        {
            return
            [
                new() {
                    Id = new Guid("26d005b9-5505-4646-9194-cd8358817ac8"),
                    Title = "Tools",
                    ShortDescription = "My favourite software tools",
                    Description = "This section lists the tools I frequently use. Some are development tools others utility tools making general day to day working easier.",
                    Content = "Tools",
                    Published = true,
                    PostedOn = DateTime.Parse("2015-03-31 00:00:00"),
                    Modified = DateTime.Parse("2026-12-22 00:00:00"),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.WorkstationSetupId,
                    Rank = 60,
                    UrlSlug = "Tools" },
                
                new() {
                    Id = new Guid("ca8d885a-3a24-4c5b-bb33-61a7956b8996"),
                    Title = "PowerShell Remoting",
                    ShortDescription = "Enable and work with powershell remoting",
                    Description = "This section talks about how to enable and work with powershell remoting.",
                    Content = "PowerShellRemoting",
                    Published = true,
                    PostedOn = DateTime.Parse("2015-05-31 00:00:00"),
                    Modified = DateTime.Parse("2015-05-31 00:00:00"),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.WorkstationSetupId,
                    Rank = 50,
                    UrlSlug = "PowerShellRemoting" },

                new() {
                    Id = new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"),
                    Title = "WSL Interop",
                    ShortDescription = "Linux commands on Windows",
                    Description = "Read how to seamlessly call Linux commands, such as grep, directly from Powershell on you Windows machine.",
                    Content = "WSLInterop",
                    Published = true,
                    PostedOn = DateTime.Parse("2019-10-09 00:00:00"),
                    Modified = new DateTime(2021, 9, 26),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.WorkstationSetupId,
                    Rank = 40,
                    UrlSlug = "WSLInterop" },

                new() {
                    Id = new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"),
                    Title = "Ansible on WSL",
                    ShortDescription = "Setting up Ansible on WSL",
                    Description = "Read how to setup Ansible on Windows Subsystem for Linux, including setting up for seamlessly calling from windows powershell.",
                    Content = "WslAnsible",
                    Published = true,
                    PostedOn = DateTime.Parse("2019-10-09 00:00:00"),
                    Modified = new DateTime(2021, 9, 25),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.WorkstationSetupId,
                    Rank = 30,
                    UrlSlug = "WslAnsible" },
                
                new() {
                    Id = new Guid("3e54714a-521d-484c-871c-a85ab52642ea"),
                    Title = "Trunk Based Development",
                    ShortDescription = "Trunk Based Development",
                    Description = "Trunk Based Development is a branching strategy that operates with no long-running branches. Commits are made directly on main and releases come from builds of main.",
                    Content = "TrunkBasedDev",
                    Published = true,
                    PostedOn = DateTime.Parse("2021-10-11 00:00:00"),
                    Modified = DateTime.Parse("2024-06-08 00:00:00"),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.SoftwareDeliveryId,
                    Rank = 30,
                    UrlSlug = "TrunkBasedDev" },

                new() {
                    Id = new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"),
                    Title = "Oh MY Shell",
                    ShortDescription = "Having fun customizing my PowerShell terminal",
                    Description = "Having fun customizing my terminal and making my prompt look awesome, with Oh my Posh 3 and Nerd fonts.",
                    Content = "MyShell",
                    Published = true,
                    PostedOn = DateTime.Parse("2024-06-10 00:00:00"),
                    Modified = DateTime.Parse("2026-12-22 00:00:00"),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.WorkstationSetupId,
                    Rank = 20,
                    UrlSlug = "MyShell" },

                new() {
                    Id = new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"),
                    Title = "Azure Envs CLI container",
                    ShortDescription = "Azure Envs CLI container for DevOps teams",
                    Description = "A container configured with all the CLI tools, scripts and extensions, a full stack DevOps cultured engineer needs for managing Azure environments resources such as AKS clusters.",
                    Content = "DevOpsCLI",
                    Published = true,
                    PostedOn = DateTime.Parse("2024-06-18 00:00:00"),
                    Modified = DateTime.Parse("2026-12-22 00:00:00"),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.SoftwareDeliveryId,
                    Rank = 10,
                    UrlSlug = "devops-cli-azenvs" },


                new() {
                    Id = new Guid("6181d9cc-ef13-42b3-aa66-ef2dc5b54fae"),
                    Title = "Zero Bugs",
                    ShortDescription = "Delete all the bugs from your backlog, now!",
                    Description = "It is impossible for software engineers to continuously produce bug-free, production ready code. Bugs will always exist. This article is about how we effectively handle such issues, acheiving a state of zero bugs backlog.",
                    Content = "ZeroBugs",
                    Published = true,
                    PostedOn = DateTime.Parse("2024-06-18 00:00:00"),
                    Modified = DateTime.Parse("2024-06-18 00:00:00"),
                    AuthorId = Authors.AndyWhiteId,
                    CategoryId = Categories.SoftwareDeliveryId,
                    Rank = 20,
                    UrlSlug = "ZeroBugs" },

                new()
                {
                    Id = new Guid("ba35a94b-5d7b-4763-86b1-b6bb8c8104e7"),
                    Title = "DORA",
                    ShortDescription = "Use DORA to ship smaller changes",
                    Description = "Use the four DORA metrics and release batch size to spot waterfall-style handoffs and help assess whether your team is acheiving continuous delivery, shipping smaller changes safely.",
                    Content = "Dora",
                    Published = true,
                    PostedOn = new DateTime(2019, 12, 28),
                    Modified = new DateTime(2022, 12, 31),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.SoftwareDeliveryId,
                    Rank = 40,
                    UrlSlug = "dora"
                },

                new()
                {
                    Id = new Guid("cd018418-5306-418e-9469-d137d38f3395"),
                    Title = "Network and edge",
                    ShortDescription = "Homelab routing, DNS and private ingress",
                    Description = "The heart of the HomeLab setup is a NanoPI R6s router, running FriendlyElecs OpenWRT variant, WireGuard, Docker, Pi-Hole, NGinx, a secondary PI-Hole on a Raspberry PI 3, all supporting both the 2.5Gb office and 1Gb house networks",
                    Content = "HomeLabNetworkAndEdge",
                    Published = true,
                    PostedOn = new DateTime(2026, 3, 29),
                    Modified = new DateTime(2026, 12, 22),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.HomeLabSetupId,
                    Rank = 10,
                    UrlSlug = "homelab-network-and-edge"
                },

                new()
                {
                    Id = new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"),
                    Title = "Proxmox cluster",
                    ShortDescription = "HomeLab Proxmox cluster setup",
                    Description = "The HomeLabs three-node Proxmox cluster, runs home automation, media services, surveillance and workstations",
                    Content = "HomeLabProxmoxCluster",
                    Published = true,
                    PostedOn = new DateTime(2026, 1, 3),
                    Modified = new DateTime(2026, 12, 22),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.HomeLabSetupId,
                    Rank = 20,
                    UrlSlug = "homelab-proxmox-cluster"
                },

                new()
                {
                    Id = new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"),
                    Title = "Azure Infrastructure",
                    ShortDescription = "Private Azure resources for the HomeLab",
                    Description = "Azure subscriptions extend the HomeLab over WireGuard, with public HTTPS handled by the NanoPi. CodeBuildDeploy uses Terraform to configure its Azure environment on that shared infrastructure.",
                    Content = "HomeLabAzureInfrastructure",
                    Published = true,
                    PostedOn = new DateTime(2026, 11, 22),
                    Modified = new DateTime(2026, 12, 22),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.HomeLabSetupId,
                    Rank = 30,
                    UrlSlug = "homelab-azure-infrastructure"
                },

                new()
                {
                    Id = new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"),
                    Title = "Management Device",
                    ShortDescription = "A Beelink BT3 Pro for HomeLab maintenance",
                    Description = "A Beelink BT3 Pro running Debian provides a local console and SSH access for maintaining the HomeLab, with zsh, kmscon, Git and Codex.",
                    Content = "HomeLabManagementDevice",
                    Published = true,
                    PostedOn = new DateTime(2026, 1, 3),
                    Modified = new DateTime(2026, 11, 15),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.HomeLabSetupId,
                    Rank = 40,
                    UrlSlug = "homelab-management-device"
                },

                new()
                {
                    Id = new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"),
                    Title = "Home surveillance with Frigate",
                    ShortDescription = "Frigate on Debian with Coral and Radeon",
                    Description = "How the HomeLab runs ten cameras with Frigate on a Debian 13 VM, using Docker, Radeon video decoding, USB Coral detection and a tuned Frigate+ model.",
                    Content = "HomeLabFrigate",
                    Published = true,
                    PostedOn = new DateTime(2026, 1, 3),
                    Modified = new DateTime(2026, 11, 22),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.HomeLabSetupId,
                    Rank = 50,
                    UrlSlug = "homelab-frigate"
                },

                new()
                {
                    Id = new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"),
                    Title = "Home Assistant",
                    ShortDescription = "Custom dashboard and smart home devices",
                    Description = "How the HomeLab uses a custom Home Assistant dashboard to bring together Hue lighting, radiator controls, Aqara blinds, Zigbee sensors, Nest Protect alarms and Frigate cameras.",
                    Content = "HomeLabHomeAssistant",
                    Published = true,
                    PostedOn = new DateTime(2022, 12, 19),
                    Modified = new DateTime(2026, 11, 22),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.HomeLabSetupId,
                    Rank = 60,
                    UrlSlug = "homelab-home-assistant"
                },

                new()
                {
                    Id = new Guid("8adbdd78-c595-4cab-b316-a981fbc87110"),
                    Title = "Immich",
                    ShortDescription = "NAS photo library and Python album imports",
                    Description = "How the HomeLab runs Immich in a Proxmox container, indexes a NAS-backed photo library and uses Python to rebuild albums from the existing folder structure.",
                    Content = "HomeLabImmich",
                    Published = true,
                    PostedOn = new DateTime(2026, 1, 3),
                    Modified = new DateTime(2026, 1, 3),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.HomeLabSetupId,
                    Rank = 70,
                    UrlSlug = "homelab-immich"
                },

                new()
                {
                    Id = new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"),
                    Title = "SSH server on Windows",
                    ShortDescription = "Windows OpenSSH and PowerShell over SSH",
                    Description = "Set up Windows 11's built-in OpenSSH Server feature, use PowerShell 7 as the SSH shell, and fix the Codex launcher for remote sessions.",
                    Content = "WindowsSshServer",
                    Published = true,
                    PostedOn = new DateTime(2021, 12, 25),
                    Modified = new DateTime(2026, 10, 3),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.WorkstationSetupId,
                    Rank = 55,
                    UrlSlug = "windows-ssh-server"
                },

                new()
                {
                    Id = new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"),
                    Title = "Mac theme on Ubuntu",
                    ShortDescription = "Switching WhiteSur between light and dark",
                    Description = "How I set up WhiteSur on Ubuntu 26.04 and wrote a Bash command to switch GNOME Shell, GTK apps and icons together.",
                    Content = "MacThemeOnUbuntu",
                    Published = true,
                    PostedOn = new DateTime(2026, 12, 13),
                    Modified = new DateTime(2026, 12, 22),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.WorkstationSetupId,
                    Rank = 10,
                    UrlSlug = "mac-theme-on-ubuntu"
                },

                new()
                {
                    Id = new Guid("b71ce019-8929-456a-a4da-101585f13d92"),
                    Title = "OpenCode with serverless DeepSeek models",
                    ShortDescription = "Serverless DeepSeek on Foundry and Fireworks",
                    Description = "Install OpenCode on Windows, configure Microsoft Foundry and Fireworks AI, and switch between serverless DeepSeek models in the terminal.",
                    Content = "OpenCodeServerlessDeepSeek",
                    Published = true,
                    PostedOn = new DateTime(2026, 12, 30),
                    Modified = new DateTime(2026, 12, 30),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.WorkstationSetupId,
                    Rank = 5,
                    UrlSlug = "opencode-serverless-deepseek"
                },

                new()
                {
                    Id = new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"),
                    Title = "Coding agents and models",
                    ShortDescription = "Terminal agents, coding models and hosting",
                    Description = "How agentic coding works in OpenCode, Claude Code and Codex, how to compare coding models, and when to use cloud inference, a subscription or local hardware.",
                    Content = "CodingAgents",
                    Published = true,
                    PostedOn = new DateTime(2026, 12, 30),
                    Modified = new DateTime(2026, 12, 30),
                    AuthorId = Authors.MarkPollardId,
                    CategoryId = Categories.SoftwareDeliveryId,
                    Rank = 5,
                    UrlSlug = "coding-agents"
                }
            ];
        }
    }
}
