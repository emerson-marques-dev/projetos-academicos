using UnityEngine;
using UnityEngine.UI;

public class EGE_test : MonoBehaviour
{
    // declaramos as variáveis
    public InputField _inputField1; // campo de entrada da tarefa 1
    public InputField _inputField2; // campo de entrada da tarefa 2
    public InputField _inputField3; // campo de entrada da tarefa 3

    public GameObject PanelWin; // painel de vitória
    public GameObject PanelLose; // painel de derrota

    private bool Que1; // variável booleana da tarefa 1
    private bool Que2; // variável booleana da tarefa 2
    private bool Que3; // variável booleana da tarefa 3

    private float result1; // resultado da tarefa 1
    private float result2; // resultado da tarefa 2
    private float result3; // resultado da tarefa 3

    // método executado no início do script
    public void Start()
    {
        PanelWin.SetActive(false); // painel de vitória desativado
        PanelLose.SetActive(false); // painel de derrota desativado
        Que1 = false; // primeira tarefa marcada como incorreta
        Que2 = false; // segunda tarefa marcada como incorreta
        Que3 = false; // terceira tarefa marcada como incorreta
        Time.timeScale = 0f; // o tempo do jogo está pausado

        result1 = 0; // resultado da primeira tarefa é 0
        result2 = 0; // resultado da segunda tarefa é 0
        result3 = 0; // resultado da terceira tarefa é 0

        _inputField1.text = "0"; // o campo de entrada da primeira tarefa começa com 0
        _inputField2.text = "0"; // o campo de entrada da segunda tarefa começa com 0
        _inputField3.text = "0"; // o campo de entrada da terceira tarefa começa com 0
    }

    // método executado ao clicar no botão Concluir
    public void OnClick()
    {
            result1 = float.Parse(_inputField1.text); // resultado 1 é igual ao valor digitado no campo 1
            result2 = float.Parse(_inputField2.text); // resultado 2 é igual ao valor digitado no campo 2
            result3 = float.Parse(_inputField3.text); // resultado 3 é igual ao valor digitado no campo 3

        if (result1 == 0.25) // se o resultado 1 for 0.25
        {
            Que1 = true; // primeira tarefa foi concluída corretamente
        }
        if (result2 == 15) // se o resultado 2 for 15
        {
            Que2 = true; // segunda tarefa foi concluída corretamente
        }
        if (result3 == 4) // se o resultado 3 for 4
        {
            Que3 = true; // terceira tarefa foi concluída corretamente
        }

        if (Que1 && Que2 && Que3 == true) // se todas as tarefas estiverem corretas
        {
            PanelWin.SetActive(true); // painel de vitória ativo
        }
        else // caso contrário
        {
            PanelLose.SetActive(true); // painel de derrota ativo
        }
    }

    // método executado ao fechar qualquer painel do jogo
    public void TimeGame()
    {
        Time.timeScale = 1f; // o tempo é restaurado
    }
}
