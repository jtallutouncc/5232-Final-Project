using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI soulsText;
    [SerializeField] private int currentSouls = 0;
    private int bossesDefeated = 0;
    private const int bossesRequired = 3;
    private int maxSouls = 3;
    public bool HasDefeatedAllBosses => bossesDefeated >= bossesRequired;

    private void Start()
    {
        UpdateSoulsUI();
    }

    public void AddSoul()
    {
        if (currentSouls >= maxSouls) return;
        currentSouls ++;
        UpdateSoulsUI();
    }

    public bool SpendSoul()
    {
        if (currentSouls <= 0) return false;
        currentSouls --;
        UpdateSoulsUI();
        return true;
    }

    public int GetSouls()
    {
        return currentSouls;
    }

    private void UpdateSoulsUI()
    {
        if (soulsText != null)
        {
            soulsText.text = $"Souls: {currentSouls}/{maxSouls}";
        }
    }

    public void RegisterBossDefeat()
{
    bossesDefeated++;
}
}
