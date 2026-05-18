using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace SBG.SpeedScript
{
    [InitializeOnLoad]
    public sealed class ScriptBuilder : AssetModificationProcessor
    {
        public static void CreateScriptFromTemplate(ScriptTemplate template)
        {
            string defaultFilename = $"{template.DisplayName}.cs";
            defaultFilename = defaultFilename.Replace(" ", string.Empty);

            var scriptIcon = EditorGUIUtility.IconContent("d_cs Script Icon").image as Texture2D;
            ProjectWindowUtil.CreateAssetWithContent(defaultFilename, template.Code, scriptIcon);
        }

        public static void OnWillCreateAsset(string path)
        {
            if (!path.EndsWith(".cs.meta")) return;

            string scriptAssetPath = AssetDatabase.GetAssetPathFromTextMetaFilePath(path);
            ResolveKeywords(scriptAssetPath);
        }

        private static void ResolveKeywords(string path)
        {
            var writetime = File.GetLastWriteTime(path);

            string filename = Path.GetFileNameWithoutExtension(path);
            string code = File.ReadAllText(path);

            if (string.IsNullOrEmpty(code)) return;

            string nameSpace = "DefaultNamespace";
            string defaultMenu = "DefaultMenu";

            string settingsGUID = AssetDatabase.FindAssets($"t:{nameof(SpeedScriptSettings)}").FirstOrDefault();
            if (!string.IsNullOrEmpty(settingsGUID))
            {
                var settings = AssetDatabase.LoadAssetAtPath<SpeedScriptSettings>(AssetDatabase.GUIDToAssetPath(settingsGUID));
                defaultMenu = settings.DefaultContextMenu;                
                nameSpace = GetNamespace(path, settings);
            }

            code = ResolveKeyword(code, "$NAMESPACE", nameSpace);
            code = ResolveKeyword(code, "$SCRIPTNAME", filename);
            code = ResolveKeyword(code, "$DEFAULTMENU", defaultMenu);

            File.WriteAllText(path, code);

            File.SetLastWriteTime(path, writetime);
        }

        private static string ResolveKeyword(string code, string keyword, string targetValue)
        {
            string[] splitCode = code.Split(keyword);
            string result = splitCode[0];

            for (int i = 1; i < splitCode.Length; i++)
            {
                string segment = splitCode[i].TrimStart(' ');
                string value = targetValue;

                if (segment.StartsWith("-"))
                {
                    var subtractors = GetLiterals(segment, 1, out int contIndex);
                    segment = segment.Substring(contIndex);
                    foreach (var sub in subtractors) value = value.Replace(sub, string.Empty);
                }

                result += $"{value}{segment}";
            }

            return result;
        }

        private static List<string> GetLiterals(string src, int startIndex, out int continueIndex)
        {
            List<string> result = new();
            bool insideQuotes = false;
            string current = string.Empty;

            continueIndex = startIndex;

            for (int i = startIndex; i < src.Length; i++)
            {
                char c = src[i];

                if (!insideQuotes && c == ' ' || c == '|') continue;
                if (!insideQuotes && c != '"')
                {
                    continueIndex = i;
                    break;
                }

                if (c == '"')
                {
                    insideQuotes = !insideQuotes;
                    if (!insideQuotes)
                    {
                        result.Add(current);
                        current = string.Empty;
                    }
                }
                else if (insideQuotes)
                {
                    current += c;
                }
            }

            return result;
        }

        private static string GetNamespace(string scriptPath, SpeedScriptSettings settings)
        {
            string result = string.Empty;
            string scriptRootFolder = settings.ScriptRootFolder;

            switch (settings.BaseNamespace)
            {
                case SpeedScriptSettings.BaseNamespaceMode.PlayerSettings:
                    result += $"{Application.companyName}.{Application.productName}";
                    break;
                case SpeedScriptSettings.BaseNamespaceMode.FromAssemblyDefinition:
                    result += GetClosestAssemblyDefinitionName(scriptPath, out scriptRootFolder);
                    break;
                case SpeedScriptSettings.BaseNamespaceMode.Custom:
                    result += settings.CustomBaseNamespace;
                    break;
                default:
                    break;
            }

            if (settings.UseFolderNames)
            {
                result += GetFolderNamespace(scriptPath, scriptRootFolder);
            }

            // Remove any whitespaces
            result = result.Replace(" ", string.Empty);

            return result;
        }

        private static string GetClosestAssemblyDefinitionName(string assetFilePath, out string asmdefFolderPath)
        {
            List<string> splitPath = assetFilePath.Split('/', '\\').ToList();
            AssemblyDefinitionAsset asmdef = null;
            string guid;
            asmdefFolderPath = null;

            do
            {
                splitPath.RemoveAt(splitPath.Count - 1);
                assetFilePath = Path.Combine(splitPath.ToArray()).Replace('\\', '/');
                guid = AssetDatabase.FindAssets($"t:{nameof(AssemblyDefinitionAsset)}",
                                     new[] { assetFilePath }).FirstOrDefault();

                if (string.IsNullOrEmpty(guid)) continue;

                asmdefFolderPath = assetFilePath;
                asmdef = AssetDatabase.LoadAssetAtPath<AssemblyDefinitionAsset>(AssetDatabase.GUIDToAssetPath(guid));
                break;

            } while (splitPath.Count > 0);

            if (asmdef != null) return asmdef.name;
            return "DefaultNamespace";
        }

        private static string GetFolderNamespace(string assetPath, string scriptRootFolder)
        {
            assetPath = assetPath.Split(scriptRootFolder, System.StringSplitOptions.RemoveEmptyEntries).LastOrDefault();

            List<string> splitPath = assetPath.Split('/', '\\', options:System.StringSplitOptions.RemoveEmptyEntries).ToList();
            splitPath.RemoveAt(splitPath.Count - 1); // Remove Filename

            string result = string.Empty;

            do
            {
                string next = splitPath[^1];
                splitPath.RemoveAt(splitPath.Count - 1); // Remove Filename

                result = result.Insert(0, $".{next}");

            } while (splitPath.Count > 0);

            return result;
        }
    }
}