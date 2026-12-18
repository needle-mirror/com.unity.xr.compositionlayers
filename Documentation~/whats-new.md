---
uid: xr-layers-whats-new
---
# What's new in version 2.7

Composition Layers 2.7 deprecates APIs that change in Composition Layers 7.0, such as the public lifecycle methods on layer extensions, so you can update your code before you upgrade to 7.0.

Learn about the latest features, improvements, and fixes.

This release doesn't remove any APIs or change how existing APIs behave. Code that uses an obsolete API keeps working, and compiles with a warning that names the replacement, if there is one. Composition Layers 7.0 turns these warnings into errors, so update your code while it still compiles.

This release includes the following significant changes:

## Renamed API members

The following members have new names that follow C# and Unity naming conventions. The previous names are obsolete and read and write the same values as the new names.

| **Previous name** | **New name** |
| :--- | :--- |
| `TexturesExtension.sourceTexture` | `TexturesExtension.SourceTexture` |
| `CompositionLayerManager.mainCameraCache` | `CompositionLayerManager.MainCameraCache` |
| `CompositionLayerDataAttribute.SuggestedExtenstionTypes` | `CompositionLayerDataAttribute.SuggestedExtensionTypes` |
| `LayerUIScale.texturesExtension` | `LayerUIScale.TexturesExtension` |
| `LayerUIScale.canvasRect` | `LayerUIScale.CanvasRect` |
| `LayerUIScale.canvasSizeX` | `LayerUIScale.CanvasSizeX` |
| `LayerUIScale.canvasSizeY` | `LayerUIScale.CanvasSizeY` |
| `LayerUIScale.canvasScaleX` | `LayerUIScale.CanvasScaleX` |
| `LayerUIScale.canvasScaleY` | `LayerUIScale.CanvasScaleY` |

Rename these members in your code. `SuggestedExtensionTypes` works as a named argument in `[CompositionLayerData(...)]`, the same as the field it replaces. The `LayerUIScale` members are `protected`, so only subclasses of `LayerUIScale` use them.

## Prepare layer extensions for protected lifecycle methods

`CompositionLayerExtension.Awake`, `OnEnable`, `OnDisable`, and `OnDestroy` are Unity callbacks. Unity calls them when it loads, enables, disables, and destroys an extension. These methods are `public`, so other scripts can call them, and a direct call can register or unregister an extension with its layer twice. In this release, calling these methods directly is obsolete. Composition Layers 7.0 makes them `protected`, which means only `CompositionLayerExtension` and the classes that derive from it can call or override them.

### Replace direct calls

If a script calls one of these methods on an extension, replace the call with the action that makes Unity call the method:

| **Instead of** | **Use** |
| :--- | :--- |
| `extension.Awake()` | Remove the call. Unity calls `Awake` when it loads the extension. |
| `extension.OnEnable()` | `extension.enabled = true;` |
| `extension.OnDisable()` | `extension.enabled = false;` |
| `extension.OnDestroy()` | `Destroy(extension);` |

### Update overrides

If your extension overrides one of these methods, the override keeps working. The compiler reports two warnings for each override that calls the base method:

```
warning CS0672: Member 'MyExtension.OnEnable()' overrides obsolete member 'CompositionLayerExtension.OnEnable()'. Add the Obsolete attribute to 'MyExtension.OnEnable()'.
warning CS0618: 'CompositionLayerExtension.OnEnable()' is obsolete: 'OnEnable is a Unity callback that the package drives. Calling it directly is obsolete as of Composition Layers 2.7.0, and it will become protected in a future release.'
```

To clear both warnings, add the `Obsolete` attribute to your override. Keep the call to the base method, which registers the extension with its layer. For example:

```csharp
using System;
using Unity.XR.CompositionLayers;

public class FadeExtension : CompositionLayerExtension
{
    public override ExtensionTarget Target => ExtensionTarget.Layer;

    public override unsafe void* GetNativeStructPtr() => null;

    [Obsolete("Unity calls OnEnable. Don't call it directly.")]
    public override void OnEnable()
    {
        base.OnEnable();
        // Your code here.
    }
}
```

The attribute also warns any script that calls `FadeExtension.OnEnable` directly.

When you upgrade to Composition Layers 7.0 where these methods are `protected`, change each override from `public` to `protected`, and remove the `Obsolete` attribute:

