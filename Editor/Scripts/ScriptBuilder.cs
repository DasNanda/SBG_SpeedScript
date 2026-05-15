using Mono.Cecil.Cil;
using NUnit.Framework;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Hardware;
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

            string scriptPath = AssetDatabase.GetAssetPathFromTextMetaFilePath(path);
            ResolveKeywords(scriptPath);
            //AssetDatabase.Refresh();
        }

        private static void ResolveKeywords(string path)
        {
            var writetime = File.GetLastWriteTime(path);

            string filename = Path.GetFileNameWithoutExtension(path);
            string code = File.ReadAllText(path);

            if (string.IsNullOrEmpty(code)) return;

            code = ResolveKeyword(code, "$NAMESPACE", "SBG.Test");
            code = ResolveKeyword(code, "$SCRIPTNAME", filename);
            code = ResolveKeyword(code, "$DEFAULTMENU", "SBG");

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

        //#region LOAD DATA

        //public static SpeedScriptSettings LoadConfig()
        //{
        //    SpeedScriptSettings config = new SpeedScriptSettings();
        //    string path = SettingsConstants.ConfigPath;

        //    if (File.Exists(path))
        //    {
        //        string content = File.ReadAllText(path);

        //        config = JsonUtility.FromJson<SpeedScriptSettings>(content);

        //        if (config.UsePlayerSettings)
        //        {
        //            config.DefaultNamespace = $"{PlayerSettings.companyName}.{PlayerSettings.productName}";
        //            config.DefaultNamespace = config.DefaultNamespace.Replace(" ", string.Empty);
        //        }
        //    }

        //    return config;
        //}

        //public static void SaveConfig(SpeedScriptSettings config)
        //{
        //    string path = SettingsConstants.ConfigPath;

        //    string jsonContent = JsonUtility.ToJson(config, true);

        //    try
        //    {
        //        File.WriteAllText(path, jsonContent);
        //    }
        //    catch
        //    {
        //        ScriptBuilder.LogError("Could not apply changes!");
        //    }
        //}

        //private static string GetNamespace(string projectPath)
        //{
        //    string fullNamespace;

        //    if (_config.UseFolderNames)
        //    {
        //        string slashIgnore = $"/{_config.IgnoreFolder}/";

        //        //Limit namespace Hierarchy to any folder after "Scripts"
        //        int ignoreIndex = projectPath.IndexOf(slashIgnore);
        //        if (ignoreIndex > -1)
        //        {
        //            fullNamespace = projectPath.Substring(ignoreIndex + slashIgnore.Length);
        //        }
        //        else
        //        {
        //            string assetString = "Assets/";
        //            ignoreIndex = projectPath.IndexOf(assetString);
        //            fullNamespace = projectPath.Substring(ignoreIndex + assetString.Length);
        //        }

        //        //Remove Filename to only get directory path
        //        if (fullNamespace.Contains("/"))
        //        {
        //            fullNamespace = fullNamespace.Remove(fullNamespace.LastIndexOf('/'));
        //            //Replace Slashes with dots for Namespace Syntax
        //            fullNamespace = fullNamespace.Replace('/', '.');
        //            //Add Default Namespace to start of Folder Namespace
        //            fullNamespace = $"{_config.DefaultNamespace}.{fullNamespace}";
        //        }
        //        else
        //        {
        //            fullNamespace = _config.DefaultNamespace;
        //        }

        //        if (string.IsNullOrEmpty(fullNamespace))
        //        {
        //            fullNamespace = _config.DefaultNamespace;
        //        }
        //    }
        //    else
        //    {
        //        fullNamespace = _config.DefaultNamespace;
        //    }

        //    fullNamespace = fullNamespace.Replace(" ", string.Empty);

        //    return fullNamespace;
        //}

        //private static string GetFilenameNoEditor(string projectPath)
        //{
        //    string fileName = SettingsConstants.GetFolderNameFromPath(projectPath);

        //    int cutOffIndex = fileName.LastIndexOf("Editor.cs");
        //    if (cutOffIndex > -1)
        //    {
        //        return fileName.Remove(cutOffIndex);
        //    }

        //    cutOffIndex = fileName.LastIndexOf("Inspector.cs");
        //    if (cutOffIndex > -1)
        //    {
        //        return fileName.Remove(cutOffIndex);
        //    }

        //    cutOffIndex = fileName.LastIndexOf(".cs");
        //    fileName = "YourClass";

        //    return fileName;
        //}

        //#endregion
    }
}