---
uid: xr-layers-changelog
---
# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [2.7.0] - 2026-12-18

### Added
* Added `TexturesExtension.SourceTexture` and `CompositionLayerManager.MainCameraCache`, which replace `sourceTexture` and `mainCameraCache`.
* Added the `CompositionLayerDataAttribute.SuggestedExtensionTypes` property, which reads and writes the value of the misspelled `SuggestedExtenstionTypes` field and works as an attribute named argument.
* Added the protected `LayerUIScale` properties `TexturesExtension`, `CanvasRect`, `CanvasSizeX`, `CanvasSizeY`, `CanvasScaleX` and `CanvasScaleY`, which read and write the values of the fields they replace.
* Added the `MirrorViewRenderer.AlphaBlendMode` property, which reads and writes the value of the `AlphaMode` field.
* Added the protected `CompositionLayerExtension.ReportChange` and `LayerData.ReportChange` methods, which report a state change that `UpdateValue` can't detect, for example when a collection or texture is modified in place.

### Deprecated
* Deprecated `TexturesExtension.sourceTexture` and `CompositionLayerManager.mainCameraCache`. Use `SourceTexture` and `MainCameraCache` instead. The old names will be removed in a future release.
* Deprecated the `CompositionLayerDataAttribute.SuggestedExtenstionTypes` field. Use the `SuggestedExtensionTypes` property instead. The field remains so existing attribute usages keep compiling, and it will be removed in a future release.
* Deprecated the protected `LayerUIScale` fields `texturesExtension`, `canvasRect`, `canvasSizeX`, `canvasSizeY`, `canvasScaleX` and `canvasScaleY`. Use the new protected properties instead. The fields remain so subclasses keep compiling, and they will be removed in a future release.
* Deprecated calling `CompositionLayerExtension.Awake`, `OnEnable`, `OnDisable`, and `OnDestroy` directly. Unity invokes these callbacks itself, and calling them by hand can register or unregister an extension twice. They are marked obsolete and will become `protected` in a future release. Overrides keep working and compile with a warning that they override an obsolete member.
* Deprecated the following types, which are helpers, custom editors, and build machinery that Unity discovers by reflection: `CompositionLayerAnalyticsBuildProcessor`, `CompositionLayerProjectValidation`, `CompositionLayerProjectValidationRuleSetup`, `CompositionLayerBuildValidationRule`, `CompositionLayersRuntimeSettingsEditor`, `UIHandleEditor`, `UIFocusEditor`, `InteractiveUIMirrorEditor`, `InteractableUIMirrorResolutionEditor`, `MirrorViewRendererEditor`, `ProjectionEyeRigUtil` and `GraphicsSettingsHelpers`. They keep working exactly as before, and code that references them compiles with a warning. They will be removed in a future release.
* Deprecated the `ImageFilters` members that only the package and its platform providers use: the `RenderPipeline` enum, the `HDRParams`, `BlitParams`, `TargetParams` and `MirrorViewParams` structs, and the `Blit`, `BlitMirrorView`, `BeginBatch` and `EndBatch` methods. `ImageFilters.AlphaMode`, which `MirrorViewRenderer` exposes, is unchanged. They keep working and compile with a warning, and will be removed in a future release.
* Deprecated the `MirrorViewRenderer.AlphaMode` field. Use the `AlphaBlendMode` property instead. The field remains so code that passes it by `ref` or `out` keeps compiling, and it will be removed in a future release.
* Deprecated `CompositionLayersRuntimeSettings.Instance`. It has no replacement. Configure the settings in the **Inspector** of the `CompositionLayersRuntimeSettings` asset. `Instance` keeps working, and it will be removed in a future release.
* Deprecated `CompositionLayersRuntimeSettings.EmulationInStandalone`. The **Emulation In Standalone** setting keeps working, and code that reads the property compiles with a warning. It will be removed in a future release.
* Deprecated the `CompositionLayerExtension.ReportStateChange` and `LayerData.ReportStateChange` fields. Call `ReportChange` instead. The fields keep working, and they will become internal in a future release.
* Deprecated the `CompositionLayersRuntimeSettings` splash screen properties `PassthroughSplashScreenEnabled`, `EnableSplashScreen`, `SplashImage`, `BackgroundType`, `BackgroundColor`, `SplashDuration`, `FadeInDuration`, `FadeOutDuration`, `FollowSpeed`, `FollowDistance`, `LockToHorizon`, `LayerType`, `QuadLayerData` and `CylinderLayerData`. They have no replacement, because splash screen settings are configured in the **Inspector** of the `CompositionLayersRuntimeSettings` asset and aren't meant to be read from scripts. The splash screen settings and their behavior are unchanged, and code that reads these properties compiles with a warning. They will be removed in a future release.

### Changed
* Changed the Editor to remove a Projection Eye Rig's cameras when a script changes the layer to another layer type, whether the layer renders natively or through emulation. You can undo the change.

### Fixed
* Fixed Projection Eye Rig layers so they keep their cameras and continue to render when composition layer emulation restarts, such as when you turn the **Emulation In Scene** setting off and on in **Edit** > **Preferences** > **XR** > **Composition Layers**. ([UUM-160120](https://issuetracker.unity3d.com/product/unity/issues/guid/UUM-160120))

## [2.6.1] - 2026-10-16

### Removed
* Removed the **Window > XR > Composition Layers > Project Validation** menu item. It opened the same Project Validation page that XR Plug-in Management provides under **Project Settings > XR Plug-in Management > Project Validation**.

### Fixed
* Fixed the Composition Layer component's Reset (inspector menu) which cleared the layer's `LayerData`, and left the layer with no type/data and collapsed the Composition Layer and Source Textures inspectors. ([UUM-147687](https://issuetracker.unity3d.com/product/unity/issues/guid/UUM-147687))

* Fixed a `NullReferenceException` ("SerializedObject of SerializedProperty has been Disposed") that was thrown when undoing a layer type change in the Composition Layer inspector. ([UUM-147688](https://issuetracker.unity3d.com/product/unity/issues/guid/UUM-147688))

* Fixed `InteractableUIMirror` so that a UI Panel layer created before installing the XR Interaction Toolkit finishes its setup and renders once the XR Interaction Toolkit is installed. ([UUM-144204](https://issuetracker.unity3d.com/product/unity/issues/guid/UUM-144204))

* Fixed `InteractableUIMirror` rendering blank and not responding to input when its scene was created by a script or in batch mode.
* Fixed an obsolete API warning (CS0618) for `EditorUtility.InstanceIDToObject` from the Composition Layer Hierarchy window icon in Unity 6.3.

## [2.6.0] - 2026-09-03

### Added
* Added a Dynamic Texture option to the source texture component. When enabled, the layer's swapchain image is rewritten every frame, so textures whose contents are updated externally on the GPU (such as native plugin or AHardwareBuffer-backed `Texture2D` objects) no longer appear static.
* Added a `Mip Mode` option to the source texture component that controls how a Local Texture's mip levels reach the layer swapchain: `CopyFromSource`, `AutoGenerate`, or `None` (default). See the [Source Textures component](xref:xr-layers-source-textures) documentation for details.
* Added an inspector warning to the Equirect layer when the Upper Vertical Angle is at or below the Lower Vertical Angle.

### Fixed
* Fixed per-frame managed allocations in `CompositionLayerManager` caused by `CompositionLayerManager.LayerInfo` not implementing `IEquatable<LayerInfo>`.
* Fixed `InteractableUIMirror` so that XRI input continues to work correctly when switching a composition layer's type at runtime via `ChangeLayerDataType`.
* Fixed `InteractableUIMirror` so that interactive UI controls like sliders, scrollbars, scroll views, and joystick scrolling work correctly on composition layer canvases.
* Fixed the Default Scene Layer so it is reliably found after domain reload, scene reopening, and other editor lifecycle events, and no longer produces an error when duplicated.
* Fixed documentation to clarify that single-pass instanced (SPI) rendering and GPU Instancing are supported for projection layers.
* Fixed static cleanup analyzer warnings in Unity 6000.7.
* Fixed Equirect layer emulation so that the Editor preview matches the headset output.

### Changed
* Raised the minimum supported Unity Editor version to 6000.0.
* The Default Scene Layer is now serialized into the scene (persisted in the scene file, still excluded from builds) instead of being recreated on load.
* Changed how the Equirect layer's Upper and Lower Vertical Angles are represented. They are now measured from the equator (positive above, negative below), so a full sphere uses Upper +90 and Lower -90 instead of the previous +90 and +90. Existing layers are upgraded automatically.

## [2.5.0] - 2026-06-15

### Added
* Added hierarchy window warning icon and inspector warnings for camera clear flags or background alpha using underlay or passthrough composition layers.
* Added the current render texture resolution to the `InteractableUIMirror` inspector.
* Added Individual, Left and Right Target Eye option to the source texture component. Allowing per-eye or single eye textures for standard Quad, Cylinder, Equirect, and Cube layers.

### Fixed
* Fixed Color Scale and Bias emulation in the Editor and Standalone builds.
* Fixed composition layer emulation not rendering in Editor Play Mode or Standalone builds.
* Fixed `CompositionLayer` to successfully open prefabs from scenes that do not contain any composition layers.
* Fixed `EmulatedLayerData` so it no longer logs an error related to a destroyed CompositionLayer when changing scenes from within prefab mode.
* Fixed `InteractableUIMirror` so that its fields are correctly serialized, resolving a warning that was previously logged to the console in Unity 6000.6.0a5 or newer.
* Fixed `CameraTargetTextureFactory` so that it no longer logs an error related to releasing render texture that is set as Camera.targetTexture.

### Changed
* Emulation in Play mode and Standalone builds previously depended on the now obsolete `com.unity.modules.vr` and now depends on`com.unity.modules.xr` and falls back to always emulating when the XR module is not present.

## [2.4.0] - 2026-03-12

### Added
* Added `CompositionLayerManager.TryGetLayerId(CompositionLayer layer, out int layerId)` to get a layer's unique id instead of `GetInstanceID()` or `GetEntityID()`.

### Fixed
* Fixed `InteractableUIMirror` to support creating or duplicating them during runtime such as with prefabs or asset bundles.
* Fixed `CompositionLayersRuntimeSettings` so that the `Script` property is no longer modifiable from the inspector.
* Fixed `InteractableUIMirror` so cameras can be added at runtime without camera layer issues.
* Fixed `ScriptableSingleton` warning log when first launching a project with the composition layers package.

### Changed
* Changed `InteractableUIMirror` Cameras so they are visible in the inspector
* Changed how CompositionLayerManager initializes `LayerInfo.Id` to use its own generated unique ids instead of `GetInstanceID()` or `GetEntityID()`.

## [2.3.0] - 2025-12-15

### Added
* Added Background Type option to the Composition Layer Splash Screen settings to allow using Passthrough as the background.

### Fixed
* Fixed `DefaultLayerData` so it no longer logs a warning related to the `SerializeReferenceAttribute` when you install this package for the first time.
* Fixed internal code so that inspecting a `CompositionLayersRuntimeSettings` object soon after package import no longer causes a warning to be logged to the console.

## [2.2.0] - 2025-10-07

### Deprecated
* Deprecated `EmulationLayerUniversalScriptableRendererPass.Execute`. This method depends on URP Compatibility Mode, which has been deprecated since Unity 6.0 and is removed in Unity 6.4.

## [2.1.1] - 2025-09-30

### Added
* Added Right-eye configuration support to the Stereo Projection Layer.

### Fixed
* Fixed `CompositionLayer`'s `LayerType` property to not ask the user twice to add an extension when set to anything other than `[Empty]` if the user chooses `No`.
* Fixed `NullReferenceException` when adding a Source Textures component to an empty GameObject.
* Fixed shader warnings.
* Fixed a build warning by updating `SceneEmulatedProjectionRig` to no longer implement `IPreprocessBuildWithReport`.

## [2.1.0] - 2025-06-25

### Added
* Added Game view and Standalone color scale bias emulation for Default Scene Layer for the Built-in Render Pipeline and Universal Render Pipeline.
* Added Project Validation rules for Composition Layer Transparency.

### Fixed
* Fixed `CompositionLayerManager` so that it correctly sets layers to be visible when they are enabled after previously being disabled.

## [2.0.0] - 2024-12-10

### Fixed
* Fixed Composition Layers not hiding or showing correctly when using Scene Visibility in the hierarchy.
* Fixed an issue where non-cubemap textures could be assigned to the Cube Projection Layer.

### Changed
* Moved `ProjectionEyeRigUtil` to the `Unity.XR.CompositionLayers.Layers.Editor` namespace.
* Moved `CompositionSplash` to the `Unity.XR.CompositionLayers` namespace.

## [1.0.0] - 2024-10-09

### Added
* Added Default Layer Support allows for the creation of a default layer and rearrangement of the default layer order.
* Added Composition Layer Sample Scene to demonstrate the use of Composition Layers in a scene.
* Added Composition Layer Android Sample Surface Scene to demonstrate the use of Androids External Surface in a scene.
* Added support for HDR Tonemapping extension. It allows to set HDR parameters for each layer.
* Added support for MirrorViewRenderer. It provides to draw mirror view rendering with layers on XR.
* Added support for automatically renderer feature settings on URP and HDRP.

### Fixed
* Fixed Interactable UI Scalings are now consistent between editor and build.
* Fixed Projection Eye Rig Emulation for URP and Unity6.

### Changed
* Removed EmulationLayerUniversalScriptableRendererFeature.(Manual configuration is no longer required.)

## [0.6.0] - 2024-06-26

### Added
* Added a projection validation to check if EmulationLayerUniversalScriptableRendererFeature is added to the current pipeline for URP. Click "Fix" button will automatically add the emulation render feature to enable URP Editor emulation.
* Added composition layer splash screen support. See Composition Layer Splash Screen section in documentation for details.

### Changed
* Emulation In Playmode or Standalone now is only available when no XR provider is active or no headset is connected for visual approximation and preview purposes.

### Fixed
* Fixed error spamming issue when creating a UI canvas and drag it into a quad layer.

## [0.5.0] - 2024-02-25

### This is the first experimental release of *Unity Package XR CompositionLayers \<com.unity.xr.compositionlayers\>*.
