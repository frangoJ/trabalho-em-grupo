using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuInicialUI : MonoBehaviour
{
    [Header("Nomes das Cenas")]
    [SerializeField] private string nomeCenaFase1 = "Fase1";

    [Header("Referências Opcionais da UI")]
    [SerializeField] private Button botaoContinuar;
    [SerializeField] private TextMeshProUGUI textoAviso;

    private void Start()
    {
        Time.timeScale = 1f;

        if (textoAviso != null)
        {
            textoAviso.gameObject.SetActive(false);
        }

        // Verifica se existe um jogo salvo válido (com pelo menos 1 moeda)
        bool temSaveValido = PlayerPrefs.HasKey("MoedasSalvas") && PlayerPrefs.GetInt("MoedasSalvas", 0) > 0;

        if (botaoContinuar != null)
        {
            botaoContinuar.interactable = temSaveValido;
        }
    }

    // Conecte ao botão "Novo Jogo" / "Jogar"
    public void BotaoNovoJogo()
    {
        PlayerPrefs.SetInt("CarregarAoIniciar", 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene(nomeCenaFase1);
    }

    // Conecte ao botão "Carregar Jogo" / "Continuar"
    public void BotaoCarregarJogo()
    {
        int moedasSalvas = PlayerPrefs.GetInt("MoedasSalvas", 0);

        if (moedasSalvas <= 0)
        {
            Debug.LogWarning("[MENU] Nenhum save válido encontrado (0 moedas).");
            if (textoAviso != null)
            {
                textoAviso.text = "Nenhum jogo salvo encontrado!";
                textoAviso.gameObject.SetActive(true);
            }
            return;
        }

        string cenaSalva = PlayerPrefs.GetString("CenaSalva", nomeCenaFase1);
        if (string.IsNullOrEmpty(cenaSalva) || cenaSalva == "SampleScene")
        {
            cenaSalva = nomeCenaFase1;
        }

        PlayerPrefs.SetInt("CarregarAoIniciar", 1);
        PlayerPrefs.Save();

        Debug.Log($"[MENU] Carregando cena '{cenaSalva}' com {moedasSalvas} moedas...");
        SceneManager.LoadScene(cenaSalva);
    }

    // Conecte ao botão "Sair"
    public void BotaoSair()
    {
        Application.Quit();
    }
}