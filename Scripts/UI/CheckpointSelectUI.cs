using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CheckpointSelectUI : MonoBehaviour
{
    [SerializeField] private GameObject checkpointSelectPanel;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private Button checkpointButtonPrefab;
    [SerializeField] private CheckpointManager checkpointManager;
    [SerializeField] private StageController stageController;

    // 表示する
    public void Show()
    {
        // チェックポイントボタンを削除する
        ClearCheckpointButtons();

        // チェックポイントボタンを生成する
        CreateCheckpointButtons();

        checkpointSelectPanel.SetActive(true);
    }

    // 非表示にする
    public void Hide()
    {
        checkpointSelectPanel.SetActive(false);
    }

    // チェックポイント選択画面から
    // はじめからが押されたときに呼ぶ
    public void OnStartButtonClicked()
    {
        stageController.StartGame(null);
    }

    // もどるが押されたときに呼ぶ
    public void OnBackButtonClicked()
    {
        stageController.OpenTitle();
    }

    // チェックポイントボタンを生成する
    private void CreateCheckpointButtons()
    {
        // 解放済みチェックポイントのリストを取得する
        List<Checkpoint> checkpoints = checkpointManager.GetUnlockedCheckpoints();

        // 解放済みチェックポイントの数ぶん繰り返す
        foreach (Checkpoint checkpoint in checkpoints)
        {
            // ボタンを生成する
            Button button = Instantiate(checkpointButtonPrefab, buttonContainer);

            // 生成したボタンの文字を変える
            TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>();
            buttonText.text = $"CHECKPOINT {checkpoint.checkpointId}";

            // 生成したボタンが押された時の処理を追加する
            button.onClick.AddListener(() => OnCheckpointButtonClicked(checkpoint));
        }
    }

    // 生成済みのチェックポイントボタンを削除する
    // チェックポイント選択画面が開かれるたびに
    // ボタンが生成されるので一度削除する必要がある
    private void ClearCheckpointButtons()
    {
        // ボタンコンテナの子オブジェクトを順番に取得して削除していく
        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }
    }

    // チェックポイントボタンが押されたときに呼ぶ
    private void OnCheckpointButtonClicked(Checkpoint checkpoint)
    {
        stageController.StartGame(checkpoint);
    }
}
