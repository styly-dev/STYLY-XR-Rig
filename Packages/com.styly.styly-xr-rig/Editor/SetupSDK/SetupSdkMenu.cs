using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static Styly.XRRig.SetupSdk.SetupSdkUtils;

namespace Styly.XRRig.SetupSdk
{
    public class SetupSdkMenu
    {
        // Menu order is fixed by explicit priorities. The Android XR item uses
        // U+2215 (division slash) because '/' would create a submenu.
        [MenuItem("STYLY/Setup HMD SDKs/Setup PICO Unity OpenXR SDK", priority = 4)]
        static void SwitchTo_PICO()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            SetupSdk_PicoUnityOpenXrSdk.InstallPackage();
        }

        [MenuItem("STYLY/Setup HMD SDKs/Setup VIVE OpenXR Plugin", priority = 6)]
        static void SwitchTo_VIVE()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            SetupSdk_ViveOpenXrPlugin.InstallPackage();
        }

        [MenuItem("STYLY/Setup HMD SDKs/Setup Meta OpenXR SDK", priority = 2)]
        static void SwitchTo_Meta()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            SetupSdk_MetaOpenXrSdk.InstallPackage();
        }

        [MenuItem("STYLY/Setup HMD SDKs/Setup PolySpatial (visionOS)", priority = 5)]
        static void SwitchTo_PolySpatial()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.VisionOS, BuildTarget.VisionOS);
            SetupSdk_PolySpatialVisionOS.InstallPackage();
        }

        [MenuItem("STYLY/Setup HMD SDKs/Setup Legacy XREAL SDK (Except AURA)", priority = 7)]
        static void SwitchTo_Xreal()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            SetupSdk_XrealSdk.InstallPackage();
        }

        [MenuItem("STYLY/Setup HMD SDKs/Setup Android XR ∕ XREAL Aura", priority = 1)]
        static void SwitchTo_AndroidXR()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            SetupSdk_AndroidXR.InstallPackage();
        }

        [MenuItem("STYLY/Setup HMD SDKs/Setup PC VR for Development", priority = 3)]
        static void SwitchTo_PcVrForDevelopment()
        {
            SetupSdk_PcVrForDevelopment.InstallPackage();
        }

#if STYLY_EXPERIMENTAL
        [MenuItem("STYLY/Setup HMD SDKs/[Debug] Debug All Available identifiers for XR")]
        static void DebugAllAvailableInfoForAndroid()
        {
            SetupSdkUtils.DebugAllAvailableInfo(BuildTargetGroup.Standalone);
            SetupSdkUtils.DebugAllAvailableInfo(BuildTargetGroup.Android);
            SetupSdkUtils.DebugAllAvailableInfo(BuildTargetGroup.iOS);
            SetupSdkUtils.DebugAllAvailableInfo(BuildTargetGroup.VisionOS);
        }

        [MenuItem("STYLY/Setup HMD SDKs/Test Function")]
        static void TestFunc()
        {

        }
#endif
    }
}