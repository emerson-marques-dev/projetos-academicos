using UnityEngine;

public class StayInPlatform : MonoBehaviour
{
    // declaramos as variáveis
    private GameObject target = null; // objeto alvo
    private Vector3 offset; // deslocamento

    // método executado no início do script
    void Start()
    {
        target = null; // alvo vazio
    }

    // método executado enquanto o objeto estiver na área de colisão
    private void OnCollisionStay2D(Collision2D collision)
    {
        target = collision.gameObject; // o alvo é o objeto da colisão
        offset = target.transform.position - transform.position; // deslocamento = posição do alvo - posição do objeto
    }

    // método executado ao sair do collider do outro objeto
    private void OnCollisionExit2D(Collision2D collision)
    {
        target = null; // alvo vazio
    }

    // método chamado após todas as chamadas de Update
    void LateUpdate()
    {
        if (target != null) // se o alvo não estiver vazio
        {
            target.transform.position = transform.position + offset; // posição do alvo = posição do objeto + deslocamento
        }
    }
}
