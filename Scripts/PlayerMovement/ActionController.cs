using UnityEngine;

public class ActionController : MonoBehaviour
{
    private InputHandler inputHandler;
    private MovementAction movementAction;
    private AutoMoveAction autoMoveAction;
    private BoostAction boostAction;
    private CharacterController characterController;
    private PlayerState playerState;
    [SerializeField] private RiverPath riverPath;
    [SerializeField] private StageController stageController;

    // ジャンプ処理に使う変数
    private float surfaceRiseHoldTime = 0f;   // 水面でWを長押しした時間
    [SerializeField] private float jumpHoldDuration = 1f;   // ジャンプするのに必要なW長押し時間

    void Awake()
    {
        // 最初に一度だけ参照を取得する
        inputHandler = GetComponent<InputHandler>();
        movementAction = GetComponent<MovementAction>();
        autoMoveAction = GetComponent<AutoMoveAction>();
        boostAction = GetComponent<BoostAction>();
        characterController = GetComponent<CharacterController>();
        playerState = GetComponent<PlayerState>();
    }

    void Update()
    {
        // ゲームの状態が操作可能でなければ通常処理を行わない
        if (!CanControlPlayer())
        {
            return;
        }

        // WASDとジャンプと自動前進の移動量を毎フレーム初期化
        Vector3 swimMovement = Vector3.zero;
        Vector3 jumpMovement = Vector3.zero;
        Vector3 autoMovement = Vector3.zero;

        // ジャンプ後に着水したか判定する変数
        bool isLandingExpected = false;

        // 自動前進の移動量を表す変数
        float nextDistance = 0;

        // 自動前進後の水面の高さ
        float nextSurfaceHeight = 0;

        // 水面からの相対距離を取得
        float progress = riverPath.GetProgress(stageController.travelDistance);
        float currentHeight = riverPath.GetHeightFromSurface(progress, transform.position);

        // 水面でWを一定時間長押しするとジャンプ状態に移行
        if (!playerState.isJumping && CanJump(inputHandler.MoveInput.y, currentHeight))
        {
            playerState.isJumping = true;
            surfaceRiseHoldTime = 0f;
            movementAction.StartJump(
                transform.position.y, riverPath.GethorizontalOffset(progress, transform.position));
        }

        // 加速メーターを更新する
        if (CanUpdateBoostMeter())
        {
            boostAction.UpdateBoostMeter(inputHandler.IsBoostPressed);
        }

        // 移動量を計算
        if (CanSwim())
        {
            swimMovement = movementAction.CalculateSwimMovement(
                inputHandler.MoveInput, currentHeight, stageController.travelDistance);
        }
        {
            float speedBonus = boostAction.GetSpeedBonus();
            autoMovement = autoMoveAction.CalculateAutoMovement(
                stageController.travelDistance, speedBonus, IsJump(), movementAction.jumpStartHorizontalOffset,
                out nextDistance, out nextSurfaceHeight);
        }
        if (IsJump())
        {
            jumpMovement = movementAction.CalculateJumpMovement(
                transform.position.y, nextSurfaceHeight, out isLandingExpected);
        }

        // 総移動量を計算してcharacterController.Move()で移動させる
        Vector3 totalMovement = swimMovement + jumpMovement + autoMovement;
        Vector3 beforePosition = transform.position;   // 予定移動量
        characterController.Move(totalMovement);
        Vector3 actualMovement = transform.position - beforePosition;   // 実際の移動量
        Vector3 movementDifference = totalMovement - actualMovement;   // 岸に引っかかるなどして移動できなかったベクトル

        // 今まで川の中心線に沿って進んだ距離を更新する
        Vector3 forwardDirection = riverPath.GetSplineForwardDirection(progress);
        float blockedForwardDistance = Vector3.Dot(movementDifference, forwardDirection);   // 進行方向と移動できなかったベクトルの内積をとって移動できなかった量を求める
        stageController.travelDistance = nextDistance- blockedForwardDistance;

        // ジャンプ中かつ着水予定の場合、実際に水面に到達したか確認する
        if (IsJump() && isLandingExpected)
        {
            float afterProgress = riverPath.GetProgress(stageController.travelDistance);
            float afterHeight = riverPath.GetHeightFromSurface(afterProgress, transform.position);

            // 水面との距離が許容誤差未満ならジャンプ状態を解除する
            if (IsAtWaterSurface(afterHeight))
            {
                playerState.isJumping = false;
            }
        }
    }

    // WASDで遊泳可能か判定する
    private bool CanSwim()
    {
        // ジャンプ中なら遊泳不可能
        if (playerState.isJumping == true)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    // ジャンプ状態に移行可能か判定する
    private bool CanJump(float yInput, float currentHeight)
    {
        // 滝に入る直前からジャンプ禁止区間
        if (stageController.IsJumpRestricted())
        {
            surfaceRiseHoldTime = 0f;
            return false;
        }

        // Wが押されているかつ鯉が水面にいれば長押し時間を加算
        // 鯉が水面にいるかどうかの判定は浮動小数点の誤差を考慮
        // 長押し時間が一定以上ならジャンプ状態に移行可能
        if (yInput > 0f && IsAtWaterSurface(currentHeight))
        {
            surfaceRiseHoldTime += Time.deltaTime;
            if (surfaceRiseHoldTime >= jumpHoldDuration)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        surfaceRiseHoldTime = 0f;
        return false;
    }

    // ジャンプ中か判定する
    private bool IsJump()
    {
        if (playerState.isJumping == true)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // 水面に着水しているか判定する
    // 引数currentHeightは水面からの相対距離を渡す
    private bool IsAtWaterSurface(float currentHeight)
    {
        if (Mathf.Abs(currentHeight) < 0.01f)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // 加速メーターが増減可能か判定する
    private bool CanUpdateBoostMeter()
    {
        if (playerState.isJumping == true)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    // 水面での長押しの進行度を返す
    public float GetJumpHoldProgress()
    {
        float jumpHoldProgress = Mathf.Clamp01(surfaceRiseHoldTime / jumpHoldDuration);
        return jumpHoldProgress;
    }

    // 水面での長押し時間をリセットする
    public void ResetInputTimers()
    {
        surfaceRiseHoldTime = 0f;
    }

    // 操作できるか判定
    // PlayingかClearedなら操作可能
    private bool CanControlPlayer()
    {
        return stageController.currentState == StageController.StageState.Playing ||
           stageController.currentState == StageController.StageState.Cleared;
    }
}
