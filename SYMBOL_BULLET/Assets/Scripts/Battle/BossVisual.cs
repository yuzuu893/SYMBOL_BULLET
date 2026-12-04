using TMPro;
using UnityEngine;

/// <summary>
/// ボスの見た目を BossData に合わせて切り替える
/// 画像（Sprite）があれば画像を、なければ記号の文字を表示する
/// </summary>
public class BossVisual : MonoBehaviour
{
    [Header("表示部品")]
    [Tooltip("記号を文字で表示するTMP（ボスの子オブジェクト）")]
    [SerializeField] private TMP_Text symbolText;

    [Tooltip("画像表示に使うSpriteRenderer（ボス本体）")]
    [SerializeField] private SpriteRenderer bodyRenderer;

    /// <summary>BossData の内容を見た目に反映する。</summary>
    public void Apply(BossData data)
    {
        if (data == null) return;

        if (data.SymbolSprite != null)
        {
            // 画像あり：本体のSpriteRendererに画像を表示し、文字は隠す
            if (bodyRenderer != null)
            {
                bodyRenderer.enabled = true;
                bodyRenderer.sprite = data.SymbolSprite;
                bodyRenderer.color = data.BossColor;
            }
            if (symbolText != null) symbolText.gameObject.SetActive(false);
        }
        else
        {
            // 画像なし：四角形を隠し、記号の文字を表示する
            if (bodyRenderer != null) bodyRenderer.enabled = false;
            if (symbolText != null)
            {
                symbolText.gameObject.SetActive(true);
                symbolText.text = data.Symbol;
                symbolText.color = data.BossColor;
            }
        }
    }
}
