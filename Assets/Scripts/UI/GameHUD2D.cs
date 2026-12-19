using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Minimal HUD showing player HP, kill count, and a Game Over restart overlay.
/// </summary>
public class GameHUD2D : MonoBehaviour
{
    private PlayerHealth2D playerHealth;
    private int currentHealth;
    private int maxHealth;
    private int killCount;
    private bool isGameOver;

    private void OnEnable()
    {
        EnemyDummy2D.OnAnyEnemyDefeated += HandleEnemyDefeated;
    }

    private void OnDisable()
    {
        EnemyDummy2D.OnAnyEnemyDefeated -= HandleEnemyDefeated;

        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= HandleHealthChanged;
            playerHealth.OnDied -= HandlePlayerDied;
        }
    }

    private void Start()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth2D>();
        if (playerHealth == null)
        {
            return;
        }

        currentHealth = playerHealth.CurrentHealth;
        maxHealth = playerHealth.MaxHealth;
        isGameOver = playerHealth.IsDead;

        playerHealth.OnHealthChanged += HandleHealthChanged;
        playerHealth.OnDied += HandlePlayerDied;
    }

    private void HandleHealthChanged(int current, int max)
    {
        currentHealth = current;
        maxHealth = max;
    }

    private void HandlePlayerDied()
    {
        isGameOver = true;
    }

    private void HandleEnemyDefeated()
    {
        killCount++;
    }

    private void OnGUI()
    {
        // ponytail: uses IMGUI to avoid Canvas/EventSystem/TMP font setup in Unity 6 New Input System.
        var labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold,
        };
        labelStyle.normal.textColor = Color.white;

        GUI.Label(new Rect(16f, 12f, 260f, 30f), $"HP: {currentHealth} / {maxHealth}", labelStyle);
        GUI.Label(new Rect(16f, 44f, 260f, 30f), $"Kills: {killCount}", labelStyle);

        if (!isGameOver)
        {
            return;
        }

        float boxW = 280f;
        float boxH = 140f;
        float boxX = (Screen.width - boxW) * 0.5f;
        float boxY = (Screen.height - boxH) * 0.5f;

        GUI.Box(new Rect(boxX, boxY, boxW, boxH), string.Empty);

        var titleStyle = new GUIStyle(labelStyle)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 28,
        };
        titleStyle.normal.textColor = new Color(1f, 0.35f, 0.35f, 1f);
        GUI.Label(new Rect(boxX, boxY + 20f, boxW, 40f), "GAME OVER", titleStyle);

        if (GUI.Button(new Rect(boxX + 70f, boxY + 80f, 140f, 38f), "Restart"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
