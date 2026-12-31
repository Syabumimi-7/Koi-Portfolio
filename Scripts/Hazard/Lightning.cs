using UnityEngine;

public class Lightning : MonoBehaviour
{
    [SerializeField] private GameObject warningObject;
    [SerializeField] private GameObject strikeObject;
    [SerializeField] private StageController stageController;
    [SerializeField] private RiverPath riverPath;

    // 雷の状態
    private enum LightningState
    {
        Idle,
        Warning,
        Striking,
        Finished
    }

    // 今の雷の状態
    private LightningState currentState = LightningState.Idle;

    // 何m手前から予告を開始するか
    [SerializeField] private float activationDistance = 30f;

    // 予告を開始してから落雷するまでの時間
    [SerializeField] private float warningDuration = 3f;

    // 落雷している時間
    [SerializeField] private float strikeDuration = 0.5f;

    // 雷の配置地点までの進行距離
    private float lightningDistance;

    // 現在の状態になってからの経過時間
    private float elapsedTime;

    void Start()
    {
        // 雷のワールド座標から雷の距離を取得する
        lightningDistance = riverPath.GetDistanceFromPosition(transform.position);
    }

    void Update()
    {
        switch (currentState)
        {
            // 予告前の処理
            case LightningState.Idle:
                // ゲームの状態がPlayingでなければ処理を行わない
                if (stageController.currentState == StageController.StageState.Playing)
                {
                    // 雷までの残り距離を計算
                    float remainingDistance = lightningDistance - stageController.travelDistance;

                    // この雷通過前かつ距離が一定以上近づいたら予告開始
                    if (remainingDistance >= 0 && remainingDistance <= activationDistance)
                    {
                        StartWarning();
                    }
                }
                break;

            // 予告中の処理
            case LightningState.Warning:
                // 経過時間を加算する
                elapsedTime += Time.deltaTime;

                // 予告時間が経過したら落雷する
                if (elapsedTime >= warningDuration)
                {
                    StartStrike();
                }
                break;

            // 落雷中の処理
            case LightningState.Striking:
                // 経過時間を加算する
                elapsedTime += Time.deltaTime;

                // 落雷時間が経過したら落雷を終了する
                if (elapsedTime >= strikeDuration)
                {
                    FinishStrike();
                }
                break;

            // 落雷が終わった後の処理
            case LightningState.Finished:
                break;
        }
    }

    // 雷の予告を開始する
    private void StartWarning()
    {
        // 状態をWarningに変更する
        currentState = LightningState.Warning;

        // 経過時間を初期化する
        elapsedTime = 0f;

        // 予告用オブジェクトを表示する
        warningObject.SetActive(true);
    }

    // 落雷を開始する
    private void StartStrike()
    {
        // 状態をStrikingに変更する
        currentState = LightningState.Striking;

        // 経過時間を初期化する
        elapsedTime = 0f;

        // 予告用オブジェクトを非表示にする
        warningObject.SetActive(false);

        // 落雷用オブジェクトを表示する
        strikeObject.SetActive(true);
    }

    // 落雷を終了する
    private void FinishStrike()
    {
        // 状態をFinishedに変更する
        currentState = LightningState.Finished;

        // 経過時間を初期化する
        elapsedTime = 0f;

        // 落雷用オブジェクトを非表示にする
        strikeObject.SetActive(false);
    }

    // 雷を初期化する
    public void ResetLightning()
    {
        // 状態をIdleに戻す
        currentState = LightningState.Idle;

        // 経過時間を初期化する
        elapsedTime = 0f;

        // 予告用オブジェクトを非表示にする
        warningObject.SetActive(false);

        // 落雷用オブジェクトを非表示にする
        strikeObject.SetActive(false);
    }
}
