using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class HUDAndPauseUI : MonoBehaviour
{
    [Header("Painéis de UI")]
    public GameObject painelPause;
    public GameObject painelVitoria;

    [Header("Referências da UI")]
    public TextMeshProUGUI textoMoedas;
    public TextMeshProUGUI textoAvisoSave;

    [Header("Canal de Evento (Opcional)")]
    [SerializeField] private IntEventChannelSO onMoedasMudaram;

    private bool estaPausado = false;

    private void OnEnable()
    {
        if (onMoedasMudaram != null)
        {
            onMoedasMudaram.OnEventRaised += AtualizarContagemVisual;
        }
    }

    private void OnDisable()
    {
        if (onMoedasMudaram != null)
        {
            onMoedasMudaram.OnEventRaised -= AtualizarContagemVisual;
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;
        estaPausado = false;

        if (painelPause != null) painelPause.SetActive(false);
        if (painelVitoria != null) painelVitoria.SetActive(false);
        if (textoAvisoSave != null) textoAvisoSave.gameObject.SetActive(false);

        AtualizarContagemVisual();
    }

    private void Update()
    {
        // Lê o ESC direto pelo teclado (não conecte também no PlayerInput para não abrir e fechar no mesmo frame!)
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (painelVitoria == null || !painelVitoria.activeSelf)
            {
                AlternarPause();
            }
        }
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
        if (painelPause != null) painelPause.SetActive(false);
        Time.timeScale = 1f;
    }

    public void BotaoSalvarJogo()
    {
        if (LevelManager.Instance == null)
        {
            Debug.LogWarning("[SAVE] LevelManager não encontrado na cena!");
            return;
        }

        if (LevelManager.Instance.GetMoedasAtuais() <= 0)
        {
            MostrarAviso("Colete pelo menos 1 moeda para salvar!");
            return;
        }

        LevelManager.Instance.SalvarNoSlot1();
        MostrarAviso("Jogo salvo com sucesso!");
    }

    public void BotaoVoltarAoMenu(string nomeCenaMenu)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaMenu);
    }

    public void BotaoProximaFase()
    {
        Time.timeScale = 1f;
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.IrParaProximaFase();
        }
    }

    public void AtualizarContagemVisual(int pontosRecebidos = -1)
    {
        if (textoMoedas == null) return;

        if (LevelManager.Instance != null)
        {
            int atuais = pontosRecebidos >= 0 ? pontosRecebidos : LevelManager.Instance.GetMoedasAtuais();
            int total = LevelManager.Instance.GetTotalMoedasFase();
            textoMoedas.text = total > 0 ? $"Pontos: {atuais} / {total}" : $"Pontos: {atuais}";
        }
        else if (pontosRecebidos >= 0)
        {
            textoMoedas.text = $"Pontos: {pontosRecebidos}";
        }
    }

    public void MostrarVitoria()
    {
        if (painelVitoria != null)
        {
            painelVitoria.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    private void MostrarAviso(string mensagem)
    {
        if (textoAvisoSave != null)
        {
            textoAvisoSave.text = mensagem;
            textoAvisoSave.gameObject.SetActive(true);
        }
    }
}