using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;
using System.Collections.Generic;


public class DialogueDataEditor : EditorWindow
{
    private string exportPath = "Assets/DialogueData";
    private string importPath = "Assets/DialogueData";
    private Vector2 scrollPos;
    private string status = "";

    private List<DialogueEntry> foundDialogues = new List<DialogueEntry>();
    private bool hasScanned = false;

    [MenuItem("Tools/Dialogue Data Exporter")]
    public static void ShowWindow()
    {
        GetWindow<DialogueDataEditor>("Dialogue Data");
    }

    private void OnEnable()
    {
        hasScanned = false;
        foundDialogues.Clear();
    }

    private void OnGUI()
    {
        GUILayout.Label("Dialogue Data Export / Import", EditorStyles.boldLabel);
        GUILayout.Space(10);

        exportPath = EditorGUILayout.TextField("Export Folder", exportPath);
        importPath = EditorGUILayout.TextField("Import Folder", importPath);

        GUILayout.Space(10);

        if (GUILayout.Button("1. Scan for Dialogue Components", GUILayout.Height(25)))
        {
            ScanDialogues();
        }

        GUILayout.Space(5);

        if (hasScanned)
        {
            GUILayout.Label($"Found {foundDialogues.Count} dialogue components:", EditorStyles.boldLabel);
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(150));
            foreach (var entry in foundDialogues)
            {
                GUILayout.Label($"  [{entry.componentType}] {entry.gameObjectName} ({entry.sceneName})");
            }
            EditorGUILayout.EndScrollView();
            GUILayout.Space(5);
        }

        if (GUILayout.Button("2. Export Dialogues to JSON", GUILayout.Height(30)))
        {
            ExportDialogues();
        }

        GUILayout.Space(5);

        if (GUILayout.Button("3. Import Dialogues from JSON", GUILayout.Height(30)))
        {
            ImportDialogues();
        }

        GUILayout.Space(10);

