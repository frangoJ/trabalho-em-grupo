using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class HUDAndPauseUI : MonoBehaviour
{
    [Header("Painéis de UI")]
    public GameObject painelPause;
    public GameObject painelVitoria;

    [Header("Referências do Jogo")]
    public Transform jogador; // Arraste o HPCharacter aqui no Inspector
    public TextMeshProUGUI textoMoedas;
    public TextMeshProUGUI textoAvisoSave;

    private int moedasColetadas = 0;
    public int totalMoedasFase = 5;
    private bool estaPausado = false;

    void Start()
    {
        Time.timeScale = 1f;
        estaPausado = false;

        if (painelPause != null) painelPause.SetActive(false);
        if (painelVitoria != null) painelVitoria.SetActive(false);
        if (textoAvisoSave != null) textoAvisoSave.gameObject.SetActive(false);

        // Verifica se o jogador veio do Menu Principal clicando em "Carregar / Continuar"
        if (PlayerPrefs.GetInt("CarregarAoIniciar", 0) == 1)
        {
            PlayerPrefs.SetInt("CarregarAoIniciar", 0);
            PlayerPrefs.Save();
            AplicarDadosSalvos();
        }

        AtualizarTextoMoedas();
    }

    // Conecte à ação "Pause" no PlayerInput
    public void OnPause(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        AlternarPause();
    }

    public void AlternarPause()
    {
        estaPausado = !estaPausado;

        if (painelPause != null)
        {
            painelPause.SetActive(estaPausado);
        }

        if (textoAvisoSave != null)
        {
            textoAvisoSave.gameObject.SetActive(false);
        }

        Time.timeScale = estaPausado ? 0f : 1f;
    }

    public void BotaoContinuar()
    {
        estaPausado = false;

        if (painelPause != null)
        {
            painelPause.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    public void BotaoSalvarJogo()
    {
        if (moedasColetadas <= 0)
        {
            Debug.LogWarning("[SAVE] Bloqueado: você precisa ter pelo menos 1 moeda para salvar!");
            MostrarAviso("Colete pelo menos 1 moeda para salvar!");
            return;
        }

        PlayerPrefs.SetInt("MoedasSalvas", moedasColetadas);
        PlayerPrefs.SetString("CenaSalva", SceneManager.GetActiveScene().name);

        if (jogador != null)
        {
            PlayerPrefs.SetFloat("PosX", jogador.position.x);
            PlayerPrefs.SetFloat("PosY", jogador.position.y);
            PlayerPrefs.SetFloat("PosZ", jogador.position.z);
        }
        else
        {
            Debug.LogWarning("[SAVE] Aviso: o campo 'Jogador' está vazio no Inspector do HUDAndPauseUI, posição não foi salva.");
        }

        PlayerPrefs.Save();
        Debug.Log($"[SAVE] Jogo salvo com sucesso! Cena: {SceneManager.GetActiveScene().name} | Moedas: {moedasColetadas}");
        MostrarAviso("Jogo salvo com sucesso!");
    }

    public void BotaoCarregarJogo()
    {
        int moedasSalvas = PlayerPrefs.GetInt("MoedasSalvas", 0);
        if (moedasSalvas <= 0)
        {
            Debug.LogWarning("[LOAD] Nenhum jogo salvo encontrado.");
            MostrarAviso("Nenhum jogo salvo encontrado!");
            return;
        }

        AplicarDadosSalvos();
        BotaoContinuar();
    }

    private void AplicarDadosSalvos()
    {
        moedasColetadas = PlayerPrefs.GetInt("MoedasSalvas", 0);
        AtualizarTextoMoedas();

        if (jogador != null && PlayerPrefs.HasKey("PosX"))
        {
            Rigidbody rb = jogador.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            Vector3 posicaoSalva = new Vector3(
                PlayerPrefs.GetFloat("PosX"),
                PlayerPrefs.GetFloat("PosY"),
                PlayerPrefs.GetFloat("PosZ")
            );

            jogador.position = posicaoSalva;
            Debug.Log($"[LOAD] Posição restaurada para: {posicaoSalva} | Moedas: {moedasColetadas}");
        }
        else
        {
            Debug.LogWarning("[LOAD] Moedas carregadas, mas o campo 'Jogador' está vazio no Inspector!");
        }
    }

    public void BotaoVoltarAoMenu(string nomeCenaMenu)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaMenu);
    }

    public void AdicionarMoeda(int quantidade = 1)
    {
        moedasColetadas += quantidade;
        AtualizarTextoMoedas();

        if (moedasColetadas >= totalMoedasFase)
        {
            MostrarVitoria();
        }
    }

    private void AtualizarTextoMoedas()
    {
        if (textoMoedas != null)
        {
            textoMoedas.text = $"Moedas: {moedasColetadas} / {totalMoedasFase}";
        }
    }

    private void MostrarAviso(string mensagem)
    {
        if (textoAvisoSave != null)
        {
            textoAvisoSave.text = mensagem;
            textoAvisoSave.gameObject.SetActive(true);
        }
    }

    private void MostrarVitoria()
    {
        if (painelVitoria != null)
        {
            painelVitoria.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}