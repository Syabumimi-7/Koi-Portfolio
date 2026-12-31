using UnityEngine;

public class AutoMoveAction : MonoBehaviour
{
    [SerializeField] private RiverPath riverPath;

    // 自動前進の基本速度
    [SerializeField] private float baseSpeed;

    // 自動前進の移動量を計算する
    public Vector3 CalculateAutoMovement(
        float currentDistance, float speedBonus, bool isJumping, float jumpStartHorizontalOffset,
        out float nextDistance, out float nextSurfaceHeight)
    {
        // 今回の前進距離
        float forwardDistance = (baseSpeed + speedBonus) * Time.deltaTime;

        // 今回の移動後に到達する予定の進行距離
        nextDistance = Mathf.Min(currentDistance + forwardDistance, riverPath.GetTotalLength());

        // 現在の基準点と移動後の基準点と現在のプレイヤーの座標を取得する
        float currentProgress = riverPath.GetProgress(currentDistance);
        float nextProgress = riverPath.GetProgress(nextDistance);
        Vector3 currentPosition = riverPath.GetSplinePosition(currentProgress);
        Vector3 nextPosition = riverPath.GetSplinePosition(nextProgress);
        Vector3 playerPosition = transform.position;

        // 基準点を中心にして横方向と縦方向の法線ベクトルを取得する
        Vector3 currentRight = riverPath.GetSplineRightDirection(currentProgress);
        Vector3 currentUp = riverPath.GetSplineUpDirection(currentProgress);
        Vector3 nextRight = riverPath.GetSplineRightDirection(nextProgress);
        Vector3 nextUp = riverPath.GetSplineUpDirection(nextProgress);

        // 基準点からプレイヤーへのベクトルを取得して
        // 法線ベクトルに射影することで左右と上下のずれを取得する
        Vector3 offset = playerPosition - currentPosition;
        float horizontalOffset = Vector3.Dot(offset, currentRight);
        float verticalOffset = Vector3.Dot(offset, currentUp);

        // 移動後の基準点の位置にずれを足して移動後のプレイヤーの位置を計算する
        // ジャンプ中なら上下のずれを考慮しないでワールド座標に沿ってジャンプする
        Vector3 autoMovement;
        Vector3 nextSurfacePosition = nextPosition + jumpStartHorizontalOffset * nextRight;
        if (isJumping)
        {
            autoMovement = nextSurfacePosition - playerPosition;
            autoMovement.y = 0f;
        }
        else
        {
            Vector3 nextPlayerPosition = nextPosition + horizontalOffset * nextRight + verticalOffset * nextUp;
            autoMovement = nextPlayerPosition - playerPosition;
        }

        // 移動後の水面のワールド座標の高さ
        nextSurfaceHeight = nextSurfacePosition.y;

        // 移動するベクトルを返す
        return autoMovement;
    }
}
