using UnityEngine;

public class LevelTimer : MonoBehaviour
{
    // declaramos as variáveis
    private float timerTime = 0; // tempo do temporizador

    // método executado no início do script
    void Start()
    {
        timerTime = 0; // tempo do temporizador = 0
    }

    // método para parar o temporizador
    public float StopTimer()
    {
        return timerTime; // retorna o tempo do temporizador
    }

    // método executado a cada quadro
    void Update()
    {
        if (UiManager.play) // se o nível estiver iniciado
        {
            timerTime += Time.deltaTime; // soma tempo a cada quadro
        }
    }
}
