using UnityEditor;
using UnityEngine;

namespace HFS.Editor
{
    [InitializeOnLoad]
    public static class ResetEditorFocus
    {
        private static readonly string _persistentProjectObjectPath = "Assets";

        static ResetEditorFocus()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                // Delay so Unity finishes its bad selection first
                EditorApplication.delayCall += () =>
                {
                    Object persistentObject = AssetDatabase.LoadAssetAtPath<Object>(_persistentProjectObjectPath);

                    Selection.activeObject = null;

                    if (persistentObject != null)
                        Selection.activeObject = persistentObject;
                };
            }
        }
    }
}
