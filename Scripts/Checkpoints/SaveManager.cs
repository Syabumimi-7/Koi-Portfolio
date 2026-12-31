using UnityEngine;

public class SaveManager : MonoBehaviour
{
    // 通過したチェックポイントの最大IDを表すキー
    private const string MaxCheckpointIdKey = "MaxCheckpointId";

    // IDを受け取ってPlayerPrefsに保存する
    public void SaveMaxCheckpointId(int id)
    {
        PlayerPrefs.SetInt(MaxCheckpointIdKey, id);
        PlayerPrefs.Save();
    }

    // PlayerPrefsから最大IDを読んで返す
    public int LoadMaxCheckpointId()
    {
        int id = PlayerPrefs.GetInt(MaxCheckpointIdKey, 0);
        return id;
    }
}
