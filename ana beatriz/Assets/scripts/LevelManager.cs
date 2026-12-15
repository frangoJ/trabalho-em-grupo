using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Configuração da Fase")]
    [SerializeField] private string nomeProximaFase = "Fase2";

    [Header("Referências da Fase")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform pontoInicialFase;

    [Header("Canais de Evento (Opcional)")]
    [SerializeField] private IntEventChannelSO onMoedasMudaram;
    [SerializeField] private IntEventChannelSO onVitoria;

    private int pontosAtuais = 0;
    private int totalPontosFase = 0;
    private Vector3 posicaoCheckpointAtual;
    private bool temCheckpointAtivo = false;
    private List<string> moedasColetadasIDs = new List<string>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        InicializarFase();
    }

    private void InicializarFase()
    {
        string cenaAtual = SceneManager.GetActiveScene().name;

        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
        }

        if (pontoInicialFase != null)
        {
            posicaoCheckpointAtual = pontoInicialFase.position;
        }
        else if (playerTransform != null)
        {
            posicaoCheckpointAtual = playerTransform.position;
        }

        // Soma o total de PONTOS da fase (1 por moeda pequena + 3 por moeda grande)
        MoedaController[] todasMoedas = FindObjectsByType<MoedaController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        totalPontosFase = 0;
        foreach (MoedaController moeda in todasMoedas)
        {
            totalPontosFase += moeda.GetValorPontos();
        }

        // Busca o estado vindo do GameManager (Novo Jogo, Carregar Slot ou Próxima Fase)
        SaveSystem.SaveData dadosCarregados = null;
        if (GameManager.Instance != null && GameManager.Instance.EstadoParaCarregar != null)
        {
            dadosCarregados = GameManager.Instance.EstadoParaCarregar;
        }
        else if (SaveSystem.Instance != null && SaveSystem.Instance.HasSaveFile(0))
        {
            if (SaveSystem.Instance.LoadDataInFile(0))
            {
                SaveSystem.SaveData candidato = SaveSystem.Instance.GetSaveData(0);
                if (candidato != null && candidato.sceneName == cenaAtual)
                {
                    dadosCarregados = candidato;
                }
            }
        }

        if (dadosCarregados != null && dadosCarregados.sceneName == cenaAtual)
        {
            AplicarSaveNaFase(dadosCarregados, todasMoedas);
        }
        else
        {
            pontosAtuais = 0;
            moedasColetadasIDs.Clear();
            temCheckpointAtivo = false;
            TeleportarPlayer(posicaoCheckpointAtual);
        }

        NotificarPontuacao();
    }

    private void AplicarSaveNaFase(SaveSystem.SaveData dados, MoedaController[] todasMoedas)
    {
        moedasColetadasIDs = dados.collectedCoinIDs != null
            ? new List<string>(dados.collectedCoinIDs)
            : new List<string>();

        pontosAtuais = 0;

        foreach (MoedaController moeda in todasMoedas)
        {
            if (moedasColetadasIDs.Contains(moeda.moedaID))
            {
                pontosAtuais += moeda.GetValorPontos();
                moeda.gameObject.SetActive(false);
            }
        }

        if (pontosAtuais == 0 && dados.coinsAtCheckpoint > 0)
        {
            pontosAtuais = dados.coinsAtCheckpoint;
        }

        if (dados.hasCheckpoint)
        {
            posicaoCheckpointAtual = dados.checkpointPos;
            temCheckpointAtivo = true;
            TeleportarPlayer(posicaoCheckpointAtual);
        }
        else
        {
            temCheckpointAtivo = false;
            TeleportarPlayer(posicaoCheckpointAtual);
        }
    }

    private void TeleportarPlayer(Vector3 destino)
    {
        if (playerTransform == null) return;

        CharacterController cc = playerTransform.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        playerTransform.position = destino;

        if (cc != null) cc.enabled = true;
    }

    public void ColetarMoeda(string moedaID, int valorPontos)
    {
        if (!string.IsNullOrEmpty(moedaID) && moedasColetadasIDs.Contains(moedaID))
            return;

        if (!string.IsNullOrEmpty(moedaID))
        {
            moedasColetadasIDs.Add(moedaID);
        }

        pontosAtuais += valorPontos;
        NotificarPontuacao();
    }

    // Chamado pelo GatilhoZona ao passar pelo Checkpoint na metade da fase (Autosave no Slot 0)
    public void AtivarCheckpoint(Vector3 novaPosicao)
    {
        posicaoCheckpointAtual = novaPosicao;
        temCheckpointAtivo = true;

        if (SaveSystem.Instance != null)
        {
            SaveSystem.Instance.SetStageProgress(
                SceneManager.GetActiveScene().name,
                true,
                posicaoCheckpointAtual,
                pontosAtuais,
                moedasColetadasIDs,
                0
            );
            SaveSystem.Instance.SaveDataInFile(0);
        }
    }

    // Chamado pelo GatilhoZona ao chegar no objetivo final da fase
    public void AtivarVitoria()
    {
        if (onVitoria != null)
        {
            onVitoria.RaiseEvent(pontosAtuais);
        }

        HUDAndPauseUI hud = FindAnyObjectByType<HUDAndPauseUI>();
        if (hud != null)
        {
            hud.MostrarVitoria();
        }
    }

    // Chamado pelo botão "Salvar Jogo" no menu de Pause (Salva no Slot 1 e sincroniza Slot 0)
    public void SalvarNoSlot1()
    {
        if (SaveSystem.Instance == null) return;

        Vector3 posParaSalvar = temCheckpointAtivo
            ? posicaoCheckpointAtual
            : (playerTransform != null ? playerTransform.position : Vector3.zero);

        SaveSystem.Instance.SetStageProgress(
            SceneManager.GetActiveScene().name,
            temCheckpointAtivo,
            posParaSalvar,
            pontosAtuais,
            moedasColetadasIDs,
            1
        );
        SaveSystem.Instance.SaveManualSlot1();
    }

    public void IrParaProximaFase()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null && !string.IsNullOrEmpty(nomeProximaFase))
        {
            GameManager.Instance.AvancarProximaFase(nomeProximaFase);
        }
        else if (!string.IsNullOrEmpty(nomeProximaFase))
        {
            SceneManager.LoadScene(nomeProximaFase);
        }
    }

    private void NotificarPontuacao()
    {
        if (onMoedasMudaram != null)
        {
            onMoedasMudaram.RaiseEvent(pontosAtuais);
        }

        HUDAndPauseUI hud = FindAnyObjectByType<HUDAndPauseUI>();
        if (hud != null)
        {
            hud.AtualizarContagemVisual(pontosAtuais);
        }
    }

    public int GetMoedasAtuais() => pontosAtuais;
    public int GetTotalMoedasFase() => totalPontosFase;
}