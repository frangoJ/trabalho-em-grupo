using System.Collections.Generic;
using UnityEngine;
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

    // Snapshot congelado no checkpoint (usado pelo botão Salvar Jogo do menu de pause)
    private bool checkpointAtivado;
    private int moedasNoCheckpoint;
    private List<string> idsNoCheckpoint = new List<string>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        MoedaController[] todasMoedas = FindObjectsByType<MoedaController>(FindObjectsSortMode.None);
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

        if (estado != null && estado.sceneName == cenaAtual && estado.hasCheckpoint)
        {
            // Inicia exatamente no centro do checkpoint
            playerTransform.position = centroCheckpoint.position;

            checkpointAtivado = true;
            moedasAtuais = estado.coinsAtCheckpoint;
            moedasNoCheckpoint = estado.coinsAtCheckpoint;
            idsColetadosAtuais = new List<string>(estado.collectedCoinIDs);
            idsNoCheckpoint = new List<string>(estado.collectedCoinIDs);

            // Desativa moedas coletadas antes do checkpoint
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
            playerTransform.position = pontoInicial.position;
            checkpointAtivado = false;
            moedasAtuais = 0;
            moedasNoCheckpoint = 0;
            idsColetadosAtuais.Clear();
            idsNoCheckpoint.Clear();
        }

        onMoedasMudaram?.RaiseEvent(moedasAtuais);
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

        // Autosave no Slot 0
        string cenaAtual = SceneManager.GetActiveScene().name;
        SaveSystem.Instance.SetStageProgress(cenaAtual, true, moedasNoCheckpoint, idsNoCheckpoint, 0);
        SaveSystem.Instance.SaveDataInFile(0);
    }

    public void SalvarNoSlot1()
    {
        // Salva o estado oficial do checkpoint (ou 0 se não passou pelo checkpoint) nos Slots 1 e 0
        string cenaAtual = SceneManager.GetActiveScene().name;
        SaveSystem.Instance.SetStageProgress(cenaAtual, checkpointAtivado, moedasNoCheckpoint, idsNoCheckpoint, 1);
        SaveSystem.Instance.SaveManualSlot1();
    }

    public void AtivarVitoria()
    {
        Time.timeScale = 0f;
        onVitoria?.RaiseEvent();
    }

    public void IrParaProximaFase() => GameManager.Instance.AvancarProximaFase(nomeProximaFase);
    public int GetMoedasAtuais() => moedasAtuais;
    public int GetTotalMoedasFase() => totalMoedasFase;
}