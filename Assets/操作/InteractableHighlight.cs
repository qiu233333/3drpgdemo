using UnityEngine;

public class InteractableHighlight : MonoBehaviour
{
    [Header("高亮设置")]
    public Color highlightColor = Color.yellow;
    public float highlightIntensity = 1.5f;

    [Header("是否靠近自动高亮")]
    public bool highlightWhenPlayerNear = true;

    private Renderer[] renderers;
    private Material[][] originalMaterials;
    private Color[][] originalEmissionColors;

    private bool isHighlighted = false;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();

        originalMaterials = new Material[renderers.Length][];
        originalEmissionColors = new Color[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            // 使用 materials 会生成材质实例，不会直接修改 Project 里的原材质
            Material[] mats = renderers[i].materials;

            originalMaterials[i] = mats;
            originalEmissionColors[i] = new Color[mats.Length];

            for (int j = 0; j < mats.Length; j++)
            {
                if (mats[j].HasProperty("_EmissionColor"))
                {
                    originalEmissionColors[i][j] = mats[j].GetColor("_EmissionColor");
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!highlightWhenPlayerNear) return;

        if (other.CompareTag("Player"))
        {
            SetHighlight(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!highlightWhenPlayerNear) return;

        if (other.CompareTag("Player"))
        {
            SetHighlight(false);
        }
    }

    public void SetHighlight(bool enable)
    {
        if (isHighlighted == enable) return;

        isHighlighted = enable;

        for (int i = 0; i < renderers.Length; i++)
        {
            Material[] mats = renderers[i].materials;

            for (int j = 0; j < mats.Length; j++)
            {
                Material mat = mats[j];

                if (mat == null) continue;

                if (mat.HasProperty("_EmissionColor"))
                {
                    if (enable)
                    {
                        mat.EnableKeyword("_EMISSION");
                        mat.SetColor("_EmissionColor", highlightColor * highlightIntensity);
                    }
                    else
                    {
                        mat.SetColor("_EmissionColor", originalEmissionColors[i][j]);
                    }
                }
            }
        }
    }
}