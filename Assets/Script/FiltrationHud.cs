using TMPro;
using UnityEngine;

public class FiltrationHud : MonoBehaviour
{
    [SerializeField] private Camera arenaCamera;
    [SerializeField] private PlayerController player;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text status;
    [SerializeField] private TMP_Text timer;
    [SerializeField] private string collectibleLabel = "Monedas";

    [SerializeField] private string levelHeading = "NIVEL 3   PLANTA DE FILTRACIÓN";

    internal RectTransform Reloj => timer != null ? timer.rectTransform : null;

    private int previousSeconds = -1;
    private int previousCoins = -1;
    private int previousEnemies = -1;
    private int previousTenths = -1;

    void LateUpdate()
    {
        if (arenaCamera != null)
        {
            arenaCamera.orthographicSize = Mathf.Max(12.59f, 22.78f / arenaCamera.aspect);
        }

        UpdateTimer();

        int coins = gameManager.MonedasRestantes;
        int enemies = gameManager.EnemigosRestantes;
        int tenths = player == null ? 0 : Mathf.CeilToInt(player.DashSecondsRemaining * 10f);
        if (coins == previousCoins && enemies == previousEnemies && tenths == previousTenths) return;

        previousCoins = coins;
        previousEnemies = enemies;
        previousTenths = tenths;

        string objective = $"{collectibleLabel} {coins}   |   Enemigos {enemies}";
        if (player != null)
        {
            string dash = tenths == 0 ? "Listo" : $"{tenths / 10f:0.0} s";
            objective += $"   |   Impulso [Espacio] {dash}";
        }

        status.text = $"<color=#8EF4E4>{levelHeading}</color>\n{objective}";
    }

    private void UpdateTimer()
    {
        if (timer == null) return;

        int seconds = gameManager.SegundosRestantes;
        if (seconds == previousSeconds) return;

        previousSeconds = seconds;
        timer.text = $"{seconds / 60:00}:{seconds % 60:00}";
        timer.color = seconds <= 15
            ? new Color32(255, 199, 104, 255)
            : new Color32(166, 237, 255, 255);
    }
}
