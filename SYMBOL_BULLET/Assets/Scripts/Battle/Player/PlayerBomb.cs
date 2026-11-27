using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// ボムを担当
/// 爆発の瞬間に存在する爆弾をすべてプレイヤー弾に変え、ボスへ跳ね返す
/// </summary>

public class PlayerBomb : MonoBehaviour
{
    [Header("ボム設定")]
    [Tooltip("戦闘開始時の所持数")]
    [Min(0)]
    [SerializeField] private int initialBombs = 3;

    [Tooltip("発動中の無敵時間（秒）")]
    [SerializeField] private float invincibleSeconds = 1f;

    [Tooltip("反射した弾の速度（ユニット/秒）")]
    [SerializeField] private float reflectSpeed = 10f;

    [Tooltip("反射した弾のダメージ倍率")]
    [Min(0.1f)]
    [SerializeField] private float damageMultiplier = 2f;

    [Tooltip("連続発動を防ぐ待ち時間（秒）")]
    [SerializeField] private float cooldown = 0.5f;

    [Tooltip("1回のボムで反射する弾の最大数。超えた分は反射せず消す。")]
    [Min(1)]
    [SerializeField] private int maxReflectedBullets = 25;

    [Header("参照")]
    [Tooltip("跳ね返す先のボス")]
    [SerializeField] private BossHealth boss;

    private PlayerHealth health;
    private int currentBombs;
    private float nextAvailableTime;

    public int CurrentBombs => currentBombs;

    ///<summary>所持数が変化した時</summary>
    public event Action<int> OnBombsChanged;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        currentBombs = initialBombs;
        nextAvailableTime = 0f;

        if (boss == null) Debug.LogWarning("[PlayerBomb] Bossが設定されていません 反射弾は真上に飛びます",this);
    }

    private void Start()
    {
        OnBombsChanged?.Invoke(currentBombs);
    }

    private void Update()
    {
        // 戦闘終了後（timeScale=0）や、倒れたあとは使えない
        if (Time.timeScale <= 0f || health.IsDefeated) return;

        Keyboard kb = Keyboard.current;
        if (kb != null && kb.spaceKey.wasPressedThisFrame)
        {
            TryUseBomb();
        }
    }

    private void TryUseBomb()
    {
        if (currentBombs <= 0) return;
        if (Time.time < nextAvailableTime) return;

        currentBombs--;
        nextAvailableTime = Time.time + cooldown;
        OnBombsChanged?.Invoke(currentBombs);

        health.GrantInvincibility(invincibleSeconds);

        // 反射対象を集める
        var targets = new System.Collections.Generic.List<Projectile>();
        foreach (Projectile p in FindObjectsByType<Projectile>(FindObjectsSortMode.None))
        {
            if (p.CanReflect) targets.Add(p);
        }

        // ボスに近い順に並べる（確実に届く弾を優先して反射する）
        bool hasBoss = boss != null && boss.gameObject.activeInHierarchy && !boss.IsDefeated;
        if (hasBoss)
        {
            Vector2 bossPos = boss.transform.position;
            targets.Sort((a, b) =>
                ((Vector2)a.transform.position - bossPos).sqrMagnitude
                .CompareTo(((Vector2)b.transform.position - bossPos).sqrMagnitude));
        }

        int reflected = 0;
        int erased = 0;
        for (int i = 0; i < targets.Count; i++)
        {
            Projectile p = targets[i];

            if (reflected < maxReflectedBullets)
            {
                Vector2 dir = Vector2.up;
                if (hasBoss)
                {
                    dir = (Vector2)boss.transform.position - (Vector2)p.transform.position;
                }
                p.Reflect(dir, reflectSpeed, damageMultiplier);
                reflected++;
            }
            else
            {
                Destroy(p.gameObject); // 上限を超えた弾は消すだけ
                erased++;
            }
        }

        Debug.Log($"[PlayerBomb] ボム発動：{reflected}発を反射、{erased}発を消去 / 残り{currentBombs}");
    }
}
