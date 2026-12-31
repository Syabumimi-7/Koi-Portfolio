using UnityEngine;

public class TitleUI : MonoBehaviour
{
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private StageController stageController;

    // タイトル画面を表示する
    public void Show()
    {
        titlePanel.SetActive(true);
    }

    // タイトル画面を非表示にする
    public void Hide()
    {
        titlePanel.SetActive(false);
    }

    // はじめからが押されたときに実行する
    public void OnStartButtonClicked()
    {
        Hide();
        stageController.StartGame(null);
    }

    // つづきからが押されたときに実行する
    public void OnContinueButtonClicked()
    {
        Hide();
        stageController.OpenCheckpointSelect();
    }
}
