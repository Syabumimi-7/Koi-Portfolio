using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    // 入力情報を保存する変数
    public Vector2 MoveInput { get; private set; }
    public bool IsBoostPressed { get; private set; }
    private bool pauseRequested;

    // Moveの入力を検知したとき呼び出される
    public void OnMove(InputAction.CallbackContext context)
    {
        // MoveInputに上下左右の入力を格納
        MoveInput = context.ReadValue<Vector2>();

        // 入力が離されたらMoveInputを0にする
        if (context.canceled)
        {
            MoveInput = Vector2.zero;
        }
    }

    // Boostの入力を検知したとき呼び出される
    public void OnBoost(InputAction.CallbackContext context)
    {
        // ボタンが押されているときだけIsBoostPressedをtrueにする
        if (context.performed)
        {
            IsBoostPressed = true;
        }
        if (context.canceled)
        {
            IsBoostPressed = false;
        }
    }

    // Pauseの入力を検知したとき呼び出される
    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            pauseRequested = true;
        }
    }

    // 1回の入力に対して一度だけtrueを返す
    // ポーズの入力を押され続けていてもこれをUpdateで
    // 呼ぶことでtureが返るのは最初の一度だけ
    public bool ConsumePauseInput()
    {
        bool requested = pauseRequested;
        pauseRequested = false;
        return requested;
    }
}
