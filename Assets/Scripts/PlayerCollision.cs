using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollision2D : MonoBehaviour
{
    // Note the "2D" in the function name and the parameter type
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the object we hit has the "Enemy" tag
        if (collision.gameObject.CompareTag("Enemy"))
        {
            RestartScene();
        }
    }

    void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}