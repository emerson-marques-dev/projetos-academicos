using UnityEngine;

public class Chest : MonoBehaviour
{
    // declaramos as variáveis
    public GameObject buttonWeapon; // botão para trocar de arma
    public Animator anim; // componente Animator do objeto
    public AudioSource sound; // som de abertura do baú
    public bool Opened; // variável booleana (aberto ou não)

    // método executado no início do script
    public void Start()
    {
        anim = GetComponent<Animator>(); // inicializa o componente Animator do objeto
    }

    // método executado ao colidir com o collider de outro objeto
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && Opened == false) // se o collider do objeto atingido tiver a tag Player e o baú ainda não tiver sido aberto
        {
            anim.SetBool("IsOpened", true); // chama a animação de abertura do baú no Animator
            buttonWeapon.SetActive(true); // ativa o botão para trocar de arma
            sound.Play(); // reproduz o som de abertura
            Opened = true; // baú aberto!
        }
    }
}
