using UnityEngine;

public class BoostAction : MonoBehaviour
{
    private float boostMeter = 0;
    [SerializeField] private float chargeDuration;
    [SerializeField] private float decayDuration;
    [SerializeField] private float maxSpeedBonus;

    // 0~1の範囲でメーターの増減を処理する
    public void UpdateBoostMeter(bool isPressed)
    {
        if (isPressed)
        {
            boostMeter += Mathf.Min(Mathf.Clamp01(Time.deltaTime / chargeDuration), 1 - boostMeter);
        }
        else
        {
            boostMeter -= Mathf.Min(Mathf.Clamp01(Time.deltaTime / decayDuration), boostMeter);
        }
    }

    // メーターに応じた速度加速量を返す
    public float GetSpeedBonus()
    {
        float speedBonus = boostMeter * maxSpeedBonus;
        return speedBonus;
    }

    // ブーストメーターを初期化する
    public void ResetBoost()
    {
        boostMeter = 0f;
    }

    // メーターの値を取得するメソッド
    public float GetBoostMeter()
    {
        return boostMeter;
    }
}
