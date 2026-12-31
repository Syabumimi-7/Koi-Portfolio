using System.Collections;
using UnityEngine;

public class PlayerEvolution : MonoBehaviour
{
    // モデル
    [SerializeField] private GameObject koiModel;
    [SerializeField] private GameObject dragonModel;

    // 進化時の光
    [SerializeField] private Fade evolutionLight;

    // 演出時間
    [SerializeField] private float fadeInDuration = 1.5f;
    [SerializeField] private float fadeOutDuration = 1.5f;
    [SerializeField] private float evolutionWaitDuration = 0.5f;

    // 初期化する
    // MaterialFadeがAwakeでマテリアルを取得しているため
    // そちらの初期化が完了してからStartでSetValue()を呼び出したい
    private void Start()
    {
        ResetEvolution();
    }

    // 鯉から竜に進化する
    public IEnumerator Evolve()
    {
        // 光をフェードインする
        yield return evolutionLight.FadeIn(fadeInDuration);

        // 鯉のモデルを非表示にする
        koiModel.SetActive(false);

        // 竜のモデルを表示する
        dragonModel.SetActive(true);

        // 一定時間待機する
        yield return new WaitForSeconds(evolutionWaitDuration);

        // 光をフェードアウトする
        yield return evolutionLight.FadeOut(fadeOutDuration);
    }

    // 進化状態を初期化する
    // クリア後タイトルに戻る際に呼び出す
    public void ResetEvolution()
    {
        // 光を完全に透明にする
        evolutionLight.SetValue(0f);

        // 竜のモデルを非表示にする
        dragonModel.SetActive(false);

        // 鯉のモデルを表示する
        koiModel.SetActive(true);
    }
}
