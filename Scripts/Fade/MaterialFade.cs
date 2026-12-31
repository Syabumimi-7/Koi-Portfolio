using UnityEngine;

public class MaterialFade : Fade
{
    // フェード対象のRenderer
    [SerializeField] private Renderer targetRenderer;

    // 透明度を変更するマテリアル
    private Material targetMaterial;

    // マテリアルを取得する
    private void Awake()
    {
        targetMaterial = targetRenderer.material;
    }

    // マテリアルを破棄する
    private void OnDestroy()
    {
        if (targetMaterial != null)
        {
            Destroy(targetMaterial);
        }
    }

    protected override void ApplyValue(float value)
    {
        // 現在の色を取得する
        Color color = targetMaterial.color;

        // 透明度を変更する
        color.a = value;

        // 変更した色をマテリアルに反映する
        targetMaterial.color = color;
    } 
}
