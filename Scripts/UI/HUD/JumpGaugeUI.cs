using UnityEngine;
using UnityEngine.UI;

public class JumpGaugeUI : MonoBehaviour
{
    [SerializeField] private ActionController actionController;
    [SerializeField] private Image jumpFill;

    // プレイヤーの座標
    [SerializeField] private Transform playerTransform;

    // ゲーム画面を映しているカメラ
    [SerializeField] private Camera gameCamera;

    // ジャンプゲージ自身のRectTransform
    [SerializeField] private RectTransform gaugeRect;

    // ジャンプゲージの親のRectTransform
    [SerializeField] private RectTransform parentRect;

    // プレイヤーからの表示位置のずれ
    [SerializeField] private Vector2 offset = new Vector2(0f, 100f);

    void LateUpdate()
    {
        // ジャンプ長押しの進行度を取得する
        float progress = actionController.GetJumpHoldProgress();

        // 進行度をゲージに反映する
        jumpFill.fillAmount = progress;

        // ゲージの位置を更新する
        if (progress > 0)
        {
            UpdateGaugePosition();
        }
    }

    // プレイヤーの位置に合わせてゲージの表示位置を更新する
    private void UpdateGaugePosition()
    {
        // プレイヤーのワールド座標をスクリーン座標に変換する
        Vector3 screenPosition = gameCamera.WorldToScreenPoint(playerTransform.position);

        // スクリーン座標をUIのローカル座標に変換する
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, screenPosition, null, out Vector2 localPosition);

        // オフセットを加えてジャンプゲージの位置を更新する
        gaugeRect.anchoredPosition = localPosition + offset;
    }
}
