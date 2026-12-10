using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    // declaramos as variáveis
    [SerializeField] private float maxHP; // vida máxima
    [SerializeField] private Image hpLineImage; // barra de vida
    private float currentHP; // vida atual
    private bool isAlive; // estamos vivos?
    public bool isGG; // este é o herói principal?
    public bool isBoss; // este é o chefe?
    public AudioSource soundDamage; // som de dano
    public AudioSource soundEnemy; // som de morte do inimigo
    public GameObject WinPanel; // painel de vitória

    // método chamado na criação da instância do objeto, mesmo se ele ainda não estiver ativo na cena
    private void Awake()
    {
        currentHP = maxHP; // vida atual igual à vida máxima
        isAlive = true; // estamos vivos
    }

    // método de aplicação de dano
    public void TakeDamage(float damage) // recebe a quantidade de dano
    {
        currentHP -= damage; // subtrai o dano da vida atual
        if(isGG) // se este for o herói principal
        {
            soundDamage.Play(); // reproduz o som de dano
        } 
        CheckIsAlive(); // chama o método que verifica a vida restante
        HPLine(); // chama o método que atualiza a barra de vida
    }

    // método de verificação da vida
    private void CheckIsAlive()
    {
        isAlive = currentHP > 0 ? true : false; // estamos vivos se a vida atual for maior que 0
        if(isAlive == false) // se não estivermos vivos
        {
            Destroy(gameObject); // destrói o objeto
            soundEnemy.Play(); // reproduz o som de morte (apenas para inimigos)

            if(isGG == true) // se o jogador morreu
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // recarrega a cena atual
            }
            if(isBoss == true) // se o chefe morreu
            {
                WinPanel.SetActive(true); // ativa o painel de vitória
                Time.timeScale = 0; // pausa o tempo do jogo
            }
        }
    }

    // método de atualização da barra de vida
    private void HPLine()
    {
        hpLineImage.fillAmount = currentHP/maxHP; // preenchimento da barra = vida atual dividida pela vida máxima
    }
}
