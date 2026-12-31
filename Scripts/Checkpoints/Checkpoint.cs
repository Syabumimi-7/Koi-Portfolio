using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private RiverPath riverPath;
    [SerializeField] private CheckpointManager checkpointManager;

    // このチェックポイントのID
    [SerializeField] public int checkpointId;

    // このチェックポイントに一番近い経路上の点の始点からの距離
    public float respawnDistance;

    void Start()
    {
        // respawnDistanceを計算
        respawnDistance = riverPath.GetDistanceFromPosition(transform.position);
    }

    // Playerと接触したら通過判定
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 最後に通過したチェックポイントとして登録
            checkpointManager.RegisterCheckpoint(this);
        }
    }
}
