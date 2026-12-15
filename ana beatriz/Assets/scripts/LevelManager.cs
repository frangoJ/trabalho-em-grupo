using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Pontos da Fase")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform pontoInicial;
    [SerializeField] private Transform centroCheckpoint;
    [SerializeField] private string nomeProximaFase;

    [Header("Canais de Evento")]
    [SerializeField] private IntEventChannelSO onMoedasMudaram;
    [SerializeField] private VoidEventChannelSO onVitoria;

    private int moedasAtuais;
    private int totalMoedasFase;
    private List<string> idsColetadosAtuais = new List<string>();

    // Snapshot congelado no checkpoint
    private bool checkpointAtivado;
    private int moedasNoCheckpoint;
    private List<string> idsNoCheckpoint = new List<string>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // Garante que playerTransform seja SEMPRE uma instância viva na cena (nunca um Prefab do Project)
        if (playerTransform == null || !playerTransform.gameObject.scene.IsValid())
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform.root;
            }
            else
            {
                RoboMovimento3D robo = FindFirstObjectByType<RoboMovimento3D>();
                if (robo != null) playerTransform = robo.transform.root;
            }
        }

        MoedaController[] todasMoedas = FindObjectsByType<MoedaController>();
        foreach (var m in todasMoedas)
        {
            totalMoedasFase += m.GetValorPontos();
        }

        AplicarEstadoCarregado(todasMoedas);
    }

    private void AplicarEstadoCarregado(MoedaController[] todasMoedas)
    {
        var estado = GameManager.Instance != null ? GameManager.Instance.EstadoParaCarregar : null;
        string cenaAtual = SceneManager.GetActiveScene().name;

        if (estado != null && estado.sceneName == cenaAtual && (estado.hasCheckpoint || estado.coinsAtCheckpoint > 0))
        {
            if (estado.hasCheckpoint)
            {
                if (centroCheckpoint != null)
                {
                    StartCoroutine(TeletransportarComGarantia(centroCheckpoint.position, "Checkpoint"));
                }
                else
                {
                    Debug.LogWarning("[LOAD] Checkpoint estava ativo, mas 'Centro Checkpoint' está vazio no Inspector!");
                    if (pontoInicial != null) StartCoroutine(TeletransportarComGarantia(pontoInicial.position, "PontoInicial"));
                }
            }
            else if (pontoInicial != null)
            {
                StartCoroutine(TeletransportarComGarantia(pontoInicial.position, "PontoInicial"));
            }

            checkpointAtivado = estado.hasCheckpoint;
            moedasAtuais = estado.coinsAtCheckpoint;
            moedasNoCheckpoint = estado.coinsAtCheckpoint;
            idsColetadosAtuais = new List<string>(estado.collectedCoinIDs);
            idsNoCheckpoint = new List<string>(estado.collectedCoinIDs);

            foreach (var moeda in todasMoedas)
            {
                if (idsColetadosAtuais.Contains(moeda.moedaID))
                {
                    moeda.gameObject.SetActive(false);
                }
            }
        }
        else
        {
            if (pontoInicial != null)
            {
                StartCoroutine(TeletransportarComGarantia(pontoInicial.position, "PontoInicial"));
            }

            checkpointAtivado = false;
            moedasAtuais = 0;
            moedasNoCheckpoint = 0;
            idsColetadosAtuais.Clear();
            idsNoCheckpoint.Clear();
        }

        onMoedasMudaram?.RaiseEvent(moedasAtuais);

        HUDAndPauseUI hud = FindFirstObjectByType<HUDAndPauseUI>();
        if (hud != null)
        {
            hud.AtualizarContagemVisual(moedasAtuais);
        }
    }

    private IEnumerator TeletransportarComGarantia(Vector3 destino, string nomeDestino)
    {
        ExecutarTeletransporte(destino);

        // Aguarda o primeiro FixedUpdate e o fim do frame para vencer qualquer script ou animação de entrada
        yield return new WaitForFixedUpdate();
        ExecutarTeletransporte(destino);

        yield return null;
        ExecutarTeletransporte(destino);

        if (playerTransform != null)
        {
            Debug.Log($"[LOAD] Objeto '{playerTransform.name}' confirmado em {nomeDestino}: {playerTransform.position}");
        }
    }

    private void ExecutarTeletransporte(Vector3 destino)
    {
        if (playerTransform == null) return;

        // Desliga CharacterController antes de mover
        CharacterController cc = playerTransform.GetComponentInChildren<CharacterController>();
        if (cc != null) cc.enabled = false;

        // Desliga temporariamente Root Motion do Animator caso exista
        Animator anim = playerTransform.GetComponentInChildren<Animator>();
        bool tinhaRootMotion = anim != null && anim.applyRootMotion;
        if (anim != null) anim.applyRootMotion = false;

        // Se tiver NavMeshAgent
        NavMeshAgent agent = playerTransform.GetComponentInChildren<NavMeshAgent>();
        if (agent != null && agent.enabled) agent.Warp(destino);

        // Move o objeto raiz do jogador
        playerTransform.position = destino;

        // Sincroniza Rigidbody
        Rigidbody rb = playerTransform.GetComponentInChildren<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = destino;
        }

        Physics.SyncTransforms();

        if (cc != null) cc.enabled = true;
        if (anim != null) anim.applyRootMotion = tinhaRootMotion;
    }

    public void ColetarMoeda(string id, int pontos)
    {
        moedasAtuais += pontos;
        if (!idsColetadosAtuais.Contains(id))
        {
            idsColetadosAtuais.Add(id);
        }
        onMoedasMudaram?.RaiseEvent(moedasAtuais);
    }

    public void AtivarCheckpoint()
    {
        if (checkpointAtivado) return;

        checkpointAtivado = true;
        moedasNoCheckpoint = moedasAtuais;
        idsNoCheckpoint = new List<string>(idsColetadosAtuais);

        if (SaveSystem.Instance != null)
        {
            string cenaAtual = SceneManager.GetActiveScene().name;
            SaveSystem.Instance.SetStageProgress(cenaAtual, true, moedasNoCheckpoint, idsNoCheckpoint, 0);
            SaveSystem.Instance.SaveDataInFile(0);
            Debug.Log($"[CHECKPOINT] Autosave salvo no Slot 0! Checkpoint: TRUE | Moedas: {moedasNoCheckpoint}");
        }
        else
        {
            Debug.LogWarning("[CHECKPOINT] SaveSystem.Instance é NULL! Inicie o jogo pela cena 'Boot'.");
        }
    }

    public void SalvarNoSlot1()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogWarning("[SAVE] SaveSystem.Instance é NULL! Inicie o jogo pela cena 'Boot'.");
            return;
        }

        string cenaAtual = SceneManager.GetActiveScene().name;
        SaveSystem.Instance.SetStageProgress(cenaAtual, checkpointAtivado, moedasAtuais, idsColetadosAtuais, 1);
        SaveSystem.Instance.SaveManualSlot1();
        Debug.Log($"[SAVE] Save Manual no Slot 1! Checkpoint ativo: {checkpointAtivado} | Moedas: {moedasAtuais}");
    }

    public void AtivarVitoria()
    {
        Time.timeScale = 0f;
        onVitoria?.RaiseEvent();
    }

    public void IrParaProximaFase()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AvancarProximaFase(nomeProximaFase);
        }
        else
        {
            SceneManager.LoadScene(nomeProximaFase);
        }
    }

    public int GetMoedasAtuais() => moedasAtuais;
    public int GetTotalMoedasFase() => totalMoedasFase;
}