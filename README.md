# WOL-PowerManager 0.5.0.999 for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/system-utilities/automation/wol-powermanager
- Original author(s): jojo1411, seppi2204
- Licence: GNU General Public License (per the original extension listing).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Clean-room 1.39 rebuild of WOL-PowerManager (author seppi2204, version 0.5.0.4): sends Wake-on-LAN magic packets when MediaPortal starts and stops.

## Status

| Item | Value |
|---|---|
| Version | 0.5.0.999 |
| Package | `WOLPowerManager-0.5.0.999.mpe1` |
| Target | AnyCPU, .NET 4.7.2, MediaPortal 1.39 |
| Build | 0 errors |
| Runtime | MediaPortal 1.39 x64 loads `WOLPowerManager.dll` 0.5.0.999 and starts it; LAN capture on UDP port 9 received 102-byte magic packet for configured MAC `00:11:22:33:44:55` (log `WOLPowerManager: sent wake packet ... (MediaPortal start)`) |
| MPE1 probe | Preflight PASS; install/uninstall probe OK |
| Package GUID | `b7d1e9a2-5c34-4f61-9f7e-0d2a6c8b1e54` (new; original package download was unavailable) |

## Behaviour

- Process plugin with setup form; targets are stored in `MediaPortal.xml` section `wolpowermanager`, key `targets`, format `MAC|Broadcast;MAC|Broadcast`.
- `Start()` and `Stop()` send a standard 102-byte magic packet to each configured target on UDP port 9.
- Setup form allows adding/removing MAC/broadcast entries with validation.
