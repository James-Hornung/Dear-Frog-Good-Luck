using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChoppableObjectController : MonoBehaviour
{
    [SerializeField] private float minX; // local space for the start of the object
    [SerializeField] private float maxX; // local space for the end of the object

    [SerializeField] private Transform maskTransform;
    
    [SerializeField] private GameObject piecePrefab;

    private List<float> cuts;

    // Start is called before the first frame update
    void Start()
    {
        this.cuts = new List<float>();
        this.cuts.Add(this.minX);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void spawnCutPiece() {
        Transform piece = Instantiate(this.piecePrefab).GetComponent<Transform>();
        piece.position = Vector3.zero;
        int cutCount = this.cuts.Count;
        Vector2 cuts = new Vector2(this.cuts[cutCount - 2], this.cuts[cutCount - 1]);
        piece.SendMessage("positionMaskandFall", cuts);
    }

    public void cutAt(float percentageAcross) {
        float localCutPos = Mathf.Lerp(this.minX, this.maxX, percentageAcross);
        float diff = this.cuts[this.cuts.Count - 1] - localCutPos;
        this.maskTransform.localPosition -= new Vector3(0f, diff, 0f);
        this.cuts.Add(localCutPos);
        this.spawnCutPiece();
    }
}
