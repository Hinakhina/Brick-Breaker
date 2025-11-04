using UnityEngine;

public class BrickGenerator : MonoBehaviour
{
    [Header("Grid Settings")]
    public int rows = 3;
    public int cols = 8;
    public float startY = 3.2f;
    public float startX = -6.0f;
    public float xSpacing = 1.6f;
    public float ySpacing = 0.6f;

    [Header("Prefab")]
    public GameObject brickPrefab;
    public int totalBrick = 0;

    private void Start()
    {
        BuildLevel();
    }
    public void BuildLevel()
    {
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                totalBrick++;
                Vector3 pos = new Vector3(startX + c * xSpacing, startY - r * ySpacing, 0f);
                Instantiate(brickPrefab, pos, Quaternion.identity, transform);
            }
        }
        //GameManager.Instance.SetTotalScore(totalBrick);
    }

    void TrySetTotalScore()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetTotalScore(totalBrick);
        }
    }

}
