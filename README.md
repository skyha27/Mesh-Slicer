# Mesh Slicer

A real-time mesh slicing system built in Unity. This project demonstrates how to split triangulated meshes at runtime, generate new mesh geometry from the resulting pieces, and create closed surfaces along the slicing plane.

## Components

- **Slicer:** Attached to the slicing object; handles the slicing interaction and defines the cutting plane.
- **Sliceable:** Attached to an object that can be sliced; configures material behavior for generated geometry.
- **Mesh Creator:** Attached to a separate GameObject in the hierarchy; handles the creation of new meshes from the sliced geometry.

## Sliceable Object Requirements

A sliceable object must contain the following components:

- Transform
- Mesh Filter
- Mesh Renderer
- Rigidbody
- Mesh Collider
  - Convex: Enabled
  - Is Trigger: Enabled
- Box Collider
- Sliceable (Script)
- Base Material

<p align="center">
  <img width="505" src="https://github.com/user-attachments/assets/6be8f092-c27c-4afa-8c0a-1d475d2f3622" alt="Sliceable apple inspector" />
  <br>
  <em>Inspector configuration for a triangulated apple mesh.</em>
</p>

## Sample Scene Hierarchy

The scene contains separate GameObjects for the Slicer, Mesh Creator, and sliceable objects.

<p align="center">
  <img width="723" src="https://github.com/user-attachments/assets/1f03ad99-b837-43cd-a006-3ab018f6b20b" alt="Sample scene hierarchy" />
  <br>
  <em>Example Unity scene hierarchy showing the organization of the mesh slicing system.</em>
</p>

## Sliceable Script

The Sliceable script provides configurable material settings for the generated geometry.
**Maintain Material:** When enabled, the generated interior cap surfaces retain the original object's material. When disabled, the configured orientation-specific cap material is applied instead. Cap materials are assigned according to the slicing plane's orientation relative to the intersected mesh's local coordinate space (XY, XZ, or YZ).

## Sources

Resources used in the development of this project:

- [How to Slice Meshes in Unity](https://youtu.be/BVCNDUcnE1o?si=t4Gf2IjXOozwJ4EZ) — YouTube tutorial
- [How to Create a Mesh from Code](https://youtu.be/gmuHI_wsOgI?si=UcpNajV3Ew4i7VSL) — YouTube tutorial
- *Computer Graphics: Principles and Practice*, 3rd Edition — James D. Foley, Andries van Dam, Steven K. Feiner, John F. Hughes, and David F. Sklar. See page 68 for relevant computer graphics concepts.

## Models and Assets Used

- [Knife Model](https://sketchfab.com/3d-models/classic-knife-c68ba456280e44148ecf325d1cc5cf62)
- [Apple Model](https://sketchfab.com/3d-models/low-poly-apple-game-ready-0176be079c2449e7aaebfb652910a854)
