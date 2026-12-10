using UnityEngine;

public class Laser : MonoBehaviour
{
    // método executado ao colidir com o collider de outro objeto
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // se o collider do objeto atingido tiver a tag Player
        {
            collision.GetComponent<Health>().TakeDamage(1); // acessa o componente Health do objeto atingido e aplica 1 de dano
        }
    }

    // método de destruição do objeto
    public void DestroyLaser()
    {
        Destroy(gameObject); // destrói o laser (chamado pelo Animator)
    }
}
