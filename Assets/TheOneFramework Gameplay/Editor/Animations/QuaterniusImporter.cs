using UnityEditor;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework.Gameplay.EditorTools
{
    /// <summary>
    /// Applies Quaternius' Unity setup to the Universal Animation Library files (UAL1.fbx, UAL2.fbx):
    /// Bake Axis Conversion, a Humanoid rig, and looping for the clips whose name ends in "_Loop".
    /// Drop more files from that library in your project and they are set up the same way.
    /// </summary>
    public class QuaterniusImporter : AssetPostprocessor
    {
        private bool IsQuaternius => System.IO.Path.GetFileName(assetPath).StartsWith("UAL") && assetPath.EndsWith(".fbx");

        private void OnPreprocessModel()
        {
            if (!IsQuaternius) return;
            ModelImporter importer = (ModelImporter)assetImporter;
            importer.bakeAxisConversion = true;
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
        }

        private void OnPreprocessAnimation()
        {
            if (!IsQuaternius) return;
            ModelImporter importer = (ModelImporter)assetImporter;
            ModelImporterClipAnimation[] clips = importer.clipAnimations.Length > 0 ? importer.clipAnimations : importer.defaultClipAnimations;
            foreach (ModelImporterClipAnimation clip in clips)
            {
                clip.loopTime = clip.name.Contains("_Loop");
                clip.lockRootRotation = true;
                clip.lockRootHeightY = true;
                clip.lockRootPositionXZ = true;
                clip.keepOriginalOrientation = true;
                clip.keepOriginalPositionY = true;
                clip.keepOriginalPositionXZ = true;
            }
            importer.clipAnimations = clips;
        }
    }
}
