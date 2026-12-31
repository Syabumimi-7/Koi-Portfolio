using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    [SerializeField] private RiverPath riverPath;
    [SerializeField] private StageController stageController;

    void LateUpdate()
    {
        // 現在の進行度を取得する
        float progress = riverPath.GetProgress(stageController.travelDistance);

        // スプラインの進行方向を取得する
        Vector3 forward = riverPath.GetSplineForwardDirection(progress);

        // スプラインの上方向を取得する
        Vector3 up = riverPath.GetSplineUpDirection(progress);

        // 2つのベクトルから回転を計算する
        Quaternion targetRotation = Quaternion.LookRotation(forward, up);

        // 回転を反映する
        transform.rotation = targetRotation;
    }
}
