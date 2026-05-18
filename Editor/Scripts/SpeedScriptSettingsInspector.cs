using System.Linq;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using static SBG.SpeedScript.SpeedScriptSettings;

namespace SBG.SpeedScript
{
	[CustomEditor(typeof(SpeedScriptSettings))]
	public class SpeedScriptSettingsInspector : UnityEditor.Editor
	{
		private SpeedScriptSettings settings;

		private SerializedProperty templatesProp;
		private SerializedProperty defaultMenuProp;
		private SerializedProperty baseNamespaceProp;
		private SerializedProperty customBaseNamespaceProp;
		private SerializedProperty useFolderNamesProp;
		private SerializedProperty scriptRootFolderProp;


        private void OnEnable()
        {
            settings = (SpeedScriptSettings)target;

			templatesProp = serializedObject.FindProperty(nameof(SpeedScriptSettings.Templates));
			defaultMenuProp = serializedObject.FindProperty(nameof(SpeedScriptSettings.DefaultContextMenu));
            baseNamespaceProp = serializedObject.FindProperty(nameof(SpeedScriptSettings.BaseNamespace));
            customBaseNamespaceProp = serializedObject.FindProperty(nameof(SpeedScriptSettings.CustomBaseNamespace));
            useFolderNamesProp = serializedObject.FindProperty(nameof(SpeedScriptSettings.UseFolderNames));
            scriptRootFolderProp = serializedObject.FindProperty(nameof(SpeedScriptSettings.ScriptRootFolder));
		
			if (!settings.Initialized)
			{
				settings.AddMissingDefaultTemplates();
				settings.Initialized = true;
				EditorUtility.SetDirty(settings);
			}
		}

        public override void OnInspectorGUI()
		{
			serializedObject.Update();

			EditorGUILayout.PropertyField(templatesProp);

			baseNamespaceProp.isExpanded = EditorGUILayout.Foldout(baseNamespaceProp.isExpanded, "Namespace Settings", true);
			
			if (baseNamespaceProp.isExpanded)
			{
				EditorGUI.indentLevel++;

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                EditorGUILayout.PrefixLabel("Example Namespace");
                GUI.color = Color.green;
                EditorGUILayout.LabelField(ConstructNamespacePreview(), EditorStyles.boldLabel);
                GUI.color = Color.white;
                EditorGUILayout.EndHorizontal();

				EditorGUILayout.PropertyField(baseNamespaceProp);
				if (baseNamespaceProp.enumValueIndex == (int)BaseNamespaceMode.Custom)
				{
					EditorGUILayout.PropertyField(customBaseNamespaceProp);
				}

				EditorGUILayout.PropertyField(useFolderNamesProp);
				if (useFolderNamesProp.boolValue &&
					baseNamespaceProp.enumValueIndex != (int)BaseNamespaceMode.FromAssemblyDefinition)
				{
					EditorGUILayout.PropertyField(scriptRootFolderProp);
				}

                EditorGUI.indentLevel--;
			}

			EditorGUILayout.Space();
            EditorGUILayout.PropertyField(defaultMenuProp);

            EditorGUILayout.Space();
			EditorGUILayout.LabelField("Functions", EditorStyles.boldLabel);
            if (GUILayout.Button("Sort by Sort Order", GUILayout.Height(30)))
            {
                settings.SortListBySortOrder();
				SpeedScriptSettings.RefreshMenus();
            }
            if (GUILayout.Button("Refresh Context Menu Entries", GUILayout.Height(30)))
            {
                SpeedScriptSettings.RefreshMenus();
            }
            if (GUILayout.Button("Add Missing Default Templates", GUILayout.Height(30)))
            {
                settings.AddMissingDefaultTemplates();
            }

			serializedObject.ApplyModifiedProperties();
		}

		private string ConstructNamespacePreview()
		{
			string preview = string.Empty;

			switch (settings.BaseNamespace)
			{
				case BaseNamespaceMode.PlayerSettings:
					preview += $"{Application.companyName}.{Application.productName}";
					break;
				case BaseNamespaceMode.FromAssemblyDefinition:
					string firstAssemblyGUID = AssetDatabase.FindAssets($"t:{nameof(AssemblyDefinitionAsset)}").FirstOrDefault();
					if (string.IsNullOrEmpty(firstAssemblyGUID))
					{
						preview += "SomeCompany.CoolGame.Runtime";
					}
					else
					{
						string path = AssetDatabase.GUIDToAssetPath(firstAssemblyGUID);
						var asmdef = AssetDatabase.LoadAssetAtPath<AssemblyDefinitionAsset>(path);
						preview += asmdef.name;
					}
					break;
				case BaseNamespaceMode.Custom:
					preview += settings.CustomBaseNamespace;
					break;
				default:
					break;
			}

			if (settings.UseFolderNames)
			{
				preview += $".Gameplay.CombatSystem";
			}

            // Remove any whitespaces
            preview = preview.Replace(" ", string.Empty);

            return preview;
		}
	}
}