using System.Collections;
using UnityEngine;

public class StageController : MonoBehaviour
{
    [SerializeField] private InputHandler inputHandler;
    [SerializeField] private RiverPath riverPath;
    [SerializeField] private PlayerRespawn playerRespawn;
    [SerializeField] private CheckpointManager checkpointManager;
    [SerializeField] private TitleUI titleUI;
    [SerializeField] private CheckpointSelectUI checkpointSelectUI;
    [SerializeField] private PauseUI pauseUI;
    [SerializeField] private GameUI gameUI;
    [SerializeField] private ClearSequence clearSequence;

    // 川の中心線に沿って進んだ距離
    public float travelDistance = 0f;

    // 滝に入る位置
    // 滝の少し前から上下移動とジャンプが制限される
    [SerializeField] private float waterfallStartDistance;
    [SerializeField] private float jumpRestrictionDistance;

    // ゲームの状態を保存する
    public enum StageState
    {
        Title,
        CheckpointSelect,
        Paused,
        Playing,
        Failed,
        Respawning,
        ReturningToTitle,
        Cleared
    }
    public StageState currentState = StageState.Title;

    // 失敗したときにリスポーンするまで待つ
    [SerializeField] private float respawnDelay = 0f;
    private Coroutine respawnCoroutine;

    // 画面暗転用
    [SerializeField] private Fade screenFade;
    [SerializeField] private CanvasGroup screenFadeGroup;

    // タイトルへの遷移時間
    [SerializeField] private float titleFadeDuration = 0.3f;

    // リスポーン時の暗転時間
    [SerializeField] private float respawnFadeInDuration = 0.15f;
    [SerializeField] private float respawnFadeOutDuration = 0.2f;

    // ステージにある全雷
    private Lightning[] lightnings;

    void Awake()
    {
        // 全ての雷を取得
        lightnings = FindObjectsByType<Lightning>(FindObjectsSortMode.None);
    }

    void Update()
    {
        if (inputHandler.ConsumePauseInput())
        {
            TogglePause();
        }
    }

    // 滝のjumpRestrictionDistance手前からジャンプを禁止
    public bool IsJumpRestricted()
    {
        if (travelDistance >= waterfallStartDistance - jumpRestrictionDistance)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // 失敗したときに呼ぶ
    public void OnPlayerFailed()
    {
        if (currentState == StageState.Playing)
        {
            currentState = StageState.Failed;
            respawnCoroutine = StartCoroutine(RespawnAfterDelay(respawnDelay));
        }
    }

    // ゲームを始める
    public void StartGame(Checkpoint checkpoint)
    {
        // タイトル画面とチェックポイント選択画面以外では開始しない
        if (currentState == StageState.Title || currentState == StageState.CheckpointSelect)
        {
            // 暗転するかどうかを取得する
            bool useFade = currentState == StageState.CheckpointSelect;

            // 現在のチェックポイントを更新する
            checkpointManager.SetCurrentCheckpoint(checkpoint);

            // リスポーンの一連の処理を開始する
            StartCoroutine(RespawnSequence(useFade));
        }
    }

    // タイトルでつづきからを押したときに呼ぶ
    // チェックポイント選択画面に遷移する
    public void OpenCheckpointSelect()
    {
        // ゲームの状態を変更する
        currentState = StageState.CheckpointSelect;

        // タイトル画面を非表示にする
        titleUI.Hide();

        // チェックポイント選択画面を表示する
        checkpointSelectUI.Show();
    }

    // ポーズボタンが押されたときに呼ぶ
    private void TogglePause()
    {
        // Playing状態ならポーズを開始する
        if (currentState == StageState.Playing)
        {
            PauseGame();
        }
        // Paused状態ならポーズを解除する
        else if (currentState == StageState.Paused)
        {
            ResumeGame();
        }
    }

    // ポーズ状態にするメソッド
    private void PauseGame()
    {
        // ゲームの状態をPausedに変更する
        currentState = StageState.Paused;

        // ゲーム内時間を停止する
        Time.timeScale = 0f;

        // ポーズ画面を表示する
        pauseUI.Show();
    }

    // ポーズ状態からプレイング状態にするメソッド
    public void ResumeGame()
    {
        // ゲームの状態をPlayingに変更する
        currentState = StageState.Playing;

        // ゲーム内時間を通常速度に戻す
        Time.timeScale = 1f;

        // ポーズ画面を非表示にする
        pauseUI.Hide();
    }

    // 暗転しないタイトル画面に遷移するメソッド
    public void OpenTitle()
    {
        // ゲームの状態をTitleに変更する
        currentState = StageState.Title;

        // チェックポイント選択画面を非表示にする
        checkpointSelectUI.Hide();

        // ポーズ画面を非表示にする
        pauseUI.Hide();

        // ゲームのUIを非表示にする
        gameUI.Hide();

        // ポーズ画面から呼ばれたとき用にゲームの停止を再開する
        Time.timeScale = 1f;

        // タイトル画面を表示する
        titleUI.Show();
    }

    // 暗転するタイトル画面に遷移するメソッド
    public void ReturnToTitle()
    {
        // Paused状態でなければreturnする
        if (currentState != StageState.Paused)
        {
            return;
        }

        // ReturningToTitle状態に変更する
        currentState = StageState.ReturningToTitle;

        // タイトル遷移のコルーチンを開始する
        StartCoroutine(ReturnToTitleWithFade());
    }

    // 暗転してタイトルに戻るコルーチン
    private IEnumerator ReturnToTitleWithFade()
    {
        // ボタン操作を遮断する
        screenFadeGroup.blocksRaycasts = true;

        // 暗転する
        yield return screenFade.FadeIn(titleFadeDuration);

        // ゲームプレイ中の状態を初期化する
        ResetGame();

        // タイトル画面を開く
        OpenTitle();

        // 暗転を解除する
        yield return screenFade.FadeOut(titleFadeDuration);

        // ボタン操作を許可する
        screenFadeGroup.blocksRaycasts = false;
    }

    // 指定秒数待ってからリスポーンするコルーチン
    private IEnumerator RespawnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (currentState == StageState.Failed)
        {
            yield return RespawnSequence(true);
        }
        respawnCoroutine = null;
    }

