using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseFly : MonoBehaviour
{

    private Rigidbody2D rb2D;

    private Vector2 destination = new Vector2(5f, -6.14f);
    private float duration = .5f;
    private float rps = 1f * 360f;

    void Awake() {
        this.rb2D = this.GetComponent<Rigidbody2D>();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float dist = Vector2.Distance(this.rb2D.position, this.destination);
        if (dist  > 0.5f) {
            Vector2 dir = this.destination - this.rb2D.position;
            float stepDist = Time.fixedDeltaTime / this.duration * dist;
            this.rb2D.MovePosition(this.rb2D.position + dir.normalized * stepDist);
            this.rb2D.MoveRotation(this.rb2D.rotation + this.rps * Time.fixedDeltaTime);
        } else {
            this.rb2D.MoveRotation(0f);
        }
    }
}
