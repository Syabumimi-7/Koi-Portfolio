using System.Collections.Generic;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private CheckpointNotificationUI checkpointNotificationUI;

    // ステージにある全チェックポイント
    private Checkpoint[] checkpoints;

    // 最後に通過したチェックポイント
    public Checkpoint currentCheckpoint;

    // 通過したチェックポイントの最大ID
    // 一方通行、一本道のゲームなので
    // 通過したチェックポイント一覧を簡単に取得できる
    private int maxUnlockedCheckpointId = 0;

    void Awake()
    {
        // ゲーム開始時、保存されている最大IDを読み込む
        maxUnlockedCheckpointId = saveManager.LoadMaxCheckpointId();

        // 全てのチェックポイントを取得
        checkpoints = FindObjectsByType<Checkpoint>(FindObjectsSortMode.None);

        // 取得したチェックポイントを昇順にソート
        System.Array.Sort(checkpoints, (a, b) => a.checkpointId.CompareTo(b.checkpointId));
    }

    // 最後に通過したチェックポイントを記録する
    public void RegisterCheckpoint(Checkpoint checkpoint)
    {
        // 現在のチェックポイントと同じならリターン
        if (checkpoint == currentCheckpoint)
        {
            return;
        }

        // 最後に通過したチェックポイントを更新
        currentCheckpoint = checkpoint;

        // チェックポイント通過通知を表示する
        checkpointNotificationUI.Show(checkpoint.checkpointId);

        // 通過したチェックポイントの最大IDを更新
        if (checkpoint.checkpointId > maxUnlockedCheckpointId)
        {
            maxUnlockedCheckpointId = checkpoint.checkpointId;
            saveManager.SaveMaxCheckpointId(maxUnlockedCheckpointId);
        }
    }

    // 復帰距離を取得する
    public float GetRespawnDistance()
    {
        float respawnDistance;

        if (currentCheckpoint == null)
        {
            // まだチェックポイントを通過していなければ0
            respawnDistance = 0f;
        }
        else
        {
            respawnDistance = currentCheckpoint.respawnDistance;
        }

        return respawnDistance;
    }

    // 解放済みチェックポイントの一覧をリストで取得する
    public List<Checkpoint> GetUnlockedCheckpoints()
    {
        List<Checkpoint> unlockedCheckpoints = new List<Checkpoint>();

        // 全チェックポイントを見る
        foreach (Checkpoint checkpoint in checkpoints)
        {
            // 最大ID以下のものをリストに追加
            if (checkpoint.checkpointId <= maxUnlockedCheckpointId)
            {
                unlockedCheckpoints.Add(checkpoint);
            }
        }

        return unlockedCheckpoints;
    }

    // 最後に通過したチェックポイントを更新する
    // つづきからでゲームを始めたときに呼び出す
    public void SetCurrentCheckpoint(Checkpoint checkpoint)
    {
        // 現在のチェックポイントと同じならリターン
        if (checkpoint == currentCheckpoint)
        {
            return;
        }

        // 最後に通過したチェックポイントを更新
        currentCheckpoint = checkpoint;
    }
}
