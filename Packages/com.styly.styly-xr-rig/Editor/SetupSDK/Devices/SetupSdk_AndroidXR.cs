using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.OpenXR;
using static Styly.XRRig.SetupSdk.SetupSdkUtils;

namespace Styly.XRRig.SetupSdk
{
    public class SetupSdk_AndroidXR
    {
        private static readonly string packageIdentifier = "com.unity.xr.androidxr-openxr@1.4.1";

        private static void SetUpSdkSettings()
        {

            EditorApplication.delayCall += Step1;

            void Step1()  // Enable the OpenXR Loader
            {
                EnableXRPlugin(BuildTargetGroup.Android, "UnityEngine.XR.OpenXR.OpenXRLoader");

                EditorApplication.delayCall += Step2;
            }

            void Step2() // Enable the XR Feature Set
            {
                EnableXRFeatureSet(BuildTargetGroup.Android, "com.unity.openxr.featureset.android");

                EditorApplication.delayCall += Step3;
            }

            void Step3() // Enable OpenXR Features
            {
                EnableOpenXrFeatures(BuildTargetGroup.Android, new string[]
                {
                "com.unity.openxr.feature.androidxr-support",
                "com.unity.openxr.feature.input.handtracking",
                "com.unity.openxr.feature.arfoundation-androidxr-anchor",
                "com.unity.openxr.feature.arfoundation-androidxr-camera",
                "com.unity.openxr.feature.arfoundation-androidxr-face",
                "com.unity.openxr.feature.arfoundation-androidxr-occlusion",
                "com.unity.openxr.feature.arfoundation-androidxr-plane",
                "com.unity.openxr.feature.arfoundation-androidxr-raycast",
                "com.unity.openxr.feature.arfoundation-androidxr-session",
                "com.unity.openxr.feature.androidxr-display-utilities",
                "com.unity.openxr.feature.androidxr-hand-mesh-data"
                });

                EditorApplication.delayCall += Step4;
            }

            void Step4() // Enable Interaction Profiles
            {
                EnableInteractionProfiles(BuildTargetGroup.Android, new string[]
                {
                "com.unity.openxr.feature.input.handinteraction",
                "com.unity.openxr.feature.input.oculustouch",
                "com.unity.openxr.feature.input.khrsimpleprofile"
                });

                EditorApplication.delayCall += Step5;
            }

            void Step5() // Setup Other Settings
            {
                // Set Android Minimum API Level
                SetAndroidMinimumApiLevel(AndroidSdkVersions.AndroidApiLevel29);

                // Applies the STYLY Mobile Render Pipeline Asset to the GraphicsSettings and QualitySettings.
                ApplyStylyPipelineAsset();

                // Use the new input system only
                UseNewInputSystemOnly();

                // Set graphics APIs to Vulkan and OpenGLES3
                SetGraphicsAPIs(BuildTarget.Android,
                    new List<GraphicsDeviceType> {
                    GraphicsDeviceType.Vulkan
                    });

                // Set OpenXR Render Mode
                SetRenderMode(OpenXRSettings.RenderMode.MultiPass, BuildTargetGroup.Android);

                EditorApplication.delayCall += Step6;
            }

            void Step6() // Fix XR Project Validation Issues
            {
                XRProjectValidationFixAll.FixAllIssues(BuildTargetGroup.Android);

                EditorApplication.delayCall += Step7;
            }

            void Step7() // Additional Settings
            {
                UpgradeControllerMaterials();
            }

            // ==== Extra settings for Android XR ====

            // Note: AR Camera Manager / AR Camera Background are added at runtime by
            // Styly.XRRig.PassthroughManager.SetUpCameraForPassthrough() for all devices,
            // so Passthrough works without extra setup here.
            // https://docs.unity3d.com/Packages/com.unity.xr.androidxr-openxr@1.4/manual/features/camera.html

            // ToDo
            // For functionalities not provided by the above package, Google offers additional extensions.
            // https://github.com/android/android-xr-unity-package

        }

        // The XRI Starter Assets controller materials use the Built-in Standard shader and render
        // pink under the STYLY URP asset. Switch them to URP/Lit, keeping their color and texture.
        private static void UpgradeControllerMaterials()
        {
            const string samplesFolder = "Assets/Samples/XR Interaction Toolkit";
            var urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null || !AssetDatabase.IsValidFolder(samplesFolder)) { return; }

            foreach (string guid in AssetDatabase.FindAssets("t:Material Controller_", new[] { samplesFolder }))
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                if (material == null || material.shader.name != "Standard") { continue; }

                var color = material.color;
                var texture = material.mainTexture;
                material.shader = urpLit;
                material.SetColor("_BaseColor", color);
                material.SetTexture("_BaseMap", texture);
                EditorUtility.SetDirty(material);
            }
            AssetDatabase.SaveAssets();
        }

        #region CommonCode
        public static async void InstallPackage()
        {
            if (AddUnityPackage(packageIdentifier)) { SessionState.SetBool(packageIdentifier, true); }
            await WaitFramesAsync(1);
        }

        [DidReloadScripts]
        private static void OnScriptsReloaded()
        {
            if (!SessionState.GetBool(packageIdentifier, false)) { return; }
            SessionState.EraseBool(packageIdentifier);
            SetUpSdkSettings();
        }
        #endregion
    }
}
