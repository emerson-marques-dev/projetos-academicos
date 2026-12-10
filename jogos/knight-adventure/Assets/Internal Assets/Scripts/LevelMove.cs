using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelMove : MonoBehaviour
{
    // declaramos as variáveis
    private float speed; // velocidade padrão de movimento do nível
    private float speed2; // velocidade de movimento do nível com chefe
    public bool isBossLevel; // este nível é com chefe?

    // método executado no início do script
    void Start()
    {
        speed = 0.1f * SceneManager.GetActiveScene().buildIndex; // velocidade padrão = 0.1 multiplicado pelo índice do nível atual
        speed2 = 0.1f * 1; // velocidade do nível com chefe = 0.1 multiplicado por 1
    }

    // método executado a cada quadro
    void Update()
    {
        if (UiManager.play) // se o nível estiver iniciado
        {
            if (isBossLevel) // se este for um nível com chefe
            {
                transform.Translate(0, -speed2 * Time.deltaTime, 0); // move o nível para baixo com a velocidade speed2
            }
            else // caso contrário
            {
                transform.Translate(0, -speed * Time.deltaTime, 0); // move o nível para baixo com a velocidade speed
            }
        }
    }
}
