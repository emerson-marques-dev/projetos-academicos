using UnityEngine;

public class Coin : MonoBehaviour
{
    // declaramos as variáveis
    private UiManager UiManager; // componente de interface da UI do jogo
    public AudioSource sound; // som da moeda

    // método executado no início do script
    private void Start()
    {
        UiManager = FindObjectOfType<UiManager>(); // encontra o componente UiManager na cena do jogo
    }

    // método executado ao colidir com o collider de outro objeto
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // se o collider do objeto atingido tiver a tag Player
        {
            UiManager.ScoreUp(10); // adiciona 10 pontos
            sound.Play(); // reproduz o som da moeda
            Destroy(gameObject); // destrói a moeda
        }
    }
}
