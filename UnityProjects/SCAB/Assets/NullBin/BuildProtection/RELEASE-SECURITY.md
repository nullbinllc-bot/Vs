# SCAB release security

Photon Voice credentials are not stored in Unity assets. The prefab contains an empty API key and must receive a short-lived session credential from the authenticated backend.

Keep keystores, backend credentials, webhook URLs, PlayFab secret keys, Photon secret keys, and database connection strings on the server or in an ignored local file.

Unity meshes and textures shipped to a client can be extracted by a determined user. Obfuscation and encryption can raise the effort, but they cannot make client assets secret. Keep proprietary source assets out of public APK and repository release folders, use compressed runtime bundles when practical, and rotate any credential that was previously embedded in a build.
