# Hunter Reborn – Game Server

**Provided by CreCraft Studios**

Hunter Reborn is a community-driven preservation project focused on bringing the original theHunter Classic experience back to life.

This repository contains the **game server** for Hunter Reborn. It provides the backend functionality for the game client.

This repository does not contain the Hunter Reborn API.

---

## Project Architecture

Hunter Reborn is separated into independently maintained components.

| Component | Description |
|---|---|
| [Hunter Reborn Website](https://github.com/CreCraft-Studios/HunterReborn-Website) | Static frontend website. |
| [Hunter Reborn API](https://github.com/CreCraft-Studios/HunterReborn-API) | Backend API responsible for website and account-related services. |
| Hunter Reborn Game Server | Backend services responsible for communicating with the original theHunter Classic game client and providing game functionality (this repository). |
| [Hunter Reborn Launcher](https://github.com/CreCraft-Studios/HunterRebornLauncher) | Windows application used to launch and connect the original game client. |
| [Hunter Reborn News](https://github.com/CreCraft-Studios/HunterReborn) | Hosts the JSON files used by the news window. |

Each component has its own repository and serves a separate purpose.

**Important:** Cloning this repository alone will not provide a complete, operational Hunter Reborn installation. The corresponding services must be configured and available for functionality that depends on them.

---

## Installation and Configuration

The Hunter Reborn Game Server is designed to run as a Docker container. Prebuilt images are published through GitHub Container Registry (GHCR).

### Configuration

The Game Server uses an `appsettings.json` file for its configuration.

Configuration can be supplied in either of the following ways:

- **Environment Variables:** Use environment variables to override the corresponding settings in `appsettings.json`.
- **Direct Configuration:** Edit `appsettings.json` directly to configure the Game Server.

For a full explanation of the available settings and how to configure them, see [CONFIG](CONFIG.md).

### Docker Deployment (Recommended)

Docker is the recommended deployment method.

**Pull the latest image:**

```bash
docker pull ghcr.io/crecraft-studios/hunterreborn-gameserver:latest
```

When deploying the container, provide your configuration through environment variables or by mounting your own `appsettings.json` file.

It is recommended that you mount `appsettings.json` as a Docker volume. This keeps your configuration separate from the Docker image and ensures your settings are retained when updating the container.

### Manual Deployment (Without Docker)

If you choose to host the Game Server without Docker, you will need to configure the application manually.

You can either edit `appsettings.json` directly or supply the equivalent environment variables.

Make sure the Game Server is configured to communicate with your Hunter Reborn API server and that their authentication settings match.

Docker is recommended because it provides a more consistent deployment environment and reduces the amount of manual configuration required.