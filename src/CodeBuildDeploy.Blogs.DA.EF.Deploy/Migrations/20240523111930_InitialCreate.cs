using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "blg");

            migrationBuilder.CreateTable(
                name: "Author",
                schema: "blg",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Biography = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    AvatarPath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LinkedInUrl = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    TwitterUrl = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    FacebookUrl = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Author", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Category",
                schema: "blg",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tag",
                schema: "blg",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tag", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Post",
                schema: "blg",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UrlSlug = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Published = table.Column<bool>(type: "bit", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: true),
                    PostedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Author_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Category_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Post", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Post_Author_Author_Id",
                        column: x => x.Author_Id,
                        principalSchema: "blg",
                        principalTable: "Author",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Post_Category_Category_Id",
                        column: x => x.Category_Id,
                        principalSchema: "blg",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PostTag",
                schema: "blg",
                columns: table => new
                {
                    Post_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Tag_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostTag", x => new { x.Post_Id, x.Tag_Id });
                    table.ForeignKey(
                        name: "FK_PostTag_Post_Post_Id",
                        column: x => x.Post_Id,
                        principalSchema: "blg",
                        principalTable: "Post",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PostTag_Tag_Tag_Id",
                        column: x => x.Tag_Id,
                        principalSchema: "blg",
                        principalTable: "Tag",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "Author",
                columns: new[] { "Id", "AvatarPath", "Biography", "FacebookUrl", "LinkedInUrl", "Name", "TwitterUrl" },
                values: new object[,]
                {
                    { new Guid("1e7c80bb-eaaa-4d36-9e28-573bf9c0e3d4"), "/img/about/andrew.white.png", "A highly motivated Senior Software Engineer, Andrew has a wide range of commercial experience in designing, developing, deploying, maintaining, and supporting a variety of systems. He is focused on quality of delivery, continually looking for opportunities to improve across the full software delivery lifecycle.\n\nAndrew has extensive knowledge of the Microsoft development ecosystem having worked with all versions of the .NET platform to develop enterprise applications.", null, null, "Andy White", null },
                    { new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), "/img/about/me-profile-sm.jpg", "I am a senior software engineering and technical leader / Microsoft technologies technical architect, with a strong passion for continuous delivery. I am a firm believer in empowered teams with true DevOps cultures. I encourage responsibility over role, high quality and full stack engineers, showing ownership of the software and its behaviour, end to end, from requirements maturing all the way through to its continual and successful running in Production.", "https://www.facebook.com/m4rkpollard", "https://www.linkedin.com/in/mark-pollard-351aa163", "Mark Pollard", "https://twitter.com/m4rk5" }
                });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "Category",
                columns: new[] { "Id", "Description", "Name", "Rank" },
                values: new object[,]
                {
                    { new Guid("09a8afe4-d726-43f6-9878-41ca1a4d5b39"), "Articles talking about how we like to deliver software here at CodeBuildDeploy, using the CodeBuildDeploy software as an example / POC delivery project.\n\nIncludes key areas and concepts such as Continuous Delivery, DevOps Cultures, Automation, Continuous Improvement, Software Engineering Practices and all things Software Delivery.", "Software Delivery", 10 },
                    { new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"), "Working from home is a big part of software delivery today. A HomeLab gives me a place to try out the tools and practices I use to build, deploy and run software.\n\nHere’s how I set up my network, run development environments on Proxmox and connect the lab to Azure for CodeBuildDeploy.", "HomeLab Setup", 20 },
                    { new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"), "An engineers workstation setup is an imperative part of their capability to deliver software effectively, comfortably and productively.\n\nThis section details the setups of the CodeBuildDeploy family. It includes articles on how to setup tools that we find useful.", "Workstation Setup", 30 }
                });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa"), "Linux Operating System'", "Linux" },
                    { new Guid("04e9a93b-dd12-4217-99cb-ece19c0b567f"), "Proxmox Virtual Environment", "Proxmox" },
                    { new Guid("1e82ea7d-e3a9-4911-b8c0-2a632bbba34a"), "Linux Containers", "LXC" },
                    { new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7"), "Windows Subsystem for Linux", "WSL" },
                    { new Guid("2a0b3209-f46c-45fe-b7d6-8824a09f9504"), "PowerShell Core and Windows PowerShell", "PowerShell" },
                    { new Guid("313135f2-aa40-481b-9646-0e30052b5462"), "Microsoft .Net Framework", ".NET" },
                    { new Guid("37519618-949c-48dd-a099-9f991b950ada"), "Kubernetes / K8s, used for automating deployment, scaling, and management of containers", "Kubernetes" },
                    { new Guid("3e206ed5-3029-4883-bd83-34ee90c96745"), "Oh My Posh shell prompt themes", "Oh My Posh" },
                    { new Guid("41f7feda-af81-4e8c-85bf-0c33188bfeb3"), "Packaging and deploying Kubernetes applications", "Helm" },
                    { new Guid("451c526e-fa0e-42ca-a347-912131719bd5"), "NGINX and Nginx Proxy Manager", "NGINX" },
                    { new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711"), "Windows Operating System", "Windows" },
                    { new Guid("48306da3-dab0-4b0e-b063-0acbaf126891"), "Tracking and planning of project issues", "Issue Management" },
                    { new Guid("4d956b78-210d-400a-bd9a-d1278da64252"), "Debian Linux distribution", "Debian" },
                    { new Guid("5feaaaff-76c9-4376-8ba7-af5314f4721d"), "Infrastructure as code with Terraform", "Terraform" },
                    { new Guid("6961e675-7008-46a5-a75d-1c473ada45ea"), "Git Source Control", "Git" },
                    { new Guid("7000cfed-9064-4de6-a9d2-2cddd72af083"), "GNOME desktop and shell customization", "GNOME" },
                    { new Guid("716cfff3-594a-4074-875b-d5b958807910"), "WireGuard VPN tunnels", "WireGuard" },
                    { new Guid("73dd1c87-742e-4154-b88d-7c2077b90151"), "Unix based Operating System", "UNIX" },
                    { new Guid("79215531-adc8-4635-8777-b1a859eee870"), "Routing, switching and network infrastructure", "Network" },
                    { new Guid("79adf12b-1c17-42c9-9d44-5cce1b9f3c82"), "Ansible Automation", "Ansible" },
                    { new Guid("88131551-e717-47f9-b33d-b985427ae9ee"), "Secure Shell and OpenSSH", "SSH" },
                    { new Guid("8df60d46-9a9d-46e1-b90d-d9bac8110ef7"), "Docker Containers", "Containers" },
                    { new Guid("9b4f494d-7621-483b-87a9-fbb68d480ff9"), "ZFS filesystems, storage pools and snapshots", "ZFS" },
                    { new Guid("9dd59d5f-d44e-4cc1-b16b-ef4ed12688e6"), "FriendlyElec firmware based on OpenWrt", "FriendlyWrt" },
                    { new Guid("a4c739d4-219a-447e-9c38-7e4be5d57f1b"), "Frigate network video recorder and local object detection", "Frigate" },
                    { new Guid("a5b98f7f-be9e-4bf7-9645-db7c5a1aa1f2"), "Network-wide DNS filtering", "Pi-hole" },
                    { new Guid("aaf6114c-a21b-4f55-980f-0754e9db8c96"), "Philips Hue smart lighting and bridge integration", "Philips Hue" },
                    { new Guid("af9d459c-cd32-434f-b500-fc2c0f917ef7"), "DevOps Research and Assessment and software delivery metrics", "DORA" },
                    { new Guid("becbd21d-f175-48fa-a0b1-473920a72709"), "Domain Name System and recursive resolvers", "DNS" },
                    { new Guid("c378fb64-d34a-4e87-890b-70c784a1a546"), "Zigbee devices, coordinators and Zigbee2MQTT", "Zigbee" },
                    { new Guid("ce420bd2-3495-4c1a-bea9-0e0bce3945ae"), "Home Assistant smart home automation and dashboards", "Home Assistant" },
                    { new Guid("e13f38d0-5517-41f5-bdab-89b743709e90"), "Z shell and shell configuration", "zsh" },
                    { new Guid("f02e7311-6c1c-497b-a9f9-7a55132c517b"), "Azure DevOps pipelines and deployments", "Azure DevOps" },
                    { new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54"), "OpenAI Codex and its command-line interface", "Codex" },
                    { new Guid("f4547542-2b7f-4f9e-8a30-01850657a6b2"), "Azure Cloud", "Azure" },
                    { new Guid("f5bc44bf-f42e-447d-8bed-ee6aa59061e3"), "Python scripting language", "Python" },
                    { new Guid("f7e79415-98c9-46ab-a51e-7afd7fbd9c8a"), "Microsoft ASP.NET", "ASP.NET" },
                    { new Guid("fcf1a051-9d46-4f51-bc17-4f19aa7ee28f"), "Google Coral Edge TPU accelerators", "Coral" },
                    { new Guid("ffce6d7e-cf8e-47ca-ae51-64e84db7be33"), "Linux userspace virtual console", "kmscon" }
                });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "Post",
                columns: new[] { "Id", "Author_Id", "Category_Id", "Content", "Description", "Modified", "PostedOn", "Published", "Rank", "ShortDescription", "Title", "UrlSlug" },
                values: new object[,]
                {
                    { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"), "WindowsSshServer", "Set up Windows 11's built-in OpenSSH Server feature, use PowerShell 7 as the SSH shell, and fix the Codex launcher for remote sessions.", new DateTime(2026, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 55, "Windows OpenSSH and PowerShell over SSH", "SSH server on Windows", "windows-ssh-server" },
                    { new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"), "WSLInterop", "Read how to seamlessly call Linux commands, such as grep, directly from Powershell on you Windows machine.", new DateTime(2021, 9, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 40, "Linux commands on Windows", "WSL Interop", "WSLInterop" },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"), "Tools", "This section lists the tools I frequently use. Some are development tools others utility tools making general day to day working easier.", new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2015, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 60, "My favourite software tools", "Tools", "Tools" },
                    { new Guid("3e54714a-521d-484c-871c-a85ab52642ea"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("09a8afe4-d726-43f6-9878-41ca1a4d5b39"), "TrunkBasedDev", "Trunk Based Development is a branching strategy that operates with no long-running branches. Commits are made directly on main and releases come from builds of main.", new DateTime(2024, 6, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 30, "Trunk Based Development", "Trunk Based Development", "TrunkBasedDev" },
                    { new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"), "HomeLabProxmoxCluster", "The HomeLabs three-node Proxmox cluster, runs home automation, media services, surveillance and workstations", new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 20, "HomeLab Proxmox cluster setup", "Proxmox cluster", "homelab-proxmox-cluster" },
                    { new Guid("6181d9cc-ef13-42b3-aa66-ef2dc5b54fae"), new Guid("1e7c80bb-eaaa-4d36-9e28-573bf9c0e3d4"), new Guid("09a8afe4-d726-43f6-9878-41ca1a4d5b39"), "ZeroBugs", "It is impossible for software engineers to continuously produce bug-free, production ready code. Bugs will always exist. This article is about how we effectively handle such issues, acheiving a state of zero bugs backlog.", new DateTime(2024, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 20, "Delete all the bugs from your backlog, now!", "Zero Bugs", "ZeroBugs" },
                    { new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"), "HomeLabAzureInfrastructure", "Azure subscriptions extend the HomeLab over WireGuard, with public HTTPS handled by the NanoPi. CodeBuildDeploy uses Terraform to configure its Azure environment on that shared infrastructure.", new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 30, "Private Azure resources for the HomeLab", "Azure Infrastructure", "homelab-azure-infrastructure" },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"), "HomeLabManagementDevice", "A Beelink BT3 Pro running Debian provides a local console and SSH access for maintaining the HomeLab, with zsh, kmscon, Git and Codex.", new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 40, "A Beelink BT3 Pro for HomeLab maintenance", "Management Device", "homelab-management-device" },
                    { new Guid("ba35a94b-5d7b-4763-86b1-b6bb8c8104e7"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("09a8afe4-d726-43f6-9878-41ca1a4d5b39"), "Dora", "Use the four DORA metrics and release batch size to spot waterfall-style handoffs and help assess whether your team is acheiving continuous delivery, shipping smaller changes safely.", new DateTime(2022, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 40, "Use DORA to ship smaller changes", "DORA", "dora" },
                    { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"), "MyShell", "Having fun customizing my terminal and making my prompt look awesome, with Oh my Posh 3 and Nerd fonts.", new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 20, "Having fun customizing my PowerShell terminal", "Oh MY Shell", "MyShell" },
                    { new Guid("ca8d885a-3a24-4c5b-bb33-61a7956b8996"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"), "PowerShellRemoting", "This section talks about how to enable and work with powershell remoting.", new DateTime(2015, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2015, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 50, "Enable and work with powershell remoting", "PowerShell Remoting", "PowerShellRemoting" },
                    { new Guid("cd018418-5306-418e-9469-d137d38f3395"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"), "HomeLabNetworkAndEdge", "The heart of the HomeLab setup is a NanoPI R6s router, running FriendlyElecs OpenWRT variant, WireGuard, Docker, Pi-Hole, NGinx, a secondary PI-Hole on a Raspberry PI 3, all supporting both the 2.5Gb office and 1Gb house networks", new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "Homelab routing, DNS and private ingress", "Network and edge", "homelab-network-and-edge" },
                    { new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"), "WslAnsible", "Read how to setup Ansible on Windows Subsystem for Linux, including setting up for seamlessly calling from windows powershell.", new DateTime(2021, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 30, "Setting up Ansible on WSL", "Ansible on WSL", "WslAnsible" },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"), "HomeLabFrigate", "How the HomeLab runs ten cameras with Frigate on a Debian 13 VM, using Docker, Radeon video decoding, USB Coral detection and a tuned Frigate+ model.", new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 50, "Frigate on Debian with Coral and Radeon", "Home surveillance with Frigate", "homelab-frigate" },
                    { new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("09a8afe4-d726-43f6-9878-41ca1a4d5b39"), "DevOpsCLI", "A container configured with all the CLI tools, scripts and extensions, a full stack DevOps cultured engineer needs for managing Azure environments resources such as AKS clusters.", new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "Azure Envs CLI container for DevOps teams", "Azure Envs CLI container", "devops-cli-azenvs" },
                    { new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"), "MacThemeOnUbuntu", "How I set up WhiteSur on Ubuntu 26.04 and wrote a Bash command to switch GNOME Shell, GTK apps and icons together.", new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "Switching WhiteSur between light and dark", "Mac theme on Ubuntu", "mac-theme-on-ubuntu" },
                    { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"), "HomeLabHomeAssistant", "How the HomeLab uses a custom Home Assistant dashboard to bring together Hue lighting, radiator controls, Aqara blinds, Zigbee sensors, Nest Protect alarms and Frigate cameras.", new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 60, "Custom dashboard and smart home devices", "Home Assistant", "homelab-home-assistant" }
                });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[,]
                {
                    { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("2a0b3209-f46c-45fe-b7d6-8824a09f9504") },
                    { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") },
                    { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("88131551-e717-47f9-b33d-b985427ae9ee") },
                    { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54") },
                    { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("ffce6d7e-cf8e-47ca-ae51-64e84db7be33") },
                    { new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"), new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7") },
                    { new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"), new Guid("2a0b3209-f46c-45fe-b7d6-8824a09f9504") },
                    { new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") },
                    { new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"), new Guid("73dd1c87-742e-4154-b88d-7c2077b90151") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("2a0b3209-f46c-45fe-b7d6-8824a09f9504") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("6961e675-7008-46a5-a75d-1c473ada45ea") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54") },
                    { new Guid("3e54714a-521d-484c-871c-a85ab52642ea"), new Guid("6961e675-7008-46a5-a75d-1c473ada45ea") },
                    { new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"), new Guid("04e9a93b-dd12-4217-99cb-ece19c0b567f") },
                    { new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"), new Guid("1e82ea7d-e3a9-4911-b8c0-2a632bbba34a") },
                    { new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"), new Guid("8df60d46-9a9d-46e1-b90d-d9bac8110ef7") },
                    { new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"), new Guid("9b4f494d-7621-483b-87a9-fbb68d480ff9") },
                    { new Guid("6181d9cc-ef13-42b3-aa66-ef2dc5b54fae"), new Guid("48306da3-dab0-4b0e-b063-0acbaf126891") },
                    { new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"), new Guid("37519618-949c-48dd-a099-9f991b950ada") },
                    { new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"), new Guid("41f7feda-af81-4e8c-85bf-0c33188bfeb3") },
                    { new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"), new Guid("5feaaaff-76c9-4376-8ba7-af5314f4721d") },
                    { new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"), new Guid("8df60d46-9a9d-46e1-b90d-d9bac8110ef7") },
                    { new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"), new Guid("f02e7311-6c1c-497b-a9f9-7a55132c517b") },
                    { new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"), new Guid("f4547542-2b7f-4f9e-8a30-01850657a6b2") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("3e206ed5-3029-4883-bd83-34ee90c96745") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("4d956b78-210d-400a-bd9a-d1278da64252") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("6961e675-7008-46a5-a75d-1c473ada45ea") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("88131551-e717-47f9-b33d-b985427ae9ee") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("e13f38d0-5517-41f5-bdab-89b743709e90") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("ffce6d7e-cf8e-47ca-ae51-64e84db7be33") },
                    { new Guid("ba35a94b-5d7b-4763-86b1-b6bb8c8104e7"), new Guid("af9d459c-cd32-434f-b500-fc2c0f917ef7") },
                    { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7") },
                    { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("2a0b3209-f46c-45fe-b7d6-8824a09f9504") },
                    { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("3e206ed5-3029-4883-bd83-34ee90c96745") },
                    { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") },
                    { new Guid("ca8d885a-3a24-4c5b-bb33-61a7956b8996"), new Guid("2a0b3209-f46c-45fe-b7d6-8824a09f9504") },
                    { new Guid("ca8d885a-3a24-4c5b-bb33-61a7956b8996"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") },
                    { new Guid("cd018418-5306-418e-9469-d137d38f3395"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("cd018418-5306-418e-9469-d137d38f3395"), new Guid("451c526e-fa0e-42ca-a347-912131719bd5") },
                    { new Guid("cd018418-5306-418e-9469-d137d38f3395"), new Guid("716cfff3-594a-4074-875b-d5b958807910") },
                    { new Guid("cd018418-5306-418e-9469-d137d38f3395"), new Guid("79215531-adc8-4635-8777-b1a859eee870") },
                    { new Guid("cd018418-5306-418e-9469-d137d38f3395"), new Guid("8df60d46-9a9d-46e1-b90d-d9bac8110ef7") },
                    { new Guid("cd018418-5306-418e-9469-d137d38f3395"), new Guid("9dd59d5f-d44e-4cc1-b16b-ef4ed12688e6") },
                    { new Guid("cd018418-5306-418e-9469-d137d38f3395"), new Guid("a5b98f7f-be9e-4bf7-9645-db7c5a1aa1f2") },
                    { new Guid("cd018418-5306-418e-9469-d137d38f3395"), new Guid("becbd21d-f175-48fa-a0b1-473920a72709") },
                    { new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"), new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7") },
                    { new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"), new Guid("2a0b3209-f46c-45fe-b7d6-8824a09f9504") },
                    { new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") },
                    { new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"), new Guid("73dd1c87-742e-4154-b88d-7c2077b90151") },
                    { new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"), new Guid("79adf12b-1c17-42c9-9d44-5cce1b9f3c82") },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("04e9a93b-dd12-4217-99cb-ece19c0b567f") },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("4d956b78-210d-400a-bd9a-d1278da64252") },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("8df60d46-9a9d-46e1-b90d-d9bac8110ef7") },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("a4c739d4-219a-447e-9c38-7e4be5d57f1b") },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("fcf1a051-9d46-4f51-bc17-4f19aa7ee28f") },
                    { new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"), new Guid("37519618-949c-48dd-a099-9f991b950ada") },
                    { new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") },
                    { new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"), new Guid("73dd1c87-742e-4154-b88d-7c2077b90151") },
                    { new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"), new Guid("8df60d46-9a9d-46e1-b90d-d9bac8110ef7") },
                    { new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"), new Guid("f4547542-2b7f-4f9e-8a30-01850657a6b2") },
                    { new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"), new Guid("7000cfed-9064-4de6-a9d2-2cddd72af083") },
                    { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("04e9a93b-dd12-4217-99cb-ece19c0b567f") },
                    { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("a4c739d4-219a-447e-9c38-7e4be5d57f1b") },
                    { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("aaf6114c-a21b-4f55-980f-0754e9db8c96") },
                    { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("c378fb64-d34a-4e87-890b-70c784a1a546") },
                    { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("ce420bd2-3495-4c1a-bea9-0e0bce3945ae") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Post_Author_Id",
                schema: "blg",
                table: "Post",
                column: "Author_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Post_Category_Id",
                schema: "blg",
                table: "Post",
                column: "Category_Id");

            migrationBuilder.CreateIndex(
                name: "IX_PostTag_Tag_Id",
                schema: "blg",
                table: "PostTag",
                column: "Tag_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PostTag",
                schema: "blg");

            migrationBuilder.DropTable(
                name: "Post",
                schema: "blg");

            migrationBuilder.DropTable(
                name: "Tag",
                schema: "blg");

            migrationBuilder.DropTable(
                name: "Author",
                schema: "blg");

            migrationBuilder.DropTable(
                name: "Category",
                schema: "blg");
        }
    }
}
