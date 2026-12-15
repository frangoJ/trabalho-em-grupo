using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuPrincipalController : MonoBehaviour
{
    [Header("Configuração das Cenas")]
    [SerializeField] private string nomeCenaFase1 = "Fase1"; // Coloque o nome exato da sua cena de jogo

    [Header("Opcional - Aviso na Tela")]
    [SerializeField] private TextMeshProUGUI textoAvisoMenu;

    private void Start()
    {
        Time.timeScale = 1f;
        if (textoAvisoMenu != null)
        {
            textoAvisoMenu.gameObject.SetActive(false);
        }
    }

    // Conecte ao botão "Novo Jogo" / "Jogar"
    public void BotaoNovoJogo()
    {
        PlayerPrefs.SetInt("CarregarAoIniciar", 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene(nomeCenaFase1);
    }

    // Conecte ao botão "Carregar Jogo" / "Continuar" no Menu Principal
    public void BotaoCarregarJogoDoMenu()
    {
        int moedasSalvas = PlayerPrefs.GetInt("MoedasSalvas", 0);

        if (moedasSalvas <= 0)
        {
            Debug.LogWarning("[MENU] Nenhum save válido encontrado para carregar!");
            if (textoAvisoMenu != null)
            {
                textoAvisoMenu.text = "Nenhum jogo salvo encontrado!";
                textoAvisoMenu.gameObject.SetActive(true);
            }
            return;
        }

        string cenaSalva = PlayerPrefs.GetString("CenaSalva", nomeCenaFase1);
        PlayerPrefs.SetInt("CarregarAoIniciar", 1);
        PlayerPrefs.Save();

        Debug.Log($"[MENU] Carregando cena '{cenaSalva}' com {moedasSalvas} moedas salvas...");
        SceneManager.LoadScene(cenaSalva);
    }

    // Conecte ao botão "Sair"
    public void BotaoSair()
    {
        Application.Quit();
    }
}