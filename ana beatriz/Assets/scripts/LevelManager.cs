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
    [SerializeField] private string nomeProximaFase;

    [Header("Canais de Evento")]
    [SerializeField] private IntEventChannelSO onMoedasMudaram;
    [SerializeField] private VoidEventChannelSO onVitoria;

    private int moedasAtuais;
    private int totalMoedasFase;
    private List<string> idsColetadosAtuais = new List<string>();

    // Snapshot do último checkpoint ativado
    private bool checkpointAtivado;
    private Vector3 ultimaPosicaoCheckpoint;
    private int moedasNoCheckpoint;
    private List<string> idsNoCheckpoint = new List<string>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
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
                StartCoroutine(TeletransportarComGarantia(estado.checkpointPos, "UltimoCheckpoint"));
            }
            else if (pontoInicial != null)
            {
                StartCoroutine(TeletransportarComGarantia(pontoInicial.position, "PontoInicial"));
            }

            checkpointAtivado = estado.hasCheckpoint;
            ultimaPosicaoCheckpoint = estado.checkpointPos;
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
            ultimaPosicaoCheckpoint = Vector3.zero;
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
        yield return new WaitForFixedUpdate();
        ExecutarTeletransporte(destino);
        yield return null;
        ExecutarTeletransporte(destino);

        if (playerTransform != null)
        {
            Debug.Log($"[LOAD] '{playerTransform.name}' posicionado em {nomeDestino}: {playerTransform.position}");
        }
    }

    private void ExecutarTeletransporte(Vector3 destino)
    {
        if (playerTransform == null) return;

        CharacterController cc = playerTransform.GetComponentInChildren<CharacterController>();
        if (cc != null) cc.enabled = false;

        Animator anim = playerTransform.GetComponentInChildren<Animator>();
        bool tinhaRootMotion = anim != null && anim.applyRootMotion;
        if (anim != null) anim.applyRootMotion = false;

        NavMeshAgent agent = playerTransform.GetComponentInChildren<NavMeshAgent>();
        if (agent != null && agent.enabled) agent.Warp(destino);

        playerTransform.position = destino;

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

    // Recebe a posição do checkpoint que o jogador acabou de tocar (funciona para 1, 3 ou 10 checkpoints!)
    public void AtivarCheckpoint(Vector3 posicaoSpawn)
    {
        checkpointAtivado = true;
        ultimaPosicaoCheckpoint = posicaoSpawn;
        moedasNoCheckpoint = moedasAtuais;
        idsNoCheckpoint = new List<string>(idsColetadosAtuais);

        if (SaveSystem.Instance != null)
        {
            string cenaAtual = SceneManager.GetActiveScene().name;
            SaveSystem.Instance.SetStageProgress(cenaAtual, true, ultimaPosicaoCheckpoint, moedasNoCheckpoint, idsNoCheckpoint, 0);
            SaveSystem.Instance.SaveDataInFile(0);
            Debug.Log($"[CHECKPOINT] Autosave no Slot 0! Posição: {ultimaPosicaoCheckpoint} | Moedas: {moedasNoCheckpoint}");
        }
    }

    public void SalvarNoSlot1()
    {
        if (SaveSystem.Instance == null) return;

        string cenaAtual = SceneManager.GetActiveScene().name;
        SaveSystem.Instance.SetStageProgress(cenaAtual, checkpointAtivado, ultimaPosicaoCheckpoint, moedasAtuais, idsColetadosAtuais, 1);
        SaveSystem.Instance.SaveManualSlot1();
        Debug.Log($"[SAVE] Save Manual no Slot 1! Checkpoint ativo: {checkpointAtivado} | Posição: {ultimaPosicaoCheckpoint} | Moedas: {moedasAtuais}");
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