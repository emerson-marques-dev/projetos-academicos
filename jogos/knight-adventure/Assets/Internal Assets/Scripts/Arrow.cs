using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))] // exige o componente Rigidbody2D para a física da flecha
public class Arrow : MonoBehaviour
{
    // declaramos as variáveis
    private Rigidbody2D rb; // Rigidbody2D do objeto
    [SerializeField] private float speed = 10f; // velocidade da flecha

    // método executado no início do script
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();  // inicializa o Rigidbody2D do objeto
        rb.linearVelocity = transform.right * speed; // aplica impulso e direção à flecha via Rigidbody
        Destroy(gameObject, 5f); // destrói a flecha após 5 segundos
    }

    // método executado ao colidir com o collider de outro objeto
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Enemy")) // se o collider do objeto atingido tiver a tag Player ou Enemy
        { 
            collision.GetComponent<Health>().TakeDamage(1); // acessa o componente Health do objeto atingido e aplica 1 de dano
            Destroy(gameObject); // destrói a flecha
        }
    }
}
