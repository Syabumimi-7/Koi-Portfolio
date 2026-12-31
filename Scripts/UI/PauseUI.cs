using UnityEngine;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private StageController stageController;

    // ポーズ画面を表示する
    public void Show()
    {
        pausePanel.SetActive(true);
    }

    // ポーズ画面を非表示にする
    public void Hide()
    {
        pausePanel.SetActive(false);
    }

    // 再開ボタンが押されたときに呼ばれる
    public void OnResumeButtonClicked()
    {
        stageController.ResumeGame();
    }

    // タイトルに戻るボタンが押されたときに呼ばれる
    public void OnReturnTitleButtonClicked()
    {
        stageController.ReturnToTitle();
    }
}
