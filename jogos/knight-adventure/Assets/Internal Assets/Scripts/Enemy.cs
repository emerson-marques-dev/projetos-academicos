using UnityEngine;

public class Enemy : MonoBehaviour
{
    // declaramos as variáveis
    public Health Health; // componente de vida do inimigo
    private Animator anim; // componente Animator do objeto
    private bool isAttack; // variável booleana para verificar se pode atacar
    public bool isSceleton; // variável booleana (se o script não estiver no Skeleton, mas em outro objeto)
    private float cTime = 0; // tempo até o golpe acontecer
    private Transform player; // objeto do jogador

    // método executado no início do script
    private void Start()
    {
        anim = GetComponentInChildren<Animator>(); // inicializa o componente Animator do objeto
        player = FindObjectOfType<PlayerController>().transform;  // encontra o jogador na cena do jogo
    }

    // método executado ao colidir com o collider de outro objeto
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (Vector2.Distance(player.position, transform.position) < 1.2f && collision.CompareTag("Weapon")) // se o jogador estiver perto e o collider do objeto atingido tiver a tag Weapon
        {
            Health.TakeDamage(1); // aplica dano
        }

        if (collision.CompareTag("Player")) // se o collider do objeto atingido tiver a tag Player
        {
            isAttack = true; // pode atacar
        }
    }

    // método executado ao sair do collider do outro objeto
    private void OnTriggerExit2D(Collider2D collision)
    {
        isAttack = false; // não pode atacar
    }

    // método executado a cada quadro
    private void Update()
    {
        if (isAttack && isSceleton) // verifica a condição de ataque e se este objeto é o Skeleton
        {
            cTime += Time.deltaTime; // adiciona o tempo decorrido
            if (cTime >= 1) // se cTime for maior ou igual a 1 segundo
            {
                anim.SetTrigger("EnemyAttack");  // chama a animação de ataque no Animator
                cTime = 0; // zera o contador de tempo
            }
        }
    }
}
