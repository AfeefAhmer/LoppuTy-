
using UnityEngine;

public class EnemeyHealthBar : MonoBehaviour
{
    public RectTransform fill;

    private float maxWidth;

    private void Awake()
    {
        // Haetaan Fillin todellinen leveys
        maxWidth = fill.rect.width;

        // Asetetaan Fill alkamaan vasemmalta
        fill.anchorMin = new Vector2(0f, 0.5f);
        fill.anchorMax = new Vector2(0f, 0.5f);
        fill.pivot = new Vector2(0f, 0.5f);

        fill.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal, maxWidth
        );
    }

    public void SetHealth(float currentHealth, float maxHealth)
    {
        if (maxHealth <= 0f) return;

        float percent = Mathf.Clamp01(currentHealth / maxHealth);

        fill.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            maxWidth * percent
        );
    }
}
