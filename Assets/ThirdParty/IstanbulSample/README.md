# Realistic Istanbul City Vol. 02 — Free Bakkal & Street Sample
UBE Dev | v1.0 | FBX + PBR textures

Try a small Istanbul corner shop (bakkal) with matching furniture and street pieces. All nine pieces are individual static FBX meshes, not an assembled scene.

## Included
- One 8 × 10 m corner shop shell: shop_shell_bakkal_8x10.
- Three furnishings: shelving (fx_shelf_flat_L1), deli counter (fx_deli_counter_L1), and glass-door cooler (fx_fridge_door_L0).
- Three road modules: straight, 90-degree bend, and T-junction.
- Two street details: a steel bollard and a manhole cover.
- The referenced texture files and a material-to-texture map (materials.json).

## Quick start
1. Extract the entire zip. Keep its Models and Textures folders together.
2. Import the FBX files from Models. Work in metres and leave model import scale at 1.0. To furnish the shop, put the shelf and cooler against side or rear walls, then set the deli counter where it leaves a clear walk from the entrance.
3. Use materials.json to match the material names in your importer to their textures. Set base-color maps to sRGB and normal, ambient-occlusion, and packed material maps to non-color/linear. The packed metallic/smoothness maps use metallic in the red channel and smoothness in alpha; invert smoothness for an engine that takes roughness. The Blender FBX importer may require assigning textures manually.
4. For Unreal Engine, use FBX import with Convert Scene enabled, Force Front X Axis off, and import scale 1.0. FBX provides geometry; recreate materials and collisions as needed in your engine.

This sample does not include an assembled scene, Unity prefabs, extra LOD meshes, gameplay, or a native Unreal project.

Use the assets under LICENSE.txt. See LICENSES_THIRD_PARTY.md for bundled CC0 textures and credits.
Full Realistic Istanbul City Vol. 02 pack: https://ube-dev.itch.io/realistic-istanbul-city-vol02
