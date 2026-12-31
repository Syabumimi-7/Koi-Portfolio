using UnityEngine;
using UnityEngine.UI;

public class BoostMeterUI : MonoBehaviour
{
    [SerializeField] private BoostAction boostAction;
    [SerializeField] private Image boostFill;   // ゲージの表示割合

    void LateUpdate()
    {
        // BoostActionから現在のメーターの値を取得する
        float boostMeter = boostAction.GetBoostMeter();

        // 取得した値をゲージの表示割合に反映する
        boostFill.fillAmount = boostMeter;
    }
}
