using System;
using System.Collections;
using Unity.XR.CompositionLayers.Extensions;
using Unity.XR.CompositionLayers.Services;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

#if UNITY_6000_0_OR_NEWER
using AsyncReturnType = UnityEngine.Awaitable;
#else
using System.Threading.Tasks;
using AsyncReturnType = System.Threading.Tasks.Task;
#endif

namespace Unity.XR.CompositionLayers
{
    /// <summary>
    /// The CompositionLayer package splash screen class.
    /// </summary>
    public class CompositionSplash : MonoBehaviour
    {
        /// <summary>
        /// The CompositionLayer component that will be used to display the splash screen.
        /// </summary>
        [Header("References")]
        [Tooltip("The CompositionLayer component that will be used to display the splash screen.")]
        public CompositionLayer compositionLayer;

        /// <summary>
        /// The TexturesExtension component attached to the CompositionLayer to control the splash screen texture.
        /// </summary>
        [Tooltip("The TexturesExtension component attached to the CompositionLayer to control the splash screen texture.")]
        public TexturesExtension splashTexture;

        /// <summary>
        /// The ColorScaleBiasExtension component attached to the CompositionLayer to control the splash screen alpha.
        /// </summary>
        [Tooltip("The ColorScaleBiasExtension component attached to the CompositionLayer to control the splash screen alpha.")]
        public ColorScaleBiasExtension colorScaleBias;

        bool m_MainCameraRendered = false;

        CompositionLayersRuntimeSettings m_pref;

        Camera m_MainCamera;

        AsyncReturnType splashScreenAwaitable;

        bool passthroughInitialized = false;

        void Awake()
        {
            if (!Validate()) return;

            m_pref = ScriptableSettings<CompositionLayersRuntimeSettings>.Instance;
            if (splashScreenAwaitable != null && !splashScreenAwaitable.IsCompleted)
            {
#if UNITY_6000_0_OR_NEWER
                splashScreenAwaitable.Cancel();
#else
                splashScreenAwaitable.Dispose();
#endif
                splashScreenAwaitable = null;
            }

            SetupCamera(false);
            SetupLayer();

            splashScreenAwaitable = DisplaySplashscreens();
        }

        void Update()
        {
            // We can't spawn the layer in awake, as it is ran before OpenXRLayerProvider.Started, where the layer is registered.
            if (CompositionLayerManager.PassthroughLayerType != null && !passthroughInitialized)
            {
                bool passthroughSetup = TrySetupPassthrough();
                SetupCamera(passthroughSetup);
                passthroughInitialized = true;
            }

            Camera camera = GetMainCamera();

            Vector3 lerpPosition = Vector3.Lerp(compositionLayer.transform.position, GetTargetPosition(m_pref.IsSplashScreenLockedToHorizon), Time.deltaTime * m_pref.SplashScreenFollowSpeed);
            Quaternion lerpRotation = Quaternion.Lerp(compositionLayer.transform.rotation, GetTargetRotation(m_pref.IsSplashScreenLockedToHorizon), Time.deltaTime * m_pref.SplashScreenFollowSpeed);

            compositionLayer.transform.position = TransformPointToNearestPointOnSphere(lerpPosition, camera.transform.position, m_pref.SplashScreenFollowDistance);
            compositionLayer.transform.rotation = lerpRotation;
        }

        void OnEnable()
        {
            RenderPipelineManager.endCameraRendering += (_, camera) => OnCameraPostRender(camera);
            Camera.onPostRender += OnCameraPostRender;
        }

        void OnDisable()
        {
            RenderPipelineManager.endCameraRendering -= (_, camera) => OnCameraPostRender(camera);
            Camera.onPostRender -= OnCameraPostRender;
        }

        void OnCameraPostRender(Camera cam)
        {
            if (m_MainCameraRendered || cam != GetMainCamera() || compositionLayer == null) return;

            m_MainCameraRendered = true;

            compositionLayer.transform.position = TransformPointToNearestPointOnSphere(GetTargetPosition(m_pref.IsSplashScreenLockedToHorizon), cam.transform.position, m_pref.SplashScreenFollowDistance);
            compositionLayer.transform.rotation = GetTargetRotation(m_pref.IsSplashScreenLockedToHorizon);
        }

        void SetupLayer()
        {
            // Set layer type
            switch (m_pref.SplashScreenLayerType)
            {
                case CompositionLayersRuntimeSettings.Layer.Quad:
                    compositionLayer.ChangeLayerDataType(m_pref.SplashScreenQuadLayerData);
                    break;
                case CompositionLayersRuntimeSettings.Layer.Cylinder:
                    compositionLayer.ChangeLayerDataType(m_pref.SplashScreenCylinderLayerData);
                    break;
            }
        }

