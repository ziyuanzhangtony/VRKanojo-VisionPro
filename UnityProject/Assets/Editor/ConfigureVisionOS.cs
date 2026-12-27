using System.IO;
using UnityEditor;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.VisionOS;
using UnityEngine;
using UnityEngine.XR.Management;

public static class ConfigureVisionOS
{
    public static void Configure()
    {
        Directory.CreateDirectory("Assets/XR");
        Directory.CreateDirectory("Assets/XR/Settings");
        AssetDatabase.Refresh();

        // Apple visionOS XR plugin settings
        VisionOSSettings visionSettings = VisionOSSettings.currentSettings;
        if (visionSettings == null)
        {
            visionSettings = ScriptableObject.CreateInstance<VisionOSSettings>();
            visionSettings.appMode = VisionOSSettings.AppMode.Metal;
            visionSettings.foveatedRendering = false;
            visionSettings.skipPresentToMainScreen = true;
            AssetDatabase.CreateAsset(visionSettings, "Assets/XR/Settings/VisionOSSettings.asset");
            VisionOSSettings.currentSettings = visionSettings;
            visionSettings.GetOrCreateRuntimeSettings();
            EditorUtility.SetDirty(visionSettings);
            AssetDatabase.SaveAssets();
            Debug.Log("Created VisionOSSettings asset");
        }

        // XR Plug-in Management: attach VisionOS loader for visionOS build target
        XRGeneralSettingsPerBuildTarget perTarget;
        if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out perTarget) || perTarget == null)
        {
            perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(perTarget, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
            AssetDatabase.SaveAssets();
            Debug.Log("Created XRGeneralSettingsPerBuildTarget asset");
        }

        if (!perTarget.HasSettingsForBuildTarget(BuildTargetGroup.VisionOS))
            perTarget.CreateDefaultSettingsForBuildTarget(BuildTargetGroup.VisionOS);
        if (!perTarget.HasManagerSettingsForBuildTarget(BuildTargetGroup.VisionOS))
            perTarget.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.VisionOS);

        XRManagerSettings manager = perTarget.ManagerSettingsForBuildTarget(BuildTargetGroup.VisionOS);
        bool assigned = XRPackageMetadataStore.AssignLoader(manager, "UnityEngine.XR.VisionOS.VisionOSLoader", BuildTargetGroup.VisionOS);
        EditorUtility.SetDirty(perTarget);
        AssetDatabase.SaveAssets();
        Debug.Log("ConfigureVisionOS: loaderAssigned=" + assigned + " manager=" + (manager != null));
    }
}
