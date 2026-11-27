using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 戦闘画面のUI表示を担当
/// </summary>
public class BattleHUD : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private BattleManager battle;
    [SerializeField] private BossHealth boss;
    [SerializeField] private PlayerHealth player;
    [SerializeField] private PlayerBomb bomb;

    [Header("UI部品")]
    [SerializeField] private Slider bossHpSlider;
    [SerializeField] private TMP_Text playerHpText;
    [SerializeField] private TMP_Text bombText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text resultText;

    private void Start()
    {
        // 初期表示
        if (boss != null) UpdateBossHp(boss.CurrentHP, boss.MaxHP);
        if (player != null) UpdatePlayerHp(player.CurrentHP, player.MaxHP);
        if (bomb != null) UpdateBombs(bomb.CurrentBombs);
        if (resultText != null) resultText.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (boss != null) boss.OnHealthChanged += UpdateBossHp;
        if (player != null) player.OnHealthChanged += UpdatePlayerHp;
        if (bomb != null) bomb.OnBombsChanged += UpdateBombs;
        if (battle != null) battle.OnBattleEnded += ShowResult;
    }

    private void OnDisable()
    {
        if (boss != null) boss.OnHealthChanged -= UpdateBossHp;
        if (player != null) player.OnHealthChanged -= UpdatePlayerHp;
        if (bomb != null) bomb.OnBombsChanged -= UpdateBombs;
        if (battle != null) battle.OnBattleEnded -= ShowResult;
    }

    private void Update()
    {
        if (battle != null && timerText != null)
        {
            float t = battle.ElapsedTime;
            timerText.text = $"{(int)t / 60:00}:{t % 60f:00.0}";
        }
    }

    private void UpdateBossHp(int current, int max)
    {
        if (bossHpSlider != null) bossHpSlider.value = max > 0 ? (float)current / max : 0f;
    }

    private void UpdatePlayerHp(int current, int max)
    {
        if (playerHpText != null) playerHpText.text = $"HP {current} / {max}";
    }

    private void UpdateBombs(int count)
    {
        if (bombText != null) bombText.text = $"BOMB {count}  [SPACE]";
    }

    private void ShowResult(BattleState state)
    {
        if (resultText == null) return;
        string title = state == BattleState.Cleared ? "CLEAR" : "GAME OVER";
        resultText.text = title;
        resultText.gameObject.SetActive(true);
    }
}
