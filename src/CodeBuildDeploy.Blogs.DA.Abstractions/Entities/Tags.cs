namespace CodeBuildDeploy.Blogs.DA.Entities
{
    public static class Tags
    {
        public static IEnumerable<Tag> GetDefault()
        {
            return
            [
                new() { Id = new Guid("313135f2-aa40-481b-9646-0e30052b5462"), Name = ".NET", Description = "Microsoft .Net Framework" },
                new() { Id = new Guid("2a0b3209-f46c-45fe-b7d6-8824a09f9504"), Name = "PowerShell", Description = "PowerShell Core and Windows PowerShell" },
                new() { Id = new Guid("f7e79415-98c9-46ab-a51e-7afd7fbd9c8a"), Name = "ASP.NET", Description = "Microsoft ASP.NET" },
                new() { Id = new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711"), Name = "Windows", Description = "Windows Operating System" },
                new() { Id = new Guid("73dd1c87-742e-4154-b88d-7c2077b90151"), Name = "UNIX", Description = "Unix based Operating System" },
                new() { Id = new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa"), Name = "Linux", Description = "Linux Operating System'" },
                new() { Id = new Guid("f5bc44bf-f42e-447d-8bed-ee6aa59061e3"), Name = "Python", Description = "Python scripting language" },
                new() { Id = new Guid("f4547542-2b7f-4f9e-8a30-01850657a6b2"), Name = "Azure", Description = "Azure Cloud" },
                new() { Id = new Guid("79adf12b-1c17-42c9-9d44-5cce1b9f3c82"), Name = "Ansible", Description = "Ansible Automation" },
                new() { Id = new Guid("6961e675-7008-46a5-a75d-1c473ada45ea"), Name = "Git", Description = "Git Source Control" },
                new() { Id = new Guid("8df60d46-9a9d-46e1-b90d-d9bac8110ef7"), Name = "Containers", Description = "Docker Containers" },
                new() { Id = new Guid("37519618-949c-48dd-a099-9f991b950ada"), Name = "Kubernetes", Description = "Kubernetes / K8s, used for automating deployment, scaling, and management of containers" },
                new() { Id = new Guid("48306da3-dab0-4b0e-b063-0acbaf126891"), Name = "Issue Management", Description = "Tracking and planning of project issues" },
                new() { Id = new Guid("79215531-adc8-4635-8777-b1a859eee870"), Name = "Network", Description = "Routing, switching and network infrastructure" },
                new() { Id = new Guid("9dd59d5f-d44e-4cc1-b16b-ef4ed12688e6"), Name = "FriendlyWrt", Description = "FriendlyElec firmware based on OpenWrt" },
                new() { Id = new Guid("becbd21d-f175-48fa-a0b1-473920a72709"), Name = "DNS", Description = "Domain Name System and recursive resolvers" },
                new() { Id = new Guid("a5b98f7f-be9e-4bf7-9645-db7c5a1aa1f2"), Name = "Pi-hole", Description = "Network-wide DNS filtering" },
                new() { Id = new Guid("451c526e-fa0e-42ca-a347-912131719bd5"), Name = "NGINX", Description = "NGINX and Nginx Proxy Manager" },
                new() { Id = new Guid("716cfff3-594a-4074-875b-d5b958807910"), Name = "WireGuard", Description = "WireGuard VPN tunnels" },
                new() { Id = new Guid("04e9a93b-dd12-4217-99cb-ece19c0b567f"), Name = "Proxmox", Description = "Proxmox Virtual Environment" },
                new() { Id = new Guid("9b4f494d-7621-483b-87a9-fbb68d480ff9"), Name = "ZFS", Description = "ZFS filesystems, storage pools and snapshots" },
                new() { Id = new Guid("1e82ea7d-e3a9-4911-b8c0-2a632bbba34a"), Name = "LXC", Description = "Linux Containers" },
                new() { Id = new Guid("5feaaaff-76c9-4376-8ba7-af5314f4721d"), Name = "Terraform", Description = "Infrastructure as code with Terraform" },
                new() { Id = new Guid("f02e7311-6c1c-497b-a9f9-7a55132c517b"), Name = "Azure DevOps", Description = "Azure DevOps pipelines and deployments" },
                new() { Id = new Guid("41f7feda-af81-4e8c-85bf-0c33188bfeb3"), Name = "Helm", Description = "Packaging and deploying Kubernetes applications" },
                new() { Id = new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7"), Name = "WSL", Description = "Windows Subsystem for Linux" },
                new() { Id = new Guid("3e206ed5-3029-4883-bd83-34ee90c96745"), Name = "Oh My Posh", Description = "Oh My Posh shell prompt themes" },
                new() { Id = new Guid("7000cfed-9064-4de6-a9d2-2cddd72af083"), Name = "GNOME", Description = "GNOME desktop and shell customization" },
                new() { Id = new Guid("88131551-e717-47f9-b33d-b985427ae9ee"), Name = "SSH", Description = "Secure Shell and OpenSSH" },
                new() { Id = new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54"), Name = "Codex", Description = "OpenAI Codex and its command-line interface" },
                new() { Id = new Guid("ffce6d7e-cf8e-47ca-ae51-64e84db7be33"), Name = "kmscon", Description = "Linux userspace virtual console" },
                new() { Id = new Guid("af9d459c-cd32-434f-b500-fc2c0f917ef7"), Name = "DORA", Description = "DevOps Research and Assessment and software delivery metrics" },
                new() { Id = new Guid("4d956b78-210d-400a-bd9a-d1278da64252"), Name = "Debian", Description = "Debian Linux distribution" },
                new() { Id = new Guid("e13f38d0-5517-41f5-bdab-89b743709e90"), Name = "zsh", Description = "Z shell and shell configuration" },
                new() { Id = new Guid("a4c739d4-219a-447e-9c38-7e4be5d57f1b"), Name = "Frigate", Description = "Frigate network video recorder and local object detection" },
                new() { Id = new Guid("fcf1a051-9d46-4f51-bc17-4f19aa7ee28f"), Name = "Coral", Description = "Google Coral Edge TPU accelerators" },
                new() { Id = new Guid("ce420bd2-3495-4c1a-bea9-0e0bce3945ae"), Name = "Home Assistant", Description = "Home Assistant smart home automation and dashboards" },
                new() { Id = new Guid("c378fb64-d34a-4e87-890b-70c784a1a546"), Name = "Zigbee", Description = "Zigbee devices, coordinators and Zigbee2MQTT" },
                new() { Id = new Guid("aaf6114c-a21b-4f55-980f-0754e9db8c96"), Name = "Philips Hue", Description = "Philips Hue smart lighting and bridge integration" },
                new() { Id = new Guid("fecef25a-9a1e-4ea8-b987-fec7597b6a00"), Name = "Immich", Description = "Immich photo and video management" },
                new() { Id = new Guid("2017a12c-71c7-4230-9939-10b865e9b916"), Name = "AI", Description = "Artificial intelligence, coding agents, and machine learning in practice" },
                new() { Id = new Guid("538063db-7710-4d42-b977-bd261b228fe1"), Name = "Claude", Description = "Anthropic Claude models, Claude Code, and hosted Claude inference" },
                new() { Id = new Guid("74a794aa-a6af-4a16-98c9-6beb31a3da14"), Name = "OpenCode", Description = "The OpenCode terminal coding agent and its model providers" },
                new() { Id = new Guid("7103c347-df75-4c81-9237-d99eacb932a4"), Name = "DeepSeek", Description = "DeepSeek models for coding and reasoning" },
                new() { Id = new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41"), Name = "Terminal", Description = "Terminal applications, shells, and command-line workflows" },
                new() { Id = new Guid("fc29dfc0-ee51-41d3-bdea-3a5bca88149a"), Name = "Microsoft Foundry", Description = "Deploying and using AI models in Microsoft Foundry on Azure" },
                new() { Id = new Guid("08b8adf7-7861-4bd9-bad2-4bc17b7244f2"), Name = "Fireworks AI", Description = "Hosted model inference through Fireworks AI" },
                new() { Id = new Guid("fd6823d1-cc1d-49c0-b960-2df7c09acd5b"), Name = "Gemini", Description = "Google Gemini models, hosted inference, and Google AI plans" },
                new() { Id = new Guid("8893bb21-5df6-4d65-98a7-1ab052ee7708"), Name = "Antigravity", Description = "Google Antigravity and its terminal coding agent" },
                new() { Id = new Guid("5fe13ace-f069-41d9-90b0-3636d41b1d02"), Name = "Amazon Bedrock", Description = "Managed model inference through Amazon Bedrock on AWS" },
                new() { Id = new Guid("e16eeca7-0dd6-4459-a2fc-e535202baa33"), Name = "Local Inference", Description = "Running AI models locally, including hardware and runtime choices" }
            ];
        }
    }
}
