using UnityEngine;

public class PlatformMovement : MonoBehaviour
{
    [SerializeField] float speed = 8f;

    void Update()
    {
        float input = Input.GetAxisRaw("Horizontal");
        transform.Translate(Vector2.right * input * speed * Time.deltaTime);

        Vector3 vp = Camera.main.WorldToViewportPoint(transform.position);
        if (vp.x < 0f) vp.x = 1f;
        else if (vp.x > 1f) vp.x = 0f;
        transform.position = Camera.main.ViewportToWorldPoint(vp);
    }
}
