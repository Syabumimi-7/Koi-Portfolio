using UnityEngine;

public class PlayerState : MonoBehaviour
{
    // 鯉の状態をbool型で定義する
    public bool isJumping = false;

    // プレイヤーの状態をリセットする
    public void ResetPlayerState()
    {
        isJumping = false;
    }
}