```csharp
protected override void OnEnable()
{
    base.OnEnable();
    // Your code here.
}
```

> [!NOTE]
> Make this change only after you upgrade to Composition Layers 7.0. In 2.7, the methods are `public`, and a `protected` override doesn't compile.

## Report in-place changes with ReportChange

`CompositionLayerExtension` and `LayerData` have a new `protected` method, `ReportChange()`. It tells the layer provider that the extension or layer data changed in a way that the provider can't detect. The `ReportStateChange` field on both classes is obsolete, and isn't available in Composition Layers 7.0.

To report changes from your subclass:

- To change a property, set its value through `UpdateValue`, which reports the change only when the value differs.
- When your subclass changes state in place, such as adding to a collection or modifying a texture it references, call `ReportChange()` after the change.

`ReportChange()` is `protected`, so only code inside your subclass can call it. If other scripts change your subclass's state, add a public method to the subclass that makes the change and then calls `ReportChange()`. For example:

```csharp
using System.Collections.Generic;
using Unity.XR.CompositionLayers.Layers;
using UnityEngine;

[CompositionLayerData(Provider = "My Company", Name = "Path")]
public class PathLayerData : LayerData
{
    readonly List<Vector3> m_Points = new List<Vector3>();

    public void AddPoint(Vector3 point)
    {
        m_Points.Add(point);
        ReportChange();
    }
}
```

Other scripts call `AddPoint`, and the layer provider that handles `PathLayerData` receives the change on the next update.

## Deprecated runtime settings API

The following `CompositionLayersRuntimeSettings` members are obsolete. The settings in the **Inspector** keep working, and only code that uses these members compiles with a warning.

- `Instance`: It has no replacement. Configure the settings in the **Inspector** of the `CompositionLayersRuntimeSettings` asset at `Assets/CompositionLayers/UserSettings/Resources/CompositionLayersRuntimeSettings.asset`.
- `EmulationInStandalone`: The **Emulation in Standalone** setting still controls layer emulation in standalone builds. Remove code that reads the property. For more information about the setting, refer to [Enable layer emulation in a standalone build](xref:xr-layers-runtime-settings).

The following splash screen properties are obsolete and have no replacement. The splash screen and its settings don't change in this release.

- `PassthroughSplashScreenEnabled`
- `EnableSplashScreen`
- `SplashImage`
- `BackgroundType`
- `BackgroundColor`
- `SplashDuration`
- `FadeInDuration`
- `FadeOutDuration`
- `FollowSpeed`
- `FollowDistance`
- `LockToHorizon`
- `LayerType`
- `QuadLayerData`
- `CylinderLayerData`

Remove code that reads these properties, and configure the splash screen in the **Inspector** of the `CompositionLayersRuntimeSettings` asset instead. You can't use these properties from your code in Composition Layers 7.0. A future release replaces the single splash image and its timing with a list of splash screen logos, each with its own texture, duration, and fades.

For more information, refer to [Composition layer splash screen](xref:xr-layers-splash-screen).

## Deprecated types and members for internal use

The following types and members are obsolete because they aren't intended for use outside the Composition Layers package. They keep working in this release. If your code references them, remove the references.

- Helper, custom editor, and build types that Unity discovers by reflection:
  - `CompositionLayerAnalyticsBuildProcessor`
  - `CompositionLayerProjectValidation`
  - `CompositionLayerProjectValidationRuleSetup`
  - `CompositionLayerBuildValidationRule`
  - `CompositionLayersRuntimeSettingsEditor`
  - `UIHandleEditor`
  - `UIFocusEditor`
  - `InteractiveUIMirrorEditor`
  - `InteractableUIMirrorResolutionEditor`
  - `MirrorViewRendererEditor`
  - `ProjectionEyeRigUtil`
  - `GraphicsSettingsHelpers`
- `ImageFilters` members:
  - The `RenderPipeline` enum
  - The `HDRParams`, `BlitParams`, `TargetParams`, and `MirrorViewParams` structs
  - The `Blit`, `BlitMirrorView`, `BeginBatch`, and `EndBatch` methods

  `ImageFilters.AlphaMode` isn't affected.

The `MirrorViewRenderer.AlphaMode` field is also obsolete. Use the new `AlphaBlendMode` property, which reads and writes the same value.

For a full list of changes in this version, refer to the package [changelog](xref:xr-layers-changelog).
