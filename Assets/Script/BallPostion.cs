using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallPostion : MonoBehaviour
{
    public float minY = -5f;
    public float maxVelocity = 15f;

    Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if(transform.position.y < minY)
        {
            transform.position = Vector3.zero;
            rb.velocity = Vector3.zero;
            GameManager.Instance.lossLive();
        }
        if (rb.velocity.magnitude > maxVelocity)
        {
            rb.velocity = Vector3.ClampMagnitude(rb.velocity, maxVelocity);
        }
    }

}
