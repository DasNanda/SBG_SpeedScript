using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace SBG.SpeedScript
{
	public class SpeedScriptSettings : ScriptableObject
	{
        public enum BaseNamespaceMode { PlayerSettings, FromAssemblyDefinition, Custom }

        public const string SETTINGS_MENUPATH = "SBG/Settings/SpeedScript Settings";
        public const string CREATE_MENUPATH = "Assets/Create/C# (Speed Script)";
        public const int MENU_PRIORITY = -230; //Picked so it appears right before the default "C# Scripts" menu item.

        private static List<string> currentMenuItems = new();

        public List<ScriptTemplate> Templates = new();
        public string DefaultContextMenu = "MyProject";
        public BaseNamespaceMode BaseNamespace = BaseNamespaceMode.PlayerSettings;
        public string CustomBaseNamespace = "MyNamespace";
        public bool UseFolderNames = true;
        public string ScriptRootFolder = "Scripts";

        public bool Initialized = false;

        [InitializeOnLoadMethod]
        private static void InitMenus()
        {
            EditorApplication.delayCall += VerifyCreateMenus;
        }

        [MenuItem(SETTINGS_MENUPATH)]
		public static void OpenOrCreateSettings()
		{
			var settingsGUID = AssetDatabase.FindAssets($"t:{nameof(SpeedScriptSettings)}").FirstOrDefault();

			SpeedScriptSettings settingsAsset;


            if (!string.IsNullOrEmpty(settingsGUID))
			{
                settingsAsset = AssetDatabase.LoadAssetAtPath<SpeedScriptSettings>(AssetDatabase.GUIDToAssetPath(settingsGUID));
			}
			else
			{
				settingsAsset = ScriptableObject.CreateInstance<SpeedScriptSettings>();
				AssetDatabase.CreateAsset(settingsAsset, "Assets/SpeedScript Settings.asset");
			}

            Selection.activeObject = settingsAsset;
            EditorGUIUtility.PingObject(settingsAsset);
        }

        public void AddMissingDefaultTemplates()
        {
            if (Templates == null) Templates = new();

            bool templatesAdded = false;

            var templateGUIDS = AssetDatabase.FindAssets($"t:{nameof(ScriptTemplate)}");
            foreach (var guid in templateGUIDS)
            {
                if (string.IsNullOrEmpty(guid)) continue;
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                if (!assetPath.Contains("Editor/DefaultTemplates")) continue;

                var template = AssetDatabase.LoadAssetAtPath<ScriptTemplate>(assetPath);
                if (Templates.Contains(template)) continue;
                Templates.Insert(0, template);
                templatesAdded = true;
            }

            if (templatesAdded)
            {
                Debug.Log("Default Script Templates added");
                SortListBySortOrder();
                EditorUtility.SetDirty(this);
            }
            else
            {
                Debug.Log("No Default Templates missing");
            }
        }

        public void SortListBySortOrder()
        {
            Templates.Sort((a, b) => a.SortOrder.CompareTo(b.SortOrder));
            Debug.Log("Script Templates sorted!");
        }

        public static void RefreshMenus()
        {
            ClearMenus();
            VerifyCreateMenus();
            Debug.Log("Refreshed Context Menu Entries");
        }

        private static void ClearMenus()
        {
            if (currentMenuItems == null || currentMenuItems.Count == 0) return;

            var assetGuid = AssetDatabase.FindAssets($"t:{nameof(SpeedScriptSettings)}").FirstOrDefault();

            if (string.IsNullOrEmpty(assetGuid)) return;

            var settings = AssetDatabase.LoadAssetAtPath<SpeedScriptSettings>(AssetDatabase.GUIDToAssetPath(assetGuid));

            foreach (var menuPath in currentMenuItems)
            {
                if (MenuWrapper.MenuItemExists(menuPath)) MenuWrapper.RemoveMenuItem(menuPath);
            }

            currentMenuItems.Clear();
        }

        private static void VerifyCreateMenus()
        {
            if (currentMenuItems == null) currentMenuItems = new();
            if (currentMenuItems.Count > 0) return;

            var assetGuid = AssetDatabase.FindAssets($"t:{nameof(SpeedScriptSettings)}").FirstOrDefault();

            if (string.IsNullOrEmpty(assetGuid)) return;

            var settings = AssetDatabase.LoadAssetAtPath<SpeedScriptSettings>(AssetDatabase.GUIDToAssetPath(assetGuid));

            for (int i = 0; i < settings.Templates.Count; i++)
            {
                var template = settings.Templates[i];

                if (string.IsNullOrEmpty(template.DisplayName)) continue;

                string menuPath = $"{CREATE_MENUPATH}/{template.DisplayName}";

                if (MenuWrapper.MenuItemExists(menuPath)) continue;

                int priority = MENU_PRIORITY + (i * 10);

                MenuWrapper.AddMenuItem(menuPath, string.Empty, false, priority,
                    () => ScriptBuilder.CreateScriptFromTemplate(template),
                    () => true);

                currentMenuItems.Add(menuPath);
            }
        }

        internal static class MenuWrapper
        {
            public static void RemoveMenuItem(string name)
            {
                Type t = typeof(Menu);
                MethodInfo methodInfo = t.GetMethod("RemoveMenuItem", BindingFlags.NonPublic | BindingFlags.Static);
                methodInfo.Invoke(null, new object[] { name });
            }

            public static bool MenuItemExists(string menuPath)
            {
                Type t = typeof(Menu);
                MethodInfo methodInfo = t.GetMethod("MenuItemExists", BindingFlags.NonPublic | BindingFlags.Static);
                return (bool)methodInfo.Invoke(null, new object[] { menuPath });
            }

            public static void AddMenuItem(string name, string shortcut, bool @checked, int priority,
                Action execute, Func<bool> validate)
            {
                Type t = typeof(Menu);
                MethodInfo methodInfo = t.GetMethod("AddMenuItem", BindingFlags.NonPublic | BindingFlags.Static);
                methodInfo.Invoke(null, new object[] { name, shortcut, @checked, priority, execute, validate });
            }
        }
    }
}