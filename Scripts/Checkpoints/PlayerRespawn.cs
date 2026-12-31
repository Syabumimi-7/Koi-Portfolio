using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private ActionController actionController;
    private MovementAction movementAction;
    private BoostAction boostAction;
    private CharacterController characterController;
    private PlayerState playerState;

    void Awake()
    {
        // 最初に一度だけ参照を取得する
        actionController = GetComponent<ActionController>();
        movementAction = GetComponent<MovementAction>();
        boostAction = GetComponent<BoostAction>();
        characterController = GetComponent<CharacterController>();
        playerState = GetComponent<PlayerState>();
    }

    // プレイヤーを指定座標にリスポーンする
    public void ResetPlayer(Vector3 respawnPosition)
    {
        // 各クラスに変数を初期化させる
        ResetState();

        // プレイヤーの座標を更新
        // リスポーン前の位置情報がCharacterControllerの移動処理に影響することを防ぐため
        // 一時的に無効化してから座標を変更する
        // 座標が元に戻ると、進行距離の補正によってtravelDistanceも戻ってしまう
        characterController.enabled = false;
        transform.position = respawnPosition;
        characterController.enabled = true;
    }

    // 各クラスに変数を初期化させる
    public void ResetState()
    {
        actionController.ResetInputTimers();
        movementAction.ResetJumpTime();
        boostAction.ResetBoost();
        playerState.ResetPlayerState();
    }
}
