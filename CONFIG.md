# Hunter Reborn Game Server – Configuration Guide

This document explains the configuration options available in the Hunter Reborn Game Server appsettings.json file.

All settings should be configured before starting the Game Server.

---

## Configuration Structure

```json
{
  "config": {
    "root": "",
    "gameserver": "",
    "static": "",
    "avatar": "",
    "icons": "",
    "ping_timeout": 60
  },
  "send_update_delay": 3,
  "Requests": {
    "backend_url": "",
    "agent": "",
    "key": "",
    "hash": ""
  }
}
```

---

## 1. Domain Configuration (`config`)

These settings define the domains used by the Hunter Reborn services and website.

| Setting | Description | Example |
|---|---|---|
| `root` | Main domain of the Hunter Reborn frontend website. | `https://thehunter.com` |
| `gameserver` | Domain used to access the Hunter Reborn Game Server. | `https://gameserver.thehunter.com` |
| `static` | Domain hosting static website content. | `https://static.thehunter.com` |
| `avatar` | Domain used to serve player avatars. | `https://avatar.thehunter.com` |
| `icons` | Full URL to the icons directory on the static website. | `https://static.thehunter.com/static/img/icons/` |

**Important – Icons URL:** The `icons` value must end with a forward slash (`/`). The Game Server appends the icon filename to this path when constructing icon URLs.

---

## 2. Game Server Settings (`config`)

### `ping_timeout`

Defines how many seconds the Game Server waits without receiving a packet from a connected game client before ending the active hunt.

**Example:** A value of `60` means the hunt will be ended if no packets are received from the client for 60 seconds.

---

## 3. Update Settings

### `send_update_delay`

Defines the delay, in seconds, between update notifications sent by the Game Server to the API when there are updates to report.

**Example:** A value of `3` means the Game Server waits 3 seconds between sending updates when updates are available.

---

## 4. API Communication (`Requests`)

These settings configure communication between the Hunter Reborn Game Server and the Hunter Reborn API.

| Setting | Description |
|---|---|
| `backend_url` | Full URL of the Hunter Reborn API server, including the protocol and any required port. |
| `agent` | User-Agent string used by the Game Server when sending requests to the API. Must match the API server's `GS_AGENT` environment variable. |
| `key` | Plain-text shared secret token used by the Game Server when authenticating requests to the API. |
| `hash` | SHA-256 hash of the plain-text secret token from API server's `KEY` envrionment variable. |

Keep the plain-text token and its hash private. Do not publish these values in public repositories or share them with unauthorised parties.

---

## 5. Configuration Checklist

Before starting the Game Server, make sure:

- [ ] All website and service domains are configured correctly.
- [ ] The `icons` URL ends with a trailing `/`.
- [ ] `ping_timeout` is set to the desired timeout in seconds.
- [ ] `send_update_delay` is configured.
- [ ] `backend_url` points to the correct API server.
- [ ] `agent` matches the API server's `GS_AGENT` environment variable.
- [ ] `key` contains the plain-text shared secret.
- [ ] `hash` contains the SHA-256 hash of  API server's `KEY` environment variable.