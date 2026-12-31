using System.Collections;
using UnityEngine;

public class ClearSequence : MonoBehaviour
{
    // 進化演出
    [SerializeField] private PlayerEvolution playerEvolution;

    // クレジット表示
    [SerializeField] private CreditUI creditUI;

    // クリア演出を順番に実行する
    public IEnumerator Play()
    {
        // 鯉から竜に進化する
        yield return playerEvolution.Evolve();

        // クレジットを表示する
        yield return creditUI.ShowCredits();

        // 終了メッセージを表示する
        yield return creditUI.ShowThankYou();
    }

    // クリア演出を初期状態に戻す
    public void ResetSequence()
    {
        playerEvolution.ResetEvolution();
        creditUI.ResetCredit();
    }
}
