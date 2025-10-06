// GameController.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public int metaDeMoedas = 35;
    public float tempoDeJogo = 60f;
    public Text timerText;
    public Text winText;
    public Text instructionText;
    public GameObject playerObject;

    private float tempoRestante;
    private bool jogoIniciado = false;
    private PlayerController playerControllerScript;

    void Start()
    {
        jogoIniciado = false;
        Time.timeScale = 0;
        playerControllerScript = playerObject.GetComponent<PlayerController>();
        playerControllerScript.enabled = false;
        winText.text = "";
        instructionText.gameObject.SetActive(true);
        instructionText.text = "Colete " + metaDeMoedas + " moedas antes que o tempo acabe!\n\nPressione ESPAÇO para iniciar";
        AtualizarTimer(tempoDeJogo);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if (!jogoIniciado && Input.GetKeyDown(KeyCode.Space))
        {
            IniciarJogo();
        }

        if (!jogoIniciado) return;

        int pontuacaoAtual = playerControllerScript.GetScore();

        if (pontuacaoAtual >= metaDeMoedas)
        {
            EncerrarJogo(true);
            return;
        }

        if (tempoRestante > 0)
        {
            tempoRestante -= Time.deltaTime;
            AtualizarTimer(tempoRestante);
        }
        else
        {
            EncerrarJogo(false);
        }
    }

    void IniciarJogo()
    {
        jogoIniciado = true;
        tempoRestante = tempoDeJogo;
        Time.timeScale = 1;
        playerControllerScript.enabled = true;
        instructionText.gameObject.SetActive(false);
    }

    
    void EncerrarJogo(bool venceu)
    {
        jogoIniciado = false;
        Time.timeScale = 0;
        playerControllerScript.enabled = false;

        int pontuacaoFinal = playerControllerScript.GetScore();

        if (venceu)
        {
            winText.text = "Você Venceu!";
        }
        else
        {
            winText.text = "Fim de Jogo";
        }

        winText.text += "\nMoedas: " + pontuacaoFinal;

        
        winText.text += "\n\nPressione R para reiniciar";
    }

    void AtualizarTimer(float tempo)
    {
        tempo = Mathf.Max(0, tempo);
        float minutos = Mathf.FloorToInt(tempo / 60);
        float segundos = Mathf.FloorToInt(tempo % 60);
        timerText.text = string.Format("Tempo: {0:00}:{1:00}", minutos, segundos);
    }
}