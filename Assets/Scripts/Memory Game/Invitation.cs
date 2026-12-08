using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Invitation : MonoBehaviour
{
    [SerializeField] private GameObject invitationVisual;
    [SerializeField] private GameObject profileVisual;
    [SerializeField] private float flipHalfDuration = 0.09f;

    [Header("Invitation Types")]
    [SerializeField] public bool approved = false;

    private bool invitationTypeVisible = true;

    private Renderer targetRenderer;
    private SpriteRenderer targetSpriteRenderer;

    private Renderer profileRenderer;
    private SpriteRenderer profileSpriteRenderer;
    private Transform visualTransform;
    private Coroutine flipRoutine;

    [Header("Invitation Sprites")]
    [SerializeField] public Sprite inviteFront;
    [SerializeField] public Sprite inviteAccept;
    [SerializeField] public Sprite inviteReject;

    [SerializeField] public List<Sprite> invitePortraits;

    private bool hasSpawned = false;

    void Awake()
    {
        GameObject targetObject = invitationVisual != null ? invitationVisual : gameObject;
        GameObject profileObject = profileVisual != null ? profileVisual : gameObject;

        visualTransform = targetObject.transform;
        targetRenderer = targetObject.GetComponent<Renderer>();
        targetSpriteRenderer = targetObject.GetComponent<SpriteRenderer>();

        profileRenderer = profileObject.GetComponent<Renderer>();
        profileSpriteRenderer = profileObject.GetComponent<SpriteRenderer>();

        if (targetSpriteRenderer != null && inviteFront != null)
        {
            targetSpriteRenderer.sprite = inviteFront;
        }

        if (profileSpriteRenderer != null && invitePortraits != null && invitePortraits.Count > 0)
        {
            for (int attempt = 0; attempt < invitePortraits.Count; attempt++)
            {
                Sprite chosen = invitePortraits[Random.Range(0, invitePortraits.Count)];
                if (chosen != null)
                {
                    profileSpriteRenderer.sprite = chosen;
                    break;
                }
            }
        }

        ApplyProfileVisibility();
    }

    IEnumerator Start()
    {
        ApplyColor(instant: true);
        yield return null;
        hasSpawned = true;
        ApplyProfileVisibility();
    }

    public void setType(bool type)
    {
        approved = type;
        ApplyColor();
    }

    public void toggleVisible()
    {
        invitationTypeVisible = !invitationTypeVisible;
        ApplyProfileVisibility();
        ApplyColor();
    }

    private void ApplyProfileVisibility()
    {
        if (profileVisual != null && profileVisual != gameObject)
        {
            profileVisual.SetActive(invitationTypeVisible);
        }
    }

    private void ApplyColor(bool instant = false)
    {
        if (targetSpriteRenderer == null)
            return;

        Sprite spriteToApply = !invitationTypeVisible
            ? inviteFront
            : (approved ? inviteAccept : inviteReject);

        bool spriteChanged = spriteToApply != null && spriteToApply != targetSpriteRenderer.sprite;
        bool visibilityChanged = profileVisual != null && profileVisual != gameObject && profileVisual.activeSelf != invitationTypeVisible;

        if (!spriteChanged && !visibilityChanged)
        {
            ApplyProfileVisibility();
            return;
        }

        if (instant || !hasSpawned || flipHalfDuration <= 0f || !isActiveAndEnabled)
        {
            if (spriteToApply != null)
                targetSpriteRenderer.sprite = spriteToApply;

            ApplyProfileVisibility();
            return;
        }

        if (flipRoutine != null)
            StopCoroutine(flipRoutine);

        flipRoutine = StartCoroutine(FlipToSprite(spriteToApply));
    }

    private IEnumerator FlipToSprite(Sprite nextSprite)
    {
        Vector3 scale = visualTransform.localScale;
        float startX = scale.x;
        float targetX = startX < 0f ? -Mathf.Abs(startX) : Mathf.Abs(startX);
        if (Mathf.Approximately(targetX, 0f))
            targetX = 1f;

        float elapsed = 0f;
        while (elapsed < flipHalfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flipHalfDuration);
            scale.x = Mathf.Lerp(startX, 0f, t);
            visualTransform.localScale = scale;
            yield return null;
        }

        scale.x = 0f;
        visualTransform.localScale = scale;

        if (nextSprite != null)
            targetSpriteRenderer.sprite = nextSprite;

        ApplyProfileVisibility();

        elapsed = 0f;
        while (elapsed < flipHalfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flipHalfDuration);
            scale.x = Mathf.Lerp(0f, targetX, t);
            visualTransform.localScale = scale;
            yield return null;
        }

        scale.x = targetX;
        visualTransform.localScale = scale;
        flipRoutine = null;
        ApplyProfileVisibility();
    }
}