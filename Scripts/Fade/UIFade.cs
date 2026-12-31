using UnityEngine;

public class UIFade : Fade
{
    [SerializeField] private CanvasGroup canvasGroup;

    protected override void ApplyValue(float value)
    {
        canvasGroup.alpha = value;
    }
}
