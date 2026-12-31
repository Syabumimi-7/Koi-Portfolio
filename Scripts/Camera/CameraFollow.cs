using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private RiverPath riverPath;
    [SerializeField] private StageController stageController;

    // 基準点からの距離を表す変数
    [SerializeField] private float cameraDistance;
    [SerializeField] private float cameraHeight;
    [SerializeField] private float lookAheadDistance;

    void LateUpdate()
    {
        // 現在の区間番号、進行方向、プレイヤーに対する基準点を取得
        float progress = riverPath.GetProgress(stageController.travelDistance);
        Vector3 forwardDirection = riverPath.GetSplineForwardDirection(progress);
        Vector3 centerPosition = riverPath.GetSplinePosition(progress);

        // 基準点を中心に縦方向の法線ベクトルを取得
        Vector3 up = riverPath.GetSplineUpDirection(progress);

        // カメラの目標座標を計算して座標を更新する
        Vector3 targetPosition = 
            centerPosition - forwardDirection * cameraDistance + up * cameraHeight;
        transform.position = targetPosition;
        
        // カメラの注視点を計算して向きを変える
        Vector3 targetPoint = centerPosition + forwardDirection * lookAheadDistance;
        transform.LookAt(targetPoint, up);
    }
}
