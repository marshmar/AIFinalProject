using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GenreBarUI : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI genreNameText;
    public Slider probabilitySlider;
    public TextMeshProUGUI probabilityText;

    [Header("Slider Fill")]
    public Image fillImage;

    [Header("Colors")]
    public Color normalColor = new Color(1.0f, 0.85f, 0.1f); // 노란색
    public Color overThresholdColor = new Color(0.25f, 0.55f, 1.0f);   // 파란색
    public Color topColor = new Color(1.0f, 0.2f, 0.2f);        // 빨간색

    public void SetValue(string genreName, float probability, bool isTop, bool isOverThreshold)
    {
        probability = Mathf.Clamp01(probability);

        if (genreNameText != null)
            genreNameText.text = genreName;

        if (probabilitySlider != null)
        {
            probabilitySlider.minValue = 0f;
            probabilitySlider.maxValue = 1f;
            probabilitySlider.value = probability;
            probabilitySlider.interactable = false;
        }

        if (probabilityText != null)
            probabilityText.text = $"{probability * 100f:F1}%";

        if (fillImage != null)
        {
            if (isTop)
                fillImage.color = topColor;
            else if (isOverThreshold)
                fillImage.color = overThresholdColor;
            else
                fillImage.color = normalColor;
        }
    }
}