using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BoidsManager : MonoBehaviour
{
    [SerializeField] private GameObject boidsPrefab;
    [Header("Data Channel"), SerializeField] private BoidsDataSO boidsData = default;

    private void Awake()
    {
        for (int i = 0; i < boidsData.boidsCount; i++)
        {
            Vector2 randPos = new Vector2(Random.Range(-45f, 45f), Random.Range(-10f, 10f));
            Instantiate(boidsPrefab, randPos, Quaternion.identity);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(0);
        }
    }

    private void OnDrawGizmos()
    {
        //draw the boundry in the game
        if (!Application.isPlaying) return;

        DrawBoundary();
    }

    private void DrawBoundary()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector2(-50f, -50), new Vector2(50f, -50f));
        Gizmos.DrawLine(new Vector2(50f, -50), new Vector2(50f, 50f));
        Gizmos.DrawLine(new Vector2(50f, 50), new Vector2(-50f, 50f));
        Gizmos.DrawLine(new Vector2(-50f, 50), new Vector2(-50f, -50f));
    }
}