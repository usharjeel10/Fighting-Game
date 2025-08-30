using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBarFill : MonoBehaviour
{
    [SerializeField] private Image fillImage;           
    [SerializeField] private RectTransform punchImage;
    [SerializeField] private TextMeshProUGUI progression;
    private float targetProgress = 1f; 
    private float fillSpeed; 
    private float currentProgress = 0f;
    private float ProgressDuration=5;
    private void Start()
    {
        fillSpeed = 1 / ProgressDuration;
    }
    void Update()
    {
        currentProgress = Mathf.MoveTowards(currentProgress, targetProgress, fillSpeed * Time.deltaTime);
        UpdateProgressBar(currentProgress);
        UpdatePunchPosition(currentProgress);
        updateProgressionText(currentProgress);
    }
    private void UpdateProgressBar(float value)
    {
            fillImage.fillAmount = value;
    }
    private void UpdatePunchPosition(float value)
    {
            float fillWidth = fillImage.rectTransform.rect.width;
            Vector3 newPos = punchImage.localPosition;
            newPos.x = (value * fillWidth) - (fillWidth / 2f);
            punchImage.localPosition = newPos;
    }
    private void updateProgressionText(float value)
    {
        progression.text = Mathf.RoundToInt(value * 100) + "%";
    }

}
