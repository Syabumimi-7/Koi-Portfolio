using UnityEngine;
using UnityEngine.Splines;

public class RiverPath : MonoBehaviour
{
    // SplineContainerを参照するための変数
    [SerializeField] private SplineContainer splineContainer;

    // 進行度を受け取ってsplineの座標を返す
    public Vector3 GetSplinePosition(float t)
    {
        Vector3 position = splineContainer.EvaluatePosition(t);
        return position;
    }

    // 進行度を受け取って正規化した進行方向を返す
    public Vector3 GetSplineForwardDirection(float t)
    {
        Vector3 forwardDirection = splineContainer.EvaluateTangent(t);
        return forwardDirection.normalized;
    }

    // 進行度を受け取って正規化した上方向のベクトルを返す
    public Vector3 GetSplineUpDirection(float t)
    {
        Vector3 upDirection = splineContainer.EvaluateUpVector(t);
        return upDirection.normalized;
    }

    // 進行距離から0~1の進行度を計算する
    public float GetProgress(float travelDistance)
    {
        float progress = SplineUtility.GetNormalizedInterpolation(
                            splineContainer.Spline, travelDistance, PathIndexUnit.Distance);
        return progress;
    }

    // 経路の全長を計算する
    public float GetTotalLength()
    {
        float totalLength = splineContainer.CalculateLength();
        return totalLength;
    }

    // 進行度を受け取って基準点の横方向の単位法線ベクトルを取得
    public Vector3 GetSplineRightDirection(float progress)
    {
        Vector3 forward = GetSplineForwardDirection(progress);
        Vector3 up = GetSplineUpDirection(progress);
        Vector3 right = Vector3.Cross(up, forward).normalized;
        return right;
    }

    // 水面からの相対距離を計算する
    public float GetHeightFromSurface(float progress, Vector3 position)
    {
        // 現在の基準点と縦方向の法線ベクトル
        Vector3 currentPosition = GetSplinePosition(progress);
        Vector3 upDirection = GetSplineUpDirection(progress);

        // 基準点を中心とした位置ベクトルを縦方向の法線ベクトルに射影
        Vector3 offset = position - currentPosition;
        float height = Vector3.Dot(offset, upDirection);
        return height;
    }

    // 進行度から左右のずれを計算する
    public float GethorizontalOffset(float progress, Vector3 playerPosition)
    {
        // 進行度から基準点を取得
        Vector3 currentPosition = GetSplinePosition(progress);

        // 法線ベクトルに射影してずれを取得
        Vector3 currentRight = GetSplineRightDirection(progress);
        Vector3 offset = playerPosition - currentPosition;
        float horizontalOffset = Vector3.Dot(offset, currentRight);
        return horizontalOffset;
    }

    // 渡されたワールド座標から最も近い経路上の点の
    // 始点からの距離を計算する
    public float GetDistanceFromPosition(Vector3 position)
    {
        // ワールド座標をローカル座標に変換
        Vector3 localPosition = splineContainer.transform.InverseTransformPoint(position);

        // 最も近い地点の進行度を取得
        SplineUtility.GetNearestPoint(
            splineContainer.Spline, localPosition, out var _, out float progress);

        // 進行度を距離に変換する
        float distance = SplineUtility.ConvertIndexUnit(
            splineContainer.Spline, progress, PathIndexUnit.Distance);
        
        return distance;
    }
}
