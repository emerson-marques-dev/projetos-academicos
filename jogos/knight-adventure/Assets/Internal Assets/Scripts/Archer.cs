using UnityEngine;

public class Archer : MonoBehaviour
{
    // declaramos as variáveis
    private Animator anim; // componente Animator do objeto
    private bool isAttack = true; // variável booleana para verificar se pode atirar
    public bool isArcher; // variável booleana (se o script não estiver no Archer, mas em outro objeto)
    private float cTime = 0; // tempo até o disparo

    [SerializeField] private GameObject Arrow; // objeto da flecha
    [SerializeField] private Transform startPos; // ponto de spawn da flecha

    // método executado no início do script
    private void Start()
    {
        anim = GetComponent<Animator>(); // inicializa o componente Animator do objeto
    }

    // método de tiro
    public void Shoot()
    {
        Instantiate(Arrow,startPos.position, Quaternion.identity,transform); // gera a flecha na posição da ponto de spawn
    }

    // método executado a cada quadro
    private void Update()
    {
        if (isAttack && isArcher) // verifica a condição de ataque e se este objeto é o Archer
        {
            cTime += Time.deltaTime; // adiciona o tempo decorrido
            if (cTime >= 2) // se cTime for maior ou igual a 2 segundos
            {
                anim.SetTrigger("Attack"); // chama a animação de ataque no Animator
                cTime = 0; // zera o contador de tempo
                // o método Shoot é chamado pelo Animator do objeto
            }
        }
    }
}
