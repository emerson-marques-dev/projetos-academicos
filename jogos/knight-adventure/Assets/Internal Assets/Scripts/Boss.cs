using UnityEngine;

public class Boss : MonoBehaviour
{
    // declaramos as variáveis
    public Health Health; // componente de vida do inimigo
    private Animator anim; // componente Animator do objeto
    private bool isAttack = true; // variável booleana para verificar se pode atacar
    private float cTime = 0; // tempo até o disparo

    [SerializeField] private GameObject Arrow; // objeto da flecha
    [SerializeField] private Transform startPos;  // ponto de spawn da flecha

    // método executado no início do script
    private void Start()
    {
        anim = GetComponent<Animator>(); // inicializa o componente Animator do objeto
    }

    // método de tiro
    public void Shoot()
    {
        Instantiate(Arrow, startPos.position, startPos.rotation); // gera a flecha na posição do ponto de spawn
    }

    // método executado a cada quadro
    private void Update()
    {
        if (isAttack) // verifica a condição de ataque
        {
            cTime += Time.deltaTime; // adiciona o tempo decorrido
            if (cTime >= 4) // se cTime for maior ou igual a 4 segundos
            {
                anim.SetTrigger("Attack"); // chama a animação de ataque no Animator
                cTime = 0; // zera o contador de tempo
                // o método Shoot é chamado pelo Animator do objeto
            }
        }
    }
}
