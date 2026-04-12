using UnityEngine;
using UnityEngine.SceneManagement;

public class TowerEntrance : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && StatManager.keys >= 3) 
        {
            SceneManager.LoadScene("Scene 5");
        }
    }
}