    // リスポーンするときに呼ぶ
    // プレイヤーとステージの状態を初期化する
    public void Respawn()
    {
        // リスポーン地点を取得する
        float respawnDistance = checkpointManager.GetRespawnDistance();
        float progress = riverPath.GetProgress(respawnDistance);
        Vector3 respawnPosition = riverPath.GetSplinePosition(progress);

        // プレイヤーを初期化する
        playerRespawn.ResetPlayer(respawnPosition);

        // 雷を初期化する
        foreach (Lightning lightning in lightnings)
        {
            lightning.ResetLightning();
        }

        // 進行距離を更新する
        DistanceRespawn(respawnDistance);
    }

    // リスポーンの処理をする
    private IEnumerator RespawnSequence(bool useFade)
    {
        // リスポーン状態に変更する
        currentState = StageState.Respawning;

        // 暗転する場合
        if (useFade)
        {
            // ボタン操作を遮断する
            screenFadeGroup.blocksRaycasts = true;

            // 暗転する
            yield return screenFade.FadeIn(respawnFadeInDuration);
        }

        // タイトル画面を非表示にする
        titleUI.Hide();

        // チェックポイント選択画面を非表示にする
        checkpointSelectUI.Hide();

        // ゲームUIを表示する
        gameUI.Show();

        // リスポーン処理を実行する
        Respawn();

        // 暗転する場合
        if (useFade)
        {
            // 暗転を解除する
            yield return screenFade.FadeOut(respawnFadeOutDuration);

            // ボタン操作を許可する
            screenFadeGroup.blocksRaycasts = false;
        }

        // Playing状態に変更する
        currentState = StageState.Playing;
    }

    // クリアしたときに呼ばれる
    public void OnPlayerCleared()
    {
        // Playing状態であるか確認
        if (currentState == StageState.Playing)
        {
            // Cleard状態に変更
            currentState = StageState.Cleared;

            // ゲーム中のUIを非表示にする
            gameUI.Hide();

            // クリア処理の開始
            StartCoroutine(ClearGame());
        }
    }

    // クリア処理
    private IEnumerator ClearGame()
    {
        // クリア演出を実行する
        yield return clearSequence.Play();

        // タイトル遷移状態に変更する
        currentState = StageState.ReturningToTitle;

        // 暗転してタイトル画面に戻る
        yield return ReturnToTitleWithFade();
    }

    // ゲームプレイ中の状態を初期化する
    private void ResetGame()
    {
        checkpointManager.SetCurrentCheckpoint(null);
        Respawn();

        // 進化状態を初期化
        clearSequence.ResetSequence();
    }

    // travelDistanceを更新する
    public void DistanceRespawn(float respawnDistance)
    {
        travelDistance = respawnDistance;
    }
}
