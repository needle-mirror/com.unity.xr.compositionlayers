---
uid: xr-layer-known-issues
---

# Known Issues

Review known limitations and issues in this package.

* Equirect layer type - When running your application on an Android head-mounted display (HMD) with the Equirect layer set to a 360 Central Angle, you may see a vertical 1px seam in the sphere.
* Unsupported layer types - When a provider plug-in composites layers on a device that doesn't support a layer's type, such as Cylinder, Equirect, or Cube, that layer doesn't render. The layer doesn't render through emulation instead, and other layers in the scene still render. For the layer types a device supports, refer to the documentation for your provider plug-in and device.
* Color Scale and Bias emulation with Tile-Only Mode - When **Tile-Only Mode** is enabled on the Universal Render Pipeline (URP) Renderer, a **Color Scale and Bias** component on the default scene layer can't be emulated. The effect needs intermediate textures, which Tile-Only Mode doesn't allow, so URP logs errors and the Game view is black. To avoid the errors, disable **Tile-Only Mode** to preview the effect, or disable the **Color Scale and Bias** component on the default scene layer.
