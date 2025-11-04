using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallHit : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.name);
        if(collision.gameObject.CompareTag("Brick"))
        {
            GameManager.Instance.addScore();
            Debug.Log("Add 1 Score");
        }
    }
}
