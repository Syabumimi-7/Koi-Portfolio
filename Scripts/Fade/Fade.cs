using System.Collections;
using UnityEngine;

// 抽象クラス
public abstract class Fade : MonoBehaviour
{
    // 現在のフェードの値（0～1）
    private float currentValue;

    // ポーズ中もフェードを進行させるか
    [SerializeField] private bool useUnscaledTime;

    // フェードの値を実際の表示に反映する
    protected abstract void ApplyValue(float value);

    // フェードの値を変更する
    public void SetValue(float value)
    {
        // 受け取った値を0～1の範囲に制限して保存する
        currentValue = Mathf.Clamp01(value);

        // 保存した値を実際の表示に反映する
        ApplyValue(currentValue);
    }

    // 指定した値までフェードの値を変化させる
    private IEnumerator FadeTo(float targetValue, float duration)
    {
        // フェード開始時の値を保存する
        float startValue = currentValue;

        // 経過時間を初期化する
        float elapsedTime = 0f;

        // 指定時間が経過するまで繰り返す
        while (elapsedTime < duration)
        {
            // 進行度を計算する
            float progress = Mathf.Clamp01(elapsedTime / duration);

            // Mathf.Lerpで現在の値を計算する
            float value = Mathf.Lerp(startValue, targetValue, progress);

            // SetValueで値を反映する
            SetValue(value);

            // 次のフレームまで待機する
            yield return null;

            // 経過時間を加算する
            // ポーズ時にフェードさせるかを選べる
            if (useUnscaledTime)
            {
                elapsedTime += Time.unscaledDeltaTime;
            }
            else
            {
                elapsedTime += Time.deltaTime;
            }
        }

        // 最後に目標値を設定する
        SetValue(targetValue);
    }

    // フェードインする
    public IEnumerator FadeIn(float duration)
    {
        yield return FadeTo(1f, duration);
    }

    // フェードアウトする
    public IEnumerator FadeOut(float duration)
    {
        yield return FadeTo(0f, duration);
    }
}
