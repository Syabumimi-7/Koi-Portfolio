using UnityEngine;

public class MovementAction : MonoBehaviour
{
    [SerializeField] private RiverPath riverPath;

    // 1秒当たりの遊泳速度
    [SerializeField] private float swimSpeed;

    // ジャンプ処理のための変数
    [SerializeField] private float jumpHeight = 2f;   // ジャンプの最高到達点（水面からの高さ）
    [SerializeField] private float baseJumpDuration = 1f;   // ジャンプ開始時と同じ高さに戻ってくるまでの時間
    private float jumpElapsedTime = 0f;   // ジャンプ開始からの経過時間
    private float jumpStartHeight;   // ジャンプ開始時のワールド座標の高さ
    public float jumpStartHorizontalOffset;   // ジャンプ開始時の左右のずれ

    // 遊泳の移動量を計算する
    public Vector3 CalculateSwimMovement(
        Vector2 moveInput, float currentHeight, float travelDistance)
    {
        // 水面までの残り距離を計算
        // y軸移動量が残り距離を超える場合、移動量を制限するため
        float remainingDistance = Mathf.Max(0f, -currentHeight);
        
        // 進行度を取得して基準点を中心に縦と横の法線ベクトルを取得する
        float progress = riverPath.GetProgress(travelDistance);
        Vector3 right = riverPath.GetSplineRightDirection(progress);
        Vector3 up = riverPath.GetSplineUpDirection(progress);

        // 入力による移動量を計算
        // z軸方向は自動で進む奥行きなのでここでは0
        float x = moveInput.x * swimSpeed * Time.deltaTime;
        float y = Mathf.Min(moveInput.y * swimSpeed * Time.deltaTime, remainingDistance);
        Vector3 swimMovement = x * right + y * up;
        return swimMovement;
    }

    // ジャンプ開始時に呼ぶ
    public void StartJump(float currentHeight, float horizontalOffset)
    {
        ResetJumpTime();
        jumpStartHeight = currentHeight;
        jumpStartHorizontalOffset = horizontalOffset;
    }

    // ジャンプの経過時間を更新し、移動量を計算する
    public Vector3 CalculateJumpMovement(
        float currentHeight, float nextSurfaceHeight, out bool isLandingExpected)
    {
        // ジャンプの経過時間を更新
        jumpElapsedTime += Time.deltaTime;

        // 目標の高さを計算
        float jumpProgress = jumpElapsedTime / baseJumpDuration;
        float targetHeight = jumpStartHeight + 4 * jumpHeight * jumpProgress * (1 - jumpProgress);

        // 目標の高さが水面以下になるか判定する
        if (targetHeight <= nextSurfaceHeight)
        {
            // 着水予定なら水面の高さに制限する
            isLandingExpected = true;
            targetHeight = Mathf.Max(targetHeight, nextSurfaceHeight);
        }
        else
        {
            isLandingExpected = false;
        }

        // y軸の移動量を計算
        float y = targetHeight - currentHeight;
        Vector3 jumpMovement = new Vector3(0, y, 0);
        return jumpMovement;
    }

    // 経過時間を初期化する
    public void ResetJumpTime()
    {
        jumpElapsedTime = 0f;
    }
}
