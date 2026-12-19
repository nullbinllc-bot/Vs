# SCAB Unity handoff

- Unity 2022.3.62f3
- Open `Assets/Scenes/SCAB.unity`.
- Sector 01 is `Assets/Scenes/SectorOneEnvironment.unity`.

Included changes

- Shop and staff-room authoring code
- Saved Sector 01 annex scene
- Inset metal and wood controls with raised gray lettering
- Textured kick hammer assets
- OG Badge display and Buy, Equip, and Unequip states
- Shop and wardrobe layout adjustments
- Editor validation and scene-authoring tools

Before a build

1. Open SectorOneEnvironment and verify annex placement.
2. Run `SCAB.AnnexPhotos.Run` for a preview.
3. Bake lighting from Unity's Lighting window. The command-line bake stalled during material import, so it was left for the editor.
4. Run the project validation before packaging.
