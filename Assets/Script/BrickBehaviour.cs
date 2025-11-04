using UnityEngine;

public class BrickBehaviour : MonoBehaviour
{
    [SerializeField] int hitPoints = 2;
    SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
 

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ball"))
        {
            hitPoints--;

            if (hitPoints == 1)
                SetOpacity(0.5f);
            else if (hitPoints <= 0)
                Destroy(gameObject);
        }
    }

    void SetOpacity(float alpha)
    {
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
    }
}
