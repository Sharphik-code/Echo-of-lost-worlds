using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;
using System.Collections.Generic;


public class ItemDataEditor : EditorWindow
{
    private string csvPath = "Assets/ItemData.csv";
    private Vector2 scrollPos;
    private string status = "";

    [MenuItem("Tools/Item Data Exporter")]
    public static void ShowWindow()
    {
        GetWindow<ItemDataEditor>("Item Data");
    }

    private void OnGUI()
    {
        GUILayout.Label("Item Data Export / Import", EditorStyles.boldLabel);
        GUILayout.Space(10);

        csvPath = EditorGUILayout.TextField("CSV File Path", csvPath);

        GUILayout.Space(10);

        if (GUILayout.Button("1. Export Items to CSV", GUILayout.Height(30)))
        {
            ExportItems();
        }

        GUILayout.Space(5);

        if (GUILayout.Button("2. Import Items from CSV", GUILayout.Height(30)))
        {
            ImportItems();
        }

        GUILayout.Space(10);

        if (!string.IsNullOrEmpty(status))
        {
            GUILayout.Label("Status:", EditorStyles.boldLabel);
            GUILayout.Label(status, EditorStyles.wordWrappedLabel);
        }
    }

    private void ExportItems()
    {
        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Resources/Items" });
        if (guids.Length == 0)
        {
            status = "No prefabs found in Assets/Resources/Items/";
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine(
            "PrefabName;itemName;itemType;isStackable;maxStack;description;" +
            "en_name;en_description;" +
            "healthRestore;foodRestore;" +
            "meleeDamage;meleeRange;meleeCooldown;meleeAnimationTrigger;" +
            "bulletSpeed;rangedCooldown;rangedAnimationTrigger;" +
            "isArmor;armorDefense;armorDescription;" +
            "enableCritical;criticalChance;criticalDamageMultiplier;criticalDamageAdditive;" +
            "enableOnHitEffects;onHitHealthRestore;onHitFoodRestore;" +
            "applyPoisonOnHit;poisonDamagePerSecond;poisonDuration;" +
            "applyColdOnHit;coldDuration;" +
            "enableArmorOnHitEffects;armorOnHitHealthRestore;armorOnHitFoodRestore;" +
            "armorApplyPoisonOnHit;armorPoisonDamage;armorPoisonDuration;" +
            "armorApplyColdOnHit;armorColdDuration;" +
            "applyEffects;regenerationHealPerSecond;regenerationDuration;" +
            "strengthBonus;strengthDuration;speedMultiplier;speedDuration;" +
            "damageMultiplier;damageDuration;bulletPrefabPath"
        );

        int count = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;

            Item item = prefab.GetComponent<Item>();
            if (item == null) continue;

            string enName = "", enDesc = "";
            if (item.localizedStrings != null)
            {
                foreach (var loc in item.localizedStrings)
                {
                    if (loc.languageCode == "en")
                    {
                        enName = loc.localizedName;
                        enDesc = loc.localizedDescription;
                    }
                }
            }

            string bulletPath = "";
            if (item.bulletPrefab != null)
                bulletPath = AssetDatabase.GetAssetPath(item.bulletPrefab);

            sb.AppendLine(
                $"{Escape(prefab.name)};{Escape(item.itemName)};{(int)item.itemType};{Bool(item.isStackable)};{item.maxStack};{Escape(item.description)};" +
                $"{Escape(enName)};{Escape(enDesc)};" +
                $"{item.healthRestore};{item.foodRestore};" +
                $"{item.meleeDamage};{item.meleeRange};{item.meleeCooldown};{Escape(item.meleeAnimationTrigger)};" +
                $"{item.bulletSpeed};{item.rangedCooldown};{Escape(item.rangedAnimationTrigger)};" +
                $"{Bool(item.isArmor)};{item.armorDefense};{Escape(item.armorDescription)};" +
                $"{Bool(item.enableCritical)};{item.criticalChance};{item.criticalDamageMultiplier};{item.criticalDamageAdditive};" +
                $"{Bool(item.enableOnHitEffects)};{item.onHitHealthRestore};{item.onHitFoodRestore};" +
                $"{Bool(item.applyPoisonOnHit)};{item.poisonDamagePerSecond};{item.poisonDuration};" +
                $"{Bool(item.applyColdOnHit)};{item.coldDuration};" +
                $"{Bool(item.enableArmorOnHitEffects)};{item.armorOnHitHealthRestore};{item.armorOnHitFoodRestore};" +
                $"{Bool(item.armorApplyPoisonOnHit)};{item.armorPoisonDamage};{item.armorPoisonDuration};" +
                $"{Bool(item.armorApplyColdOnHit)};{item.armorColdDuration};" +
                $"{Bool(item.applyEffects)};{item.regenerationHealPerSecond};{item.regenerationDuration};" +
                $"{item.strengthBonus};{item.strengthDuration};{item.speedMultiplier};{item.speedDuration};" +
                $"{item.damageMultiplier};{item.damageDuration};{Escape(bulletPath)}"
            );
            count++;
        }

        File.WriteAllText(csvPath, sb.ToString(), Encoding.UTF8);
        AssetDatabase.Refresh();
        status = $"Exported {count} items to:\n{Path.GetFullPath(csvPath)}";
    }

    private void ImportItems()
    {
        string fullPath = Path.GetFullPath(csvPath);
        if (!File.Exists(fullPath))
        {
            status = $"File not found:\n{fullPath}";
            return;
        }

        if (!EditorUtility.DisplayDialog("Confirm Import",
            "This will MODIFY prefabs in Assets/Resources/Items/ with CSV data.\n" +
            "Make sure you have a backup!\n\nContinue?", "Import", "Cancel"))
            return;

        string[] lines = File.ReadAllLines(fullPath, Encoding.UTF8);
        if (lines.Length < 2)
        {
            status = "CSV file has no data rows.";
            return;
        }

        string[] headers = ParseLine(lines[0]);
        Dictionary<string, int> headerMap = new Dictionary<string, int>();
        for (int i = 0; i < headers.Length; i++)
            headerMap[headers[i].Trim()] = i;

        int imported = 0, errors = 0;

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            string[] fields = ParseLine(line);

            if (EditorUtility.DisplayCancelableProgressBar(
                "Importing Items", $"Processing row {i}/{lines.Length - 1}...",
                (float)i / (lines.Length - 1)))
            {
                EditorUtility.ClearProgressBar();
                status = "Import cancelled.";
                return;
            }

            string prefabName = GetField(fields, headerMap, "PrefabName");
            if (string.IsNullOrEmpty(prefabName))
            {
                errors++;
                continue;
            }

            string[] guids = AssetDatabase.FindAssets($"t:Prefab {prefabName}", new[] { "Assets/Resources/Items" });
            string prefabPath = null;
            foreach (string g in guids)
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (Path.GetFileNameWithoutExtension(p) == prefabName)
                {
                    prefabPath = p;
                    break;
                }
            }
            if (string.IsNullOrEmpty(prefabPath))
            {
                Debug.LogWarning($"[Import] Prefab not found: {prefabName}");
                errors++;
                continue;
            }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) { errors++; continue; }

            Item item = prefab.GetComponent<Item>();
            if (item == null) { errors++; continue; }

            SerializedObject so = new SerializedObject(item);
            so.Update();

            SetStr(so, "itemName", headerMap, "itemName", fields);
            SetEnum(so, "itemType", headerMap, "itemType", fields);
            SetBool(so, "isStackable", headerMap, "isStackable", fields);
            SetInt(so, "maxStack", headerMap, "maxStack", fields);
            SetStr(so, "description", headerMap, "description", fields);

            SetInt(so, "healthRestore", headerMap, "healthRestore", fields);
            SetInt(so, "foodRestore", headerMap, "foodRestore", fields);

            SetFloat(so, "meleeDamage", headerMap, "meleeDamage", fields);
            SetFloat(so, "meleeRange", headerMap, "meleeRange", fields);
            SetFloat(so, "meleeCooldown", headerMap, "meleeCooldown", fields);
            SetStr(so, "meleeAnimationTrigger", headerMap, "meleeAnimationTrigger", fields);

            SetFloat(so, "bulletSpeed", headerMap, "bulletSpeed", fields);
            SetFloat(so, "rangedCooldown", headerMap, "rangedCooldown", fields);
            SetStr(so, "rangedAnimationTrigger", headerMap, "rangedAnimationTrigger", fields);

            SetFloat(so, "armorDefense", headerMap, "armorDefense", fields);
            SetStr(so, "armorDescription", headerMap, "armorDescription", fields);

            SetBool(so, "enableCritical", headerMap, "enableCritical", fields);
            SetFloat(so, "criticalChance", headerMap, "criticalChance", fields);
            SetFloat(so, "criticalDamageMultiplier", headerMap, "criticalDamageMultiplier", fields);
            SetFloat(so, "criticalDamageAdditive", headerMap, "criticalDamageAdditive", fields);

            SetBool(so, "enableOnHitEffects", headerMap, "enableOnHitEffects", fields);
            SetInt(so, "onHitHealthRestore", headerMap, "onHitHealthRestore", fields);
            SetInt(so, "onHitFoodRestore", headerMap, "onHitFoodRestore", fields);

            SetBool(so, "applyPoisonOnHit", headerMap, "applyPoisonOnHit", fields);
            SetFloat(so, "poisonDamagePerSecond", headerMap, "poisonDamagePerSecond", fields);
            SetFloat(so, "poisonDuration", headerMap, "poisonDuration", fields);

            SetBool(so, "applyColdOnHit", headerMap, "applyColdOnHit", fields);
            SetFloat(so, "coldDuration", headerMap, "coldDuration", fields);

            SetBool(so, "enableArmorOnHitEffects", headerMap, "enableArmorOnHitEffects", fields);
            SetInt(so, "armorOnHitHealthRestore", headerMap, "armorOnHitHealthRestore", fields);
            SetInt(so, "armorOnHitFoodRestore", headerMap, "armorOnHitFoodRestore", fields);

            SetBool(so, "armorApplyPoisonOnHit", headerMap, "armorApplyPoisonOnHit", fields);
            SetFloat(so, "armorPoisonDamage", headerMap, "armorPoisonDamage", fields);
            SetFloat(so, "armorPoisonDuration", headerMap, "armorPoisonDuration", fields);

            SetBool(so, "armorApplyColdOnHit", headerMap, "armorApplyColdOnHit", fields);
            SetFloat(so, "armorColdDuration", headerMap, "armorColdDuration", fields);

            SetBool(so, "applyEffects", headerMap, "applyEffects", fields);
            SetFloat(so, "regenerationHealPerSecond", headerMap, "regenerationHealPerSecond", fields);
            SetFloat(so, "regenerationDuration", headerMap, "regenerationDuration", fields);
            SetFloat(so, "strengthBonus", headerMap, "strengthBonus", fields);
            SetFloat(so, "strengthDuration", headerMap, "strengthDuration", fields);
            SetFloat(so, "speedMultiplier", headerMap, "speedMultiplier", fields);
            SetFloat(so, "speedDuration", headerMap, "speedDuration", fields);
            SetFloat(so, "damageMultiplier", headerMap, "damageMultiplier", fields);
            SetFloat(so, "damageDuration", headerMap, "damageDuration", fields);

            ItemType itemTypeVal = (ItemType)GetFieldEnum(headerMap, "itemType", fields);
            so.FindProperty("isMeleeWeapon").boolValue = itemTypeVal == ItemType.MeleeWeapon;
            so.FindProperty("isRangedWeapon").boolValue = itemTypeVal == ItemType.RangedWeapon;
            so.FindProperty("isArmor").boolValue = itemTypeVal == ItemType.Armor;

            string bulletPrefabPath = GetField(fields, headerMap, "bulletPrefabPath");
            if (!string.IsNullOrEmpty(bulletPrefabPath))
            {
                GameObject bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(bulletPrefabPath);
                if (bulletPrefab != null)
                    so.FindProperty("bulletPrefab").objectReferenceValue = bulletPrefab;
            }

            ImportLocalization(so, fields, headerMap);

            so.ApplyModifiedProperties();
            imported++;
        }

        EditorUtility.ClearProgressBar();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        status = $"Import completed.\nImported: {imported}\nErrors: {errors}";
    }

    private void ImportLocalization(SerializedObject so, string[] fields, Dictionary<string, int> headerMap)
    {
        string enName = GetField(fields, headerMap, "en_name");
        string enDesc = GetField(fields, headerMap, "en_description");

        if (string.IsNullOrEmpty(enName) && string.IsNullOrEmpty(enDesc))
            return;

        SerializedProperty locList = so.FindProperty("localizedStrings");
        int foundIndex = -1;

        for (int j = 0; j < locList.arraySize; j++)
        {
            SerializedProperty elem = locList.GetArrayElementAtIndex(j);
            if (elem.FindPropertyRelative("languageCode").stringValue == "en")
            {
                foundIndex = j;
                break;
            }
        }

        if (foundIndex >= 0)
        {
            SerializedProperty elem = locList.GetArrayElementAtIndex(foundIndex);
            if (!string.IsNullOrEmpty(enName))
                elem.FindPropertyRelative("localizedName").stringValue = enName;
            if (!string.IsNullOrEmpty(enDesc))
                elem.FindPropertyRelative("localizedDescription").stringValue = enDesc;
        }
        else
        {
            locList.arraySize++;
            SerializedProperty newElem = locList.GetArrayElementAtIndex(locList.arraySize - 1);
            newElem.FindPropertyRelative("languageCode").stringValue = "en";
            newElem.FindPropertyRelative("localizedName").stringValue = enName ?? "";
            newElem.FindPropertyRelative("localizedDescription").stringValue = enDesc ?? "";
        }
    }

    private string Escape(string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        if (text.Contains(";") || text.Contains("\"") || text.Contains("\n") || text.Contains("\r"))
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        return text;
    }

    private string[] ParseLine(string line)
    {
        List<string> result = new List<string>();
        bool inQuotes = false;
        StringBuilder cur = new StringBuilder();

        foreach (char c in line)
        {
            if (c == '"' && !inQuotes)
                inQuotes = true;
            else if (c == '"' && inQuotes)
                inQuotes = false;
            else if (c == ';' && !inQuotes)
            {
                result.Add(cur.ToString());
                cur.Clear();
            }
            else
                cur.Append(c);
        }
        result.Add(cur.ToString());
        return result.ToArray();
    }

    private string GetField(string[] fields, Dictionary<string, int> map, string key)
    {
        int idx = map.ContainsKey(key) ? map[key] : -1;
        if (idx < 0 || idx >= fields.Length) return "";
        return fields[idx].Trim();
    }

    private int GetFieldEnum(Dictionary<string, int> headerMap, string key, string[] fields)
    {
        int idx = headerMap.ContainsKey(key) ? headerMap[key] : -1;
        if (idx < 0 || idx >= fields.Length) return 0;
        int val;
        int.TryParse(fields[idx].Trim(), out val);
        return val;
    }

    private void SetStr(SerializedObject so, string propName, Dictionary<string, int> map, string header, string[] fields)
    {
        string val = GetField(fields, map, header);
        SerializedProperty prop = so.FindProperty(propName);
        if (prop != null) prop.stringValue = val;
    }

    private void SetInt(SerializedObject so, string propName, Dictionary<string, int> map, string header, string[] fields)
    {
        string val = GetField(fields, map, header);
        SerializedProperty prop = so.FindProperty(propName);
        if (prop == null) return;
        int result;
        int.TryParse(val, out result);
        prop.intValue = result;
    }

    private void SetFloat(SerializedObject so, string propName, Dictionary<string, int> map, string header, string[] fields)
    {
        string val = GetField(fields, map, header);
        SerializedProperty prop = so.FindProperty(propName);
        if (prop == null) return;
        float result;
        float.TryParse(val, out result);
        prop.floatValue = result;
    }

    private void SetBool(SerializedObject so, string propName, Dictionary<string, int> map, string header, string[] fields)
    {
        string val = GetField(fields, map, header).ToLower();
        SerializedProperty prop = so.FindProperty(propName);
        if (prop == null) return;
        prop.boolValue = val == "true" || val == "1" || val == "yes";
    }

    private void SetEnum(SerializedObject so, string propName, Dictionary<string, int> map, string header, string[] fields)
    {
        string val = GetField(fields, map, header);
        SerializedProperty prop = so.FindProperty(propName);
        if (prop == null) return;
        int result;
        if (int.TryParse(val, out result))
            prop.enumValueIndex = result;
    }

    private string Bool(bool val) => val ? "True" : "False";
}
