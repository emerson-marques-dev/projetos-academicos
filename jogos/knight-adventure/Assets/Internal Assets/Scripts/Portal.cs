using UnityEngine;

public class Portal : MonoBehaviour
{
    // declaramos as variáveis
    private UiManager UiManager;  // componente de interface da UI do jogo

    // método executado no início do script
    private void Start()
    {
        UiManager = FindObjectOfType<UiManager>();  // encontra o componente UiManager na cena do jogo
    }

    // método executado ao colidir com o collider de outro objeto
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // se o collider do objeto atingido tiver a tag Player
        {
            UiManager.LevelWin(); // nível concluído
        }
    }
}
