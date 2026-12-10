using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathZone : MonoBehaviour
{
    // método executado ao colidir com o collider de outro objeto
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))  // se o collider do objeto atingido tiver a tag Player
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // recarrega a cena atual
        }
    }
}
