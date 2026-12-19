# SCAB Unity checkout

The SCAB changes are on `main` at commit `9435979fe0436f47a160ee0d039532e91e0df637`.

From the existing Unity project checkout:

```bash
git fetch origin
git checkout main
git pull --ff-only origin main
git checkout 9435979 -- UnityProjects/SCAB
```

Open `/home/ubuntu/UnityProjects/SCAB` in the Unity editor after applying the files.

The repository contains the SCAB files changed by the annex, wardrobe, mirror, and staff-room work. It does not contain generated Unity `Library`, `Logs`, or local build output.
