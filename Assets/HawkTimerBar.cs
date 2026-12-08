using UnityEngine;
using UnityEngine.UI;

public class HawkTimerBar : MonoBehaviour
{
    [SerializeField] private Slider progressSlider;
    [SerializeField] private float totalDuration = 180f;

    private void Start()
    {
        progressSlider.minValue = 0f;
        progressSlider.maxValue = totalDuration;
        progressSlider.value = 0f;
    }

    private void Update()
    {
        if (GameManager.Instance == null) return;
        float elapsed = totalDuration - GameManager.Instance.remainingTime;
        progressSlider.value = Mathf.Clamp(elapsed, 0f, totalDuration);
    }
}