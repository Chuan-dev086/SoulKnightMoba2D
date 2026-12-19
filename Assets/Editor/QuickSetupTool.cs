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
    private const string EnemyPrefabPath = PrefabFolder + "/EnemyChaser.prefab";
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
            EnsurePlayerHealth(existing);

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
        EnsurePlayerHealth(player);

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

        var col = dummy.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        EnsureEnemyRigidbody(dummy);
        dummy.AddComponent<EnemyDummy2D>();

        Selection.activeGameObject = dummy;
        Debug.Log("QuickSetupTool: Created and configured 'Dummy' at (4, 0, 0).", dummy);
    }

    [MenuItem("Tools/Setup Playable Game")]
    public static void SetupPlayableGame()
    {
        SetupPlayer();

        Sprite sprite = GetOrCreatePlayerSprite();
        EnemyDummy2D enemyPrefab = GetOrCreateEnemyPrefab(sprite);

        EnsureArenaWalls(sprite);
        EnsureEnemySpawner(enemyPrefab);
        EnsureCameraFollow();
        EnsureGameHUD();

        Debug.Log("QuickSetupTool: Playable game loop setup complete.");
    }

    private static void EnsurePlayerHealth(GameObject player)
    {
        if (player.GetComponent<PlayerHealth2D>() == null)
        {
            Undo.AddComponent<PlayerHealth2D>(player);
            Debug.Log("QuickSetupTool: Added PlayerHealth2D to 'Player'.", player);
        }
    }

    private static EnemyDummy2D GetOrCreateEnemyPrefab(Sprite sprite)
    {
        GameObject existingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
        if (existingPrefab != null)
        {
            var existingCol = existingPrefab.GetComponent<BoxCollider2D>();
            bool needsRb = existingPrefab.GetComponent<Rigidbody2D>() == null;
            bool needsTrigger = existingCol != null && !existingCol.isTrigger;
            if (needsRb || needsTrigger)
            {
                using (var editScope = new PrefabUtility.EditPrefabContentsScope(EnemyPrefabPath))
                {
                    EnsureEnemyRigidbody(editScope.prefabContentsRoot);
                    var col = editScope.prefabContentsRoot.GetComponent<BoxCollider2D>();
                    if (col != null)
                    {
                        col.isTrigger = true;
                    }
                }

                Debug.Log($"QuickSetupTool: Updated enemy physics (Rigidbody2D / isTrigger) on {EnemyPrefabPath}.");
            }

            return existingPrefab.GetComponent<EnemyDummy2D>();
        }

        if (!AssetDatabase.IsValidFolder(PrefabFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        var temp = new GameObject("EnemyChaser");
        try
        {
            var sr = temp.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = new Color(0.9f, 0.25f, 0.25f, 1f);

            var col = temp.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            EnsureEnemyRigidbody(temp);
            temp.AddComponent<EnemyDummy2D>();

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(temp, EnemyPrefabPath);
            Debug.Log($"QuickSetupTool: Created enemy prefab at {EnemyPrefabPath}.", saved);
            return saved != null ? saved.GetComponent<EnemyDummy2D>() : null;
        }
        finally
        {
            Object.DestroyImmediate(temp);
        }
    }

    private static void EnsureEnemyRigidbody(GameObject target)
    {
        var rb = target.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = target.AddComponent<Rigidbody2D>();
        }

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private static void EnsureArenaWalls(Sprite wallSprite)
    {
        GameObject existing = GameObject.Find("ArenaWalls");
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing);
        }

        var root = new GameObject("ArenaWalls");
        Undo.RegisterCreatedObjectUndo(root, "Create Arena Walls");

        CreateWall(root.transform, "WallTop", new Vector2(0f, 7f), new Vector2(26f, 1f), wallSprite);
        CreateWall(root.transform, "WallBottom", new Vector2(0f, -7f), new Vector2(26f, 1f), wallSprite);
        CreateWall(root.transform, "WallLeft", new Vector2(-12.5f, 0f), new Vector2(1f, 15f), wallSprite);
        CreateWall(root.transform, "WallRight", new Vector2(12.5f, 0f), new Vector2(1f, 15f), wallSprite);
    }

    private static void CreateWall(Transform parent, string name, Vector2 pos, Vector2 size, Sprite wallSprite)
    {
        var wall = new GameObject(name);
        wall.transform.SetParent(parent, false);
        wall.transform.position = pos;
        wall.transform.localScale = new Vector3(size.x, size.y, 1f);

        var sr = wall.AddComponent<SpriteRenderer>();
        sr.sprite = wallSprite;
        sr.color = new Color(0.25f, 0.25f, 0.3f, 1f);

        wall.AddComponent<BoxCollider2D>();
    }

    private static void EnsureEnemySpawner(EnemyDummy2D enemyPrefab)
    {
        EnemySpawner2D spawner = Object.FindFirstObjectByType<EnemySpawner2D>();
        if (spawner == null)
        {
            var go = new GameObject("EnemySpawner");
            Undo.RegisterCreatedObjectUndo(go, "Create EnemySpawner");
            spawner = go.AddComponent<EnemySpawner2D>();
        }

        var so = new SerializedObject(spawner);
        SerializedProperty prefabProp = so.FindProperty("enemyPrefab");
        if (prefabProp.objectReferenceValue == null && enemyPrefab != null)
        {
            prefabProp.objectReferenceValue = enemyPrefab;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(spawner);
        }
    }

    private static void EnsureCameraFollow()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            Debug.LogWarning("QuickSetupTool: Main Camera not found. Skipping CameraFollow2D setup.");
            return;
        }

        if (mainCam.GetComponent<CameraFollow2D>() == null)
        {
            Undo.AddComponent<CameraFollow2D>(mainCam.gameObject);
        }
    }

    private static void EnsureGameHUD()
    {
        if (Object.FindFirstObjectByType<GameHUD2D>() != null)
        {
            return;
        }

        var go = new GameObject("GameHUD");
        Undo.RegisterCreatedObjectUndo(go, "Create GameHUD");
        go.AddComponent<GameHUD2D>();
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