        bool TrySetupPassthrough()
        {
            if (m_pref == null)
                return false;

            if (m_pref.SplashScreenBackgroundType != CompositionLayersRuntimeSettings.SplashBackgroundType.Passthrough)
                return false;

            Type passthroughType = CompositionLayerManager.PassthroughLayerType;
            if (passthroughType == null)
            {
                Debug.LogWarning("Passthrough background style is selected, but no passthrough layer is available.");
                return false;
            }

            Layers.LayerDataDescriptor passthroughDescriptor = CompositionLayerUtils.GetLayerDescriptor(passthroughType);
            if (passthroughDescriptor == null)
            {
                Debug.LogWarning("Passthrough Layer Data Descriptor is not found.");
                return false;
            }

            Layers.LayerData passthroughLayerData = CompositionLayerUtils.CreateLayerData(passthroughType);
            if (passthroughLayerData == null)
            {
                Debug.LogWarning("Passthrough Layer Data is not found.");
                return false;
            }

            CompositionLayer passthroughLayer = new GameObject("Passthrough Layer").AddComponent<CompositionLayer>();

            passthroughLayer.ChangeLayerDataType(passthroughLayerData);
            foreach (var extension in passthroughDescriptor.SuggestedExtensions)
            {
                if (extension.IsSubclassOf(typeof(MonoBehaviour)))
                    passthroughLayer.gameObject.AddComponent(extension);
            }

            passthroughLayer.TryChangeLayerOrder(passthroughLayer.Order, CompositionLayerManager.GetFirstUnusedLayer(false));
            return true;
        }

        Vector3 TransformPointToNearestPointOnSphere(Vector3 point, Vector3 center, float radius)
        {
            Vector3 direction = point - center;
            direction.Normalize();
            return center + direction * radius;
        }

        async AsyncReturnType DisplaySplashscreens()
        {
            // Set splash texture
            if (m_pref.SplashScreenImage != null)
                splashTexture.LeftTexture = m_pref.SplashScreenImage;

            // Hide splash screen
            SetColorScale(new Vector4(colorScaleBias.Scale.x, colorScaleBias.Scale.y, colorScaleBias.Scale.z, 0.0f));

            // Fade in
            if (m_pref.SplashScreenFadeInDuration <= 0)
            {
                SetColorScale(new Vector4(colorScaleBias.Scale.x, colorScaleBias.Scale.y, colorScaleBias.Scale.z, 1.0f));
            }
            else
            {
                float timer = 0.0f;
                while (timer < m_pref.SplashScreenFadeInDuration)
                {
                    timer += Time.deltaTime;
                    SetColorScale(ColorScaleBiasLerp(timer, m_pref.SplashScreenFadeInDuration));
                    await WaitForEndOfFrame();
                }
            }

            // Wait for splash duration
            await WaitForSeconds(m_pref.SplashScreenDuration);

            // Fade out
            if (m_pref.SplashScreenFadeOutDuration <= 0)
            {
                SetColorScale(new Vector4(colorScaleBias.Scale.x, colorScaleBias.Scale.y, colorScaleBias.Scale.z, 0.0f));
            }
            else
            {
                float timer = 0.0f;
                while (timer < m_pref.SplashScreenFadeOutDuration)
                {
                    timer += Time.deltaTime;
                    SetColorScale(ColorScaleBiasLerp(m_pref.SplashScreenFadeOutDuration - timer, m_pref.SplashScreenFadeOutDuration));
                    await WaitForEndOfFrame();
                }
            }

            // Load scene if possible
            int sceneToLoad = GetSceneToLoad();
            if (sceneToLoad != -1) SceneManager.LoadScene(sceneToLoad);
        }

        void SetColorScale(Vector4 scale)
        {
            colorScaleBias.Scale = scale;
        }

        void SetupCamera(bool passthrough)
        {
            Camera camera = GetMainCamera();

            if (camera == null)
                return;

            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = passthrough ? Color.clear : m_pref.SplashScreenBackgroundColor;
        }

        Vector4 ColorScaleBiasLerp(float timer, float duration)
        {
            return new Vector4(1.0f, 1.0f, 1.0f, Mathf.Lerp(0.0f, 1.0f, timer / duration));
        }

        bool Validate()
        {
            if (compositionLayer == null)
            {
                Debug.LogError("CompositionLayer is not set");
                return false;
            }

            if (splashTexture == null)
            {
                Debug.LogError("SplashTexture is not set");
                return false;
            }

            if (colorScaleBias == null)
            {
                Debug.LogError("ColorScaleBias is not set");
                return false;
            }

            if (GetMainCamera() == null)
            {
                Debug.LogError("Main camera is not found");
                return false;
            }

            return true;
        }

        Vector3 GetTargetPosition(bool lockToHorizon = false)
        {
            Camera camera = GetMainCamera();
            Vector3 target = camera.transform.position + camera.transform.forward * m_pref.SplashScreenFollowDistance;
            return lockToHorizon ? new Vector3(target.x, camera.transform.position.y, target.z) : target;
        }

        Quaternion GetTargetRotation(bool lockToHorizon = false)
        {
            Camera camera = GetMainCamera();
            return Quaternion.Euler(lockToHorizon ? 0 : camera.transform.eulerAngles.x, camera.transform.eulerAngles.y, 0.0f);
        }

        int GetSceneToLoad()
        {
            for (int i = SceneManager.GetActiveScene().buildIndex + 1; i < SceneManager.sceneCountInBuildSettings; i++)
                if (SceneUtility.GetScenePathByBuildIndex(i) != null)
                    return i;

            return -1;
        }

        Camera GetMainCamera()
        {
            if (m_MainCamera == null)
                m_MainCamera = Camera.main;

            return m_MainCamera;
        }

        async AsyncReturnType WaitForEndOfFrame()
        {
#if UNITY_6000_0_OR_NEWER
            await Awaitable.EndOfFrameAsync();
#else
            await Task.Yield();
#endif
        }

        async AsyncReturnType WaitForSeconds(float seconds)
        {
#if UNITY_6000_0_OR_NEWER
            await Awaitable.WaitForSecondsAsync(seconds);
#else
            await Task.Delay((int)(seconds * 1000));
#endif
        }
    }
}
