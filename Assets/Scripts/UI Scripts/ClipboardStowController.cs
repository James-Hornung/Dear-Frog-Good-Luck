using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ClipboardStowController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private RectTransform wrapperRect;
    [SerializeField] private Vector2 openAnchoredPosition = new Vector2(0f, 0f);
    [SerializeField] private Vector2 stowedAnchoredPosition = new Vector2(0f, -600f);
    [SerializeField] private float slideSpeed = 12f;
    [SerializeField] private bool startStowed = true;

    [Header("Stow/Hide Button")]
    [SerializeField] private Button stowShowButton;
    [SerializeField] private Image buttonImage;
    [SerializeField] private float pressFlickerDuration = 0.12f;

    [Header("Stow/Hide Button Sprites")]
    [SerializeField] private Sprite stowIdle;
    [SerializeField] private Sprite stowPressed;
    [SerializeField] private Sprite showIdle;
    [SerializeField] private Sprite showPressed;

    private bool isStowed;
    private Coroutine flickerRoutine;

    private GameManager gameManager;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();

        isStowed = startStowed;
        wrapperRect.anchoredPosition = isStowed ? stowedAnchoredPosition : openAnchoredPosition;

        stowShowButton.onClick.RemoveAllListeners();
        stowShowButton.onClick.AddListener(OnStowShowClicked);

        ApplyIdleSprite();

        gameObject.SetActive(gameManager.isFrog());
    }

    private void Update()
    {
        Vector2 target = isStowed ? stowedAnchoredPosition : openAnchoredPosition;
        wrapperRect.anchoredPosition = Vector2.Lerp(
            wrapperRect.anchoredPosition,
            target,
            Time.unscaledDeltaTime * slideSpeed
        );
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
        buttonImage.sprite = isStowed ? showPressed : stowPressed;
        yield return new WaitForSecondsRealtime(pressFlickerDuration);

        isStowed = !isStowed;
        ApplyIdleSprite();
        flickerRoutine = null;
    }

    private void ApplyIdleSprite()
    {
        buttonImage.sprite = isStowed ? stowIdle : showIdle;
    }
}