using System.IO;
using UnityEngine;

public class GameProgress : MonoBehaviour
{
    // declaramos as variáveis
    private string path; // caminho do arquivo de salvamento
    SaveData saveData; // dados de salvamento do jogo

    // método executado no início do script
    void Start()
    {
        path = Application.dataPath + "/gameStat.json"; // define o caminho do salvamento
        if (!File.Exists(path)) File.Create(path).Close(); // se não houver salvamento nesse caminho, cria o arquivo
        saveData = new SaveData(); // inicializa os dados de salvamento
    }

    // método que retorna a quantidade de pontos do salvamento
    public int LoadInfo()
    {
        string json = File.ReadAllText(path); // lê o conteúdo do arquivo de salvamento

        if (!string.IsNullOrEmpty(json)) // se o conteúdo do salvamento não estiver vazio
        {
            saveData = JsonUtility.FromJson<SaveData>(json); // converte o JSON para saveData
        }
        else // caso contrário
        {
            saveData.GameScore = 0; // a pontuação é 0
        }

        return saveData.GameScore; // após os procedimentos, retorna a pontuação
    }

    // método de salvamento
    public void SaveInfo(int score) // recebe a quantidade de pontos
    {
        saveData.GameScore += score; // adiciona esses pontos

       string json = JsonUtility.ToJson(saveData); 
       File.WriteAllText(path, json); // grava no arquivo
    }
}
