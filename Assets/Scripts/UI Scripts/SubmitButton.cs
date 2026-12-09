using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SubmitButton : MonoBehaviour
{

    [Header("Finish Button")]
    [SerializeField] private Button finishButton;
    [SerializeField] private Image buttonImage;
    [SerializeField] private float pressFlickerDuration = 0.12f;

    [Header("Finish Button Sprites")]
    [SerializeField] private Sprite finishIdle;
    [SerializeField] private Sprite finishPressed;

    private Coroutine flickerRoutine;
    void Start()
    {
        finishButton.onClick.RemoveAllListeners();
        finishButton.onClick.AddListener(OnStowShowClicked);

        buttonImage.sprite = finishIdle;
    }

    public void OnStowShowClicked()
    {
        if (flickerRoutine != null)
        {
            StopCoroutine(flickerRoutine);
        }

        flickerRoutine = StartCoroutine(FlickerAndToggle());
    }
    private IEnumerator FlickerAndToggle()
    {
        buttonImage.sprite = finishPressed;
        yield return new WaitForSecondsRealtime(pressFlickerDuration);
        buttonImage.sprite = finishIdle;
        flickerRoutine = null;
    }

}