        if (!string.IsNullOrEmpty(status))
        {
            GUILayout.Label("Status:", EditorStyles.boldLabel);
            GUILayout.Label(status, EditorStyles.wordWrappedLabel);
        }
    }

    private void ScanDialogues()
    {
        foundDialogues.Clear();

        var allGameObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (var go in allGameObjects)
        {
            if (go.hideFlags != HideFlags.None) continue;
            if (!EditorUtility.IsPersistent(go) && go.scene.name == null) continue;

            var ds = go.GetComponent<DialogueSystem>();
            if (ds != null && ds.dialogueLines != null && ds.dialogueLines.Count > 0)
            {
                string sceneName = EditorUtility.IsPersistent(go) ? "[Prefab]" : go.scene.name;
                foundDialogues.Add(new DialogueEntry
                {
                    gameObject = go,
                    componentType = "DialogueSystem",
                    gameObjectName = GetGameObjectPath(go),
                    sceneName = sceneName,
                    dialogueSystem = ds
                });
            }

            var dt = go.GetComponent<DialogueTrigger>();
            if (dt != null && dt.dialogueLines != null && dt.dialogueLines.Count > 0)
            {
                string sceneName = EditorUtility.IsPersistent(go) ? "[Prefab]" : go.scene.name;
                foundDialogues.Add(new DialogueEntry
                {
                    gameObject = go,
                    componentType = "DialogueTrigger",
                    gameObjectName = GetGameObjectPath(go),
                    sceneName = sceneName,
                    dialogueTrigger = dt
                });
            }
        }

        hasScanned = true;
        status = $"Found {foundDialogues.Count} dialogue components.";
    }

    private string GetGameObjectPath(GameObject obj)
    {
        string path = obj.name;
        Transform current = obj.transform.parent;
        while (current != null)
        {
            path = current.name + "/" + path;
            current = current.parent;
        }
        return path;
    }

    private List<DialogueLine> GetLines(DialogueEntry entry)
    {
        if (entry.dialogueSystem != null) return entry.dialogueSystem.dialogueLines;
        if (entry.dialogueTrigger != null) return entry.dialogueTrigger.dialogueLines;
        return null;
    }

    private void ExportDialogues()
    {
        if (foundDialogues.Count == 0)
        {
            status = "No dialogue components found. Click 'Scan for Dialogue Components' first.";
            return;
        }

        string fullPath = Path.GetFullPath(exportPath);
        if (!Directory.Exists(fullPath))
            Directory.CreateDirectory(fullPath);

        int count = 0;
        foreach (var entry in foundDialogues)
        {
            List<DialogueLine> lines = GetLines(entry);
            if (lines == null) continue;

            string safeName = SanitizeFileName(entry.gameObjectName);
            string filePath = Path.Combine(fullPath, $"{safeName}.json");

            DialogueExportData data = new DialogueExportData
            {
                source = entry.gameObjectName,
                scene = entry.sceneName,
                componentType = entry.componentType,
                dialogueLines = SerializeLines(lines)
            };

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(filePath, json, Encoding.UTF8);
            count++;
        }

        AssetDatabase.Refresh();
        status = $"Exported {count} dialogue files to:\n{fullPath}";
    }

    private string SanitizeFileName(string name)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return name;
    }

    private List<SerializedLine> SerializeLines(List<DialogueLine> lines)
    {
        var result = new List<SerializedLine>();
        foreach (var line in lines)
        {
            var sl = new SerializedLine
            {
                text = line.text,
                translations = SerializeTranslations(line.translations),
                useVoice = line.useVoice,
                voiceClipPath = line.voiceClip != null ? AssetDatabase.GetAssetPath(line.voiceClip) : "",
                useCustomTextSettings = line.useCustomTextSettings,
                textSpeed = line.textSpeed,
                commaPause = line.commaPause,
                dotPause = line.dotPause,
                emotionPath = line.emotion != null ? AssetDatabase.GetAssetPath(line.emotion) : "",
                choices = SerializeChoices(line.choices),
                useEvent = line.useEvent
            };
            result.Add(sl);
        }
        return result;
    }

    private List<SerializedChoice> SerializeChoices(List<DialogueChoice> choices)
    {
        if (choices == null || choices.Count == 0) return null;
        var result = new List<SerializedChoice>();
        foreach (var choice in choices)
        {
            var sc = new SerializedChoice
            {
                choiceText = choice.choiceText,
                translations = SerializeTranslations(choice.translations),
                responseLines = SerializeLines(choice.responseLines)
            };
            result.Add(sc);
        }
        return result;
    }

    private List<SerializedTranslation> SerializeTranslations(List<DialogueTranslation> translations)
    {
        if (translations == null || translations.Count == 0) return null;
        var result = new List<SerializedTranslation>();
        foreach (var t in translations)
        {
            result.Add(new SerializedTranslation
            {
                languageCode = t.languageCode,
                text = t.text
            });
        }
        return result;
    }

    private void ImportDialogues()
    {
        if (foundDialogues.Count == 0)
        {
            status = "No dialogue components found. Click 'Scan for Dialogue Components' first.";
            return;
        }

        string fullPath = Path.GetFullPath(importPath);
        if (!Directory.Exists(fullPath))
        {
            status = $"Import folder not found:\n{fullPath}";
            return;
        }

        if (!EditorUtility.DisplayDialog("Confirm Import",
            "This will MODIFY dialogue data on the found components with JSON data.\n" +
            "Make sure you have a backup!\n\nContinue?", "Import", "Cancel"))
            return;

        string[] jsonFiles = Directory.GetFiles(fullPath, "*.json");
        if (jsonFiles.Length == 0)
        {
            status = "No JSON files found in import folder.";
            return;
        }

        int imported = 0, errors = 0;

        for (int i = 0; i < jsonFiles.Length; i++)
        {
            if (EditorUtility.DisplayCancelableProgressBar(
                "Importing Dialogues", $"Processing {Path.GetFileName(jsonFiles[i])}...",
                (float)i / jsonFiles.Length))
            {
                EditorUtility.ClearProgressBar();
                status = "Import cancelled.";
                return;
            }

            try
            {
                string json = File.ReadAllText(jsonFiles[i], Encoding.UTF8);
                DialogueExportData data = JsonUtility.FromJson<DialogueExportData>(json);
                if (data == null) { errors++; continue; }

                DialogueEntry matchedEntry = null;
                foreach (var entry in foundDialogues)
                {
                    if (entry.gameObjectName == data.source && entry.componentType == data.componentType)
                    {
                        matchedEntry = entry;
                        break;
                    }
                }

                if (matchedEntry == null)
                {
                    Debug.LogWarning($"[Import] No matching component found for: {data.source}");
                    errors++;
                    continue;
                }

                List<DialogueLine> targetLines = GetLines(matchedEntry);
                if (targetLines == null) { errors++; continue; }

                ApplySerializedLines(targetLines, data.dialogueLines);

                EditorUtility.SetDirty(matchedEntry.gameObject);
                imported++;
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[Import] Error processing {jsonFiles[i]}: {ex.Message}");
                errors++;
            }
        }

        EditorUtility.ClearProgressBar();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        status = $"Import completed.\nImported: {imported}\nErrors: {errors}";
    }

    private void ApplySerializedLines(List<DialogueLine> targetLines, List<SerializedLine> sourceLines)
    {
        if (sourceLines == null) return;

        int count = Mathf.Min(targetLines.Count, sourceLines.Count);
        for (int i = 0; i < count; i++)
        {
            var target = targetLines[i];
            var source = sourceLines[i];

            target.text = source.text;
            target.useVoice = source.useVoice;
            target.useCustomTextSettings = source.useCustomTextSettings;
            target.textSpeed = source.textSpeed;
            target.commaPause = source.commaPause;
            target.dotPause = source.dotPause;

            if (!string.IsNullOrEmpty(source.voiceClipPath))
            {
                target.voiceClip = AssetDatabase.LoadAssetAtPath<AudioClip>(source.voiceClipPath);
            }

            if (!string.IsNullOrEmpty(source.emotionPath))
            {
                target.emotion = AssetDatabase.LoadAssetAtPath<Sprite>(source.emotionPath);
            }

            ApplySerializedTranslations(target.translations, source.translations);
            ApplySerializedChoices(target.choices, source.choices);
        }
    }

    private void ApplySerializedChoices(List<DialogueChoice> targetChoices, List<SerializedChoice> sourceChoices)
    {
        if (sourceChoices == null) return;
        if (targetChoices == null) return;

        int count = Mathf.Min(targetChoices.Count, sourceChoices.Count);
        for (int i = 0; i < count; i++)
        {
            targetChoices[i].choiceText = sourceChoices[i].choiceText;
            ApplySerializedTranslations(targetChoices[i].translations, sourceChoices[i].translations);
            ApplySerializedLines(targetChoices[i].responseLines, sourceChoices[i].responseLines);
        }
    }

    private void ApplySerializedTranslations(List<DialogueTranslation> targetTranslations, List<SerializedTranslation> sourceTranslations)
    {
        if (sourceTranslations == null) return;

        foreach (var st in sourceTranslations)
        {
            bool found = false;
            foreach (var tt in targetTranslations)
            {
                if (tt.languageCode == st.languageCode)
                {
                    tt.text = st.text;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                targetTranslations.Add(new DialogueTranslation
                {
                    languageCode = st.languageCode,
                    text = st.text
                });
            }
        }
    }

    // ========== Data Classes ==========

    private class DialogueEntry
    {
        public GameObject gameObject;
        public string componentType;
        public string gameObjectName;
        public string sceneName;
        public DialogueSystem dialogueSystem;
        public DialogueTrigger dialogueTrigger;
    }

    [System.Serializable]
    private class DialogueExportData
    {
        public string source;
        public string scene;
        public string componentType;
        public List<SerializedLine> dialogueLines;
    }

    [System.Serializable]
    private class SerializedLine
    {
        public string text;
        public bool useVoice;
        public string voiceClipPath;
        public bool useCustomTextSettings;
        public float textSpeed;
        public float commaPause;
        public float dotPause;
        public string emotionPath;
        public List<SerializedTranslation> translations;
        public List<SerializedChoice> choices;
        public bool useEvent;
    }

    [System.Serializable]
    private class SerializedChoice
    {
        public string choiceText;
        public List<SerializedTranslation> translations;
        public List<SerializedLine> responseLines;
    }

    [System.Serializable]
    private class SerializedTranslation
    {
        public string languageCode;
        public string text;
    }
}
