using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    // declaramos as variáveis
    GameProgress GameProgress; // obtém o progresso do jogo

    [SerializeField] private Text scoreText; // texto da pontuação
    [SerializeField] private GameObject dialogPanel; // painel de diálogo
    [SerializeField] private GameObject levelWin; // painel de conclusão de nível
    [SerializeField] private Text timerText; // texto do temporizador

    private LevelTimer LevelTimer; // script do temporizador
    private int scoreCount = 0; // quantidade de pontos
    static public bool play = true; // o jogo foi iniciado?

    // método chamado na criação da instância do objeto, mesmo se ele ainda não estiver ativo na cena
    private void Awake()
    {
        GameProgress = GetComponent<GameProgress>(); // inicializa o progresso do jogo
    }

    // método executado no início do script
    private void Start()
    {
        Time.timeScale = 1; // o tempo do jogo está correndo

        LevelTimer = GetComponent<LevelTimer>(); // inicializa o temporizador

        if (SceneManager.GetActiveScene().buildIndex == 1) // se o primeiro nível estiver ativo
        {
            play = false; // o jogo não está iniciado
        }
        scoreCount = GameProgress.LoadInfo(); // carrega a quantidade de pontos do salvamento
    }

    // método de conclusão do nível
    public void LevelWin() 
    {
        Time.timeScale = 0; // o tempo do jogo está pausado
        levelWin.SetActive(true); // painel de conclusão do nível ativo

        float gameTime = Mathf.Ceil(LevelTimer.StopTimer()); // para o temporizador
        timerText.text = "Tempo: "  + gameTime.ToString(); // mostra o tempo no painel

        GameProgress.SaveInfo(scoreCount); // salva os pontos
    }

    // método para ir para o próximo nível
    public void NextLevel()
    {
        int nextLevel = SceneManager.GetActiveScene().buildIndex + 1; // próximo nível = nível atual + 1

        if (nextLevel < SceneManager.sceneCountInBuildSettings) // se o próximo nível for menor que a quantidade total de níveis
        {
            SceneManager.LoadScene(nextLevel); // vai para o próximo nível
        }
        else // caso contrário
        {
            Time.timeScale = 0f; // o tempo do jogo é pausado
        }

    }

    // método para iniciar o jogo inteiro
    public void StartPlay()
    {
        play =true; // nível iniciado
        scoreCount = 0; // quantidade de pontos = 0
        GameProgress.SaveInfo(scoreCount); // salva a quantidade de pontos
        dialogPanel.SetActive(false); // painel de diálogo desativado
    }

    // método para ir para uma cena específica
    public void SetGameScene(int sceneNumber) // índice da cena para a transição
    {
        SceneManager.LoadScene(sceneNumber); // vai para o nível indicado
    }

    // método para adicionar pontos
    public void ScoreUp(int score) // recebe a quantidade de pontos
    {
        scoreCount += score; // pontos atuais + pontos recebidos
        scoreText.text = scoreCount.ToString(); // mostra na interface

    }

    // método para sair do jogo
    public void ExitGame()
    {
        Application.Quit(); // sai do jogo
    }
}
