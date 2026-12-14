using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class RenameSBtoMB : EditorWindow
{
    private class FileChange
    {
        public string path;
        public int replacements;
    }

    private readonly Dictionary<string, string> renames =
        new Dictionary<string, string>();

    private readonly List<string> scriptsToRename =
        new List<string>();

    private readonly List<FileChange> filesToModify =
        new List<FileChange>();

    private Vector2 scrollPosition;

    private string selectedFolder;
    private int totalReplacements;

    [MenuItem("Tools/Rename SB to MB")]
    public static void Open()
    {
        string folder = AssetDatabase.GetAssetPath(
            Selection.activeObject
        );

        if (!AssetDatabase.IsValidFolder(folder))
        {
            EditorUtility.DisplayDialog(
                "Invalid selection",
                "Select a folder in the Project window.",
                "OK"
            );
            return;
        }

        var window = GetWindow<RenameSBtoMB>(
            true, "Rename SB to MB", true
        );

        window.minSize = new Vector2(650, 450);
        window.selectedFolder = folder;
        window.BuildPreview();
        window.Show();
    }

    private void BuildPreview()
    {
        renames.Clear();
        scriptsToRename.Clear();
        filesToModify.Clear();
        totalReplacements = 0;

        // Find scripts in selected folder.
        var scripts = AssetDatabase.FindAssets(
            "t:MonoScript",
            new[] { selectedFolder }
        )
        .Select(AssetDatabase.GUIDToAssetPath)
        .Where(p => p.EndsWith(".cs"))
        .Where(p => Path.GetFileNameWithoutExtension(p)
            .StartsWith("SB"))
        .OrderBy(p => p)
        .ToList();

        foreach (string path in scripts)
        {
            string oldName =
                Path.GetFileNameWithoutExtension(path);

            string newName = "MB" + oldName.Substring(2);

            if (renames.ContainsKey(oldName))
            {
                Debug.LogError(
                    $"Duplicate class name: {oldName}"
                );
                continue;
            }

            renames.Add(oldName, newName);
            scriptsToRename.Add(path);
        }

        // Analyze all C# files in Assets.
        string[] allScripts = Directory.GetFiles(
            Application.dataPath,
            "*.cs",
            SearchOption.AllDirectories
        );

        foreach (string file in allScripts)
        {
            string content = File.ReadAllText(file);

            int count;
            ReplaceIdentifiers(content, renames, out count);

            if (count > 0)
            {
                filesToModify.Add(new FileChange
                {
                    path = ToAssetPath(file),
                    replacements = count
                });

                totalReplacements += count;
            }
        }

        filesToModify.Sort(
            (a, b) => string.CompareOrdinal(a.path, b.path)
        );
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField(
            "Rename SB to MB",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField(
            "Selected folder:",
            selectedFolder
        );

        EditorGUILayout.Space(10);

        EditorGUILayout.HelpBox(
            $"{scriptsToRename.Count} scripts to rename\n" +
            $"{filesToModify.Count} files to modify\n" +
            $"{totalReplacements} identifier replacements",
            MessageType.Info
        );

        EditorGUILayout.Space(10);

        scrollPosition = EditorGUILayout.BeginScrollView(
            scrollPosition
        );

        // File renaming preview.
        EditorGUILayout.LabelField(
            "FILES TO RENAME",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space(5);

        foreach (string path in scriptsToRename)
        {
            string oldName =
                Path.GetFileNameWithoutExtension(path);

            string newName = renames[oldName];

            EditorGUILayout.BeginHorizontal();

            EditorGUILayout.LabelField(
                oldName + ".cs",
                GUILayout.Width(220)
            );

            EditorGUILayout.LabelField(
                "→",
                GUILayout.Width(25)
            );

            EditorGUILayout.LabelField(
                newName + ".cs"
            );

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.Space(20);

        // Source code modifications preview.
        EditorGUILayout.LabelField(
            "FILES WITH CODE CHANGES",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space(5);

        foreach (var change in filesToModify)
        {
            EditorGUILayout.BeginHorizontal();

            EditorGUILayout.LabelField(
                change.path,
                GUILayout.MinWidth(400)
            );

            EditorGUILayout.LabelField(
                $"{change.replacements} replacements",
                GUILayout.Width(110)
            );

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(10);

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Cancel", GUILayout.Height(30)))
        {
            Close();
        }

        GUI.enabled = scriptsToRename.Count > 0;

        if (GUILayout.Button(
            "Apply Changes",
            GUILayout.Height(30)))
        {
            ApplyChanges();
        }

        GUI.enabled = true;

        EditorGUILayout.EndHorizontal();
    }

    private void ApplyChanges()
    {
        // Check filename collisions.
        foreach (string path in scriptsToRename)
        {
            string oldName =
                Path.GetFileNameWithoutExtension(path);

            string newPath = Path.Combine(
                Path.GetDirectoryName(path),
                renames[oldName] + ".cs"
            ).Replace("\\", "/");

            if (File.Exists(newPath))
            {
                EditorUtility.DisplayDialog(
                    "Error",
                    $"File already exists:\n{newPath}",
                    "OK"
                );
                return;
            }
        }

        if (!EditorUtility.DisplayDialog(
            "Confirm changes",
            $"Rename {scriptsToRename.Count} scripts " +
            $"and perform {totalReplacements} replacements?",
            "Apply",
            "Cancel"))
        {
            return;
        }

        try
        {
            // Modify C# source files.
            foreach (var change in filesToModify)
            {
                string content = File.ReadAllText(change.path);

                int count;
                string updated = ReplaceIdentifiers(
                    content, renames, out count
                );

                if (updated != content)
                    File.WriteAllText(change.path, updated);
            }

            // Rename assets preserving Unity GUIDs.
            foreach (string path in scriptsToRename)
            {
                string oldName =
                    Path.GetFileNameWithoutExtension(path);

                string error = AssetDatabase.RenameAsset(
                    path, renames[oldName]
                );

                if (!string.IsNullOrEmpty(error))
                    Debug.LogError(error);
            }

            AssetDatabase.Refresh();

            Debug.Log(
                $"Rename completed: " +
                $"{scriptsToRename.Count} scripts, " +
                $"{totalReplacements} replacements."
            );

            Close();
        }
        catch (Exception e)
        {
            Debug.LogException(e);

            EditorUtility.DisplayDialog(
                "Error",
                "An error occurred. Check the Console.",
                "OK"
            );
        }
    }

    private static string ReplaceIdentifiers(
        string source,
        Dictionary<string, string> renames,
        out int replacementCount)
    {
        int count = 0;

        const string pattern =
            @"//[^\r\n]*" +
            @"|/\*[\s\S]*?\*/" +
            @"|@""(?:""""|[^""])*""" +
            @"|""(?:\\.|[^""\\])*""" +
            @"|'(?:\\.|[^'\\])*'" +
            @"|@?[a-zA-Z_][a-zA-Z0-9_]*";

        string result = Regex.Replace(source, pattern, match =>
        {
            string token = match.Value;

            // Ignore comments and string/character literals.
            if (token.StartsWith("//") ||
                token.StartsWith("/*") ||
                token.StartsWith("\"") ||
                token.StartsWith("'") ||
                token.StartsWith("@\""))
            {
                return token;
            }

            bool escaped = token.StartsWith("@");

            string identifier = escaped
                ? token.Substring(1)
                : token;

            if (renames.TryGetValue(identifier, out string newName))
            {
                count++;
                return escaped ? "@" + newName : newName;
            }

            return token;
        });

        replacementCount = count;
        return result;
    }

    private static string ToAssetPath(string absolutePath)
    {
        string normalized = absolutePath.Replace("\\", "/");

        string projectPath =
            Application.dataPath.Replace("\\", "/");

        return "Assets" + normalized.Substring(projectPath.Length);
    }
}