#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// One-click editor helper to create a configured Player object in the active scene.
/// </summary>
public static class QuickSetupTool
{
    private const string SpriteFolder = "Assets/Sprites";
    private const string PlayerSpritePath = SpriteFolder + "/PlayerSquare.png";
    private const string PrefabFolder = "Assets/Prefabs";
    private const string ProjectilePrefabPath = PrefabFolder + "/ProjectileQ.prefab";
    private const int TextureSize = 32;

    [MenuItem("Tools/Setup Player")]
    public static void SetupPlayer()
    {
        Sprite playerSprite = GetOrCreatePlayerSprite();
        Projectile2D projectilePrefab = GetOrCreateProjectilePrefab(playerSprite);

        GameObject existing = GameObject.Find("Player");
        if (existing != null)
        {
            var existingSr = existing.GetComponent<SpriteRenderer>();
            if (existingSr != null && existingSr.sprite != playerSprite)
            {
                Undo.RecordObject(existingSr, "Assign Player Sprite");
                existingSr.sprite = playerSprite;
                existingSr.color = Color.white;
                EditorUtility.SetDirty(existingSr);
                Debug.Log("QuickSetupTool: Updated existing 'Player' SpriteRenderer with PlayerSquare sprite.", existing);
            }
            else
            {
                Debug.Log("QuickSetupTool: 'Player' already exists in the scene. Skipped creation.", existing);
            }

            if (existing.GetComponent<PlayerDash2D>() == null)
            {
                Undo.AddComponent<PlayerDash2D>(existing);
                Debug.Log("QuickSetupTool: Added missing PlayerDash2D to existing 'Player'.", existing);
            }

            EnsureSkillQ(existing, projectilePrefab);
            EnsureBasicAttack(existing, projectilePrefab);
            EnsureUltR(existing, projectilePrefab);

            Selection.activeGameObject = existing;
            return;
        }

        var player = new GameObject("Player");
        Undo.RegisterCreatedObjectUndo(player, "Setup Player");

        var sr = player.AddComponent<SpriteRenderer>();
        sr.sprite = playerSprite;
        sr.color = Color.white;

        player.AddComponent<BoxCollider2D>();
        player.AddComponent<TopDownMovement2D>();
        player.AddComponent<PlayerDash2D>();
        EnsureSkillQ(player, projectilePrefab);
        EnsureBasicAttack(player, projectilePrefab);
        EnsureUltR(player, projectilePrefab);

        var rb = player.GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        Selection.activeGameObject = player;
        Debug.Log("QuickSetupTool: Created and configured 'Player' successfully.", player);
    }

    [MenuItem("Tools/Setup Dummy")]
    public static void SetupDummy()
    {
        GameObject existing = GameObject.Find("Dummy");
        if (existing != null)
        {
            Selection.activeGameObject = existing;
            Debug.Log("QuickSetupTool: 'Dummy' already exists in the scene. Skipped creation.", existing);
            return;
        }

        Sprite sprite = GetOrCreatePlayerSprite();
        var dummy = new GameObject("Dummy");
        Undo.RegisterCreatedObjectUndo(dummy, "Setup Dummy");
        dummy.transform.position = new Vector3(4f, 0f, 0f);

        var sr = dummy.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = new Color(0.9f, 0.25f, 0.25f, 1f);

        dummy.AddComponent<BoxCollider2D>();
        dummy.AddComponent<EnemyDummy2D>();

        Selection.activeGameObject = dummy;
        Debug.Log("QuickSetupTool: Created and configured 'Dummy' at (4, 0, 0).", dummy);
    }

    private static Sprite GetOrCreatePlayerSprite()
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PlayerSpritePath);
        if (sprite != null)
        {
            return sprite;
        }

        if (!AssetDatabase.IsValidFolder(SpriteFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Sprites");
        }

        var tex = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
        var pixels = new Color32[TextureSize * TextureSize];
        var white = new Color32(255, 255, 255, 255);
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = white;
        }

        tex.SetPixels32(pixels);
        tex.Apply();

        File.WriteAllBytes(PlayerSpritePath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.Refresh();

        var importer = AssetImporter.GetAtPath(PlayerSpritePath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = TextureSize;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(PlayerSpritePath);
    }

    private static void EnsureSkillQ(GameObject player, Projectile2D projectilePrefab)
    {
        PlayerSkillQ2D skillQ = player.GetComponent<PlayerSkillQ2D>();
        if (skillQ == null)
        {
            skillQ = Undo.AddComponent<PlayerSkillQ2D>(player);
            Debug.Log("QuickSetupTool: Added PlayerSkillQ2D to 'Player'.", player);
        }

        var so = new SerializedObject(skillQ);
        SerializedProperty prefabProp = so.FindProperty("projectilePrefab");
        if (prefabProp.objectReferenceValue == null && projectilePrefab != null)
        {
            prefabProp.objectReferenceValue = projectilePrefab;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(skillQ);
        }
    }

    private static void EnsureBasicAttack(GameObject player, Projectile2D projectilePrefab)
    {
        PlayerBasicAttack2D basicAttack = player.GetComponent<PlayerBasicAttack2D>();
        if (basicAttack == null)
        {
            basicAttack = Undo.AddComponent<PlayerBasicAttack2D>(player);
            Debug.Log("QuickSetupTool: Added PlayerBasicAttack2D to 'Player'.", player);
        }

        var so = new SerializedObject(basicAttack);
        SerializedProperty prefabProp = so.FindProperty("projectilePrefab");
        if (prefabProp.objectReferenceValue == null && projectilePrefab != null)
        {
            prefabProp.objectReferenceValue = projectilePrefab;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(basicAttack);
        }
    }

    private static void EnsureUltR(GameObject player, Projectile2D projectilePrefab)
    {
        PlayerUltR2D ultR = player.GetComponent<PlayerUltR2D>();
        if (ultR == null)
        {
            ultR = Undo.AddComponent<PlayerUltR2D>(player);
            Debug.Log("QuickSetupTool: Added PlayerUltR2D to 'Player'.", player);
        }

        var so = new SerializedObject(ultR);
        SerializedProperty prefabProp = so.FindProperty("projectilePrefab");
        if (prefabProp.objectReferenceValue == null && projectilePrefab != null)
        {
            prefabProp.objectReferenceValue = projectilePrefab;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(ultR);
        }
    }

    private static Projectile2D GetOrCreateProjectilePrefab(Sprite sprite)
    {
        GameObject existingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ProjectilePrefabPath);
        if (existingPrefab != null)
        {
            return existingPrefab.GetComponent<Projectile2D>();
        }

        if (!AssetDatabase.IsValidFolder(PrefabFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        var temp = new GameObject("ProjectileQ");
        try
        {
            temp.transform.localScale = new Vector3(0.4f, 0.2f, 1f);

            var sr = temp.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = new Color(1f, 0.85f, 0.2f, 1f);

            var col = temp.AddComponent<BoxCollider2D>();
            col.isTrigger = true;

            var rb = temp.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;

            temp.AddComponent<Projectile2D>();

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(temp, ProjectilePrefabPath);
            Debug.Log($"QuickSetupTool: Created projectile prefab at {ProjectilePrefabPath}.", saved);
            return saved != null ? saved.GetComponent<Projectile2D>() : null;
        }
        finally
        {
            Object.DestroyImmediate(temp);
        }
    }
}
#endif
