using System.Collections;
using UnityEngine;
using TMPro;

public class CheckpointNotificationUI : MonoBehaviour
{
    [SerializeField] private TMP_Text notificationText;
    [SerializeField] private Fade fade;

    // 表示時間
    [SerializeField] private float displayDuration = 2f;

    // フェードにかける時間
    [SerializeField] private float fadeDuration = 0.3f;

    // 実行中の通知処理
    private Coroutine notificationCoroutine;

    void Awake()
    {
        // 初期状態は表示されていない
        Hide();
    }

    // チェックポイント通過通知を表示する
    public void Show(int checkpointId)
    {
        // 実行中のコルーチンがあれば中断
        // 二つの表示を同時にするのを防ぐ
        if (notificationCoroutine != null)
        {
            StopCoroutine(notificationCoroutine);
        }

        // テキストの内容を更新する
        notificationText.text = $"CHECKPOINT {checkpointId}";

        // コルーチンを開始する
        notificationCoroutine = StartCoroutine(ShowNotification());
    }

    // チェックポイント通過通知を非表示にする
    private void Hide()
    {
        // 実行中のコルーチンがあれば中断
        // 二つの表示を同時にするのを防ぐ
        if (notificationCoroutine != null)
        {
            StopCoroutine(notificationCoroutine);
        }

        // コルーチンの終了を記録する
        notificationCoroutine = null;

        // フェードの値を0にする
        fade.SetValue(0f);
    }

    // 通知を表示するコルーチン
    private IEnumerator ShowNotification()
    {
        // フェードインする
        yield return fade.FadeIn(fadeDuration);

        // 指定時間待機する
        yield return new WaitForSeconds(displayDuration);

        // フェードアウトする
        yield return fade.FadeOut(fadeDuration);

        // コルーチンの終了を記録する
        notificationCoroutine = null;
    }
}
