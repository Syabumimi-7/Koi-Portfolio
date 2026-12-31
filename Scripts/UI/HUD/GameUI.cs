using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject gameUIPanel;

    // ゲーム中のUIを表示する
    public void Show()
    {
        gameUIPanel.SetActive(true);
    }

    // ゲーム中のUIを非表示にする
    public void Hide()
    {
        gameUIPanel.SetActive(false);
    }
}
