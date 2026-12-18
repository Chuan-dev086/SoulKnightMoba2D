#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// One-click editor helper to create a configured Player object in the active scene.
/// </summary>
public static class QuickSetupTool
{
    [MenuItem("Tools/Setup Player")]
    public static void SetupPlayer()
    {
        GameObject existing = GameObject.Find("Player");
        if (existing != null)
        {
            Selection.activeGameObject = existing;
            Debug.Log("QuickSetupTool: 'Player' already exists in the scene. Skipped creation.", existing);
            return;
        }

        var player = new GameObject("Player");
        Undo.RegisterCreatedObjectUndo(player, "Setup Player");

        var sr = player.AddComponent<SpriteRenderer>();
        // ponytail: uses whiteTexture (4x4 at 4 PPU => 1x1 world unit) to avoid bundling a sprite asset.
        sr.sprite = Sprite.Create(
            Texture2D.whiteTexture,
            new Rect(0f, 0f, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
            new Vector2(0.5f, 0.5f),
            Texture2D.whiteTexture.width
        );
        sr.color = Color.white;

        player.AddComponent<BoxCollider2D>();
        player.AddComponent<TopDownMovement2D>();

        var rb = player.GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        Selection.activeGameObject = player;
        Debug.Log("QuickSetupTool: Created and configured 'Player' successfully.", player);
    }
}
#endif
