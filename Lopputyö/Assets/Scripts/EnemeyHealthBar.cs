
using UnityEngine;

public class EnemeyHealthBar : MonoBehaviour
{
   


    public RectTransform fill;

    public float maxWidth = 100f;

    public void SetHealth(float currentHealth, float maxHealth)
    {
        float healthPercent = Mathf.Clamp01(currentHealth / maxHealth);

        Vector2 size = fill.sizeDelta;
        size.x = maxWidth * healthPercent;
        fill.sizeDelta = size;

        fill.pivot = new Vector2(0f, 0.5f);
        fill.anchorMin = new Vector2(0f, fill.anchorMin.y);
        fill.anchorMax = new Vector2(0f, fill.anchorMax.y);
    }
}


