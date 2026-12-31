using System.Collections;
using UnityEngine;
using TMPro;

public class CreditUI : MonoBehaviour
{
    // クレジットの内容
    [SerializeField, TextArea(3, 10)]
    private string[] creditPages;

    // クレジット表示用のテキスト
    [SerializeField] private TMP_Text creditText;

    // フェード処理
    [SerializeField] private Fade creditFade;
    [SerializeField] private Fade thankYouFade;

    // クレジット全体の表示時間
    [SerializeField] private float creditDuration = 10f;

    // 終了メッセージの表示時間
    [SerializeField] private float thankYouDuration = 3f;

    // フェードにかける時間
    [SerializeField] private float fadeDuration = 0.3f;

    void Start()
    {
        // 初期化する
        ResetCredit();
    }

    // クレジットを表示する
    public IEnumerator ShowCredits()
    {
        // クレジットが設定されていない場合の処理
        if (creditPages == null || creditPages.Length == 0)
        {
            yield return new WaitForSeconds(creditDuration);
            yield break;
        }

        // 1ページ当たりの表示時間を計算する
        float pageDuration = creditDuration / creditPages.Length;

        // フェード時間を計算する
        float actualFadeDuration = Mathf.Min(fadeDuration, pageDuration / 2f);

        // 完全に表示しておく時間を計算する
        float waitDuration = pageDuration - actualFadeDuration * 2f;

        foreach (string page in creditPages)
        {
            // 表示するテキストを更新する
            creditText.text = page;

            // フェードインする
            yield return creditFade.FadeIn(actualFadeDuration);

            // 指定時間待機する
            yield return new WaitForSeconds(waitDuration);

            // フェードアウトする
            yield return creditFade.FadeOut(actualFadeDuration);
        }
    }

    // 終了メッセージを表示する
    public IEnumerator ShowThankYou()
    {
        // フェードインする
        yield return thankYouFade.FadeIn(fadeDuration);

        // 指定時間待機する
        yield return new WaitForSeconds(thankYouDuration);

        // フェードアウトする
        yield return thankYouFade.FadeOut(fadeDuration);
    }

    // クレジットを初期化する
    public void ResetCredit()
    {
        // クレジットを完全に透明にする
        creditFade.SetValue(0f);

        // 終了メッセージを完全に透明にする
        thankYouFade.SetValue(0f);
    }
}
