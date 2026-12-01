using UnityEngine;

public class Invitation : MonoBehaviour
{
    [SerializeField] private GameObject invitationVisual;

    [Header("Invitation Types")]
    [SerializeField] public bool approved = false;
    private bool invitationTypeVisible = true;

    private Renderer targetRenderer;
    private SpriteRenderer targetSpriteRenderer;

    void Awake()
    {
        GameObject targetObject = invitationVisual != null ? invitationVisual : gameObject;
        targetRenderer = targetObject.GetComponent<Renderer>();
        targetSpriteRenderer = targetObject.GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        ApplyColor();
    }

    public void setType(bool type)
    {
        approved = type;
        ApplyColor();
    }

    public void toggleVisible()
    {
        invitationTypeVisible = !invitationTypeVisible;
        ApplyColor();
    }

    private void ApplyColor()
    {
        Color colorToApply;

        if (!invitationTypeVisible)
        {
            colorToApply = Color.white;
        }
        else
        {
            colorToApply = approved ? Color.green : Color.red;
        }

        if (targetSpriteRenderer != null)
        {
            targetSpriteRenderer.color = colorToApply;
        }
        else if (targetRenderer != null)
        {
            targetRenderer.material.color = colorToApply;
        }
    }
}