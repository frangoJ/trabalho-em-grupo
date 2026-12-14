using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // Guarda o estado que deve ser aplicado quando a próxima cena carregar
    public SaveSystem.SaveData EstadoParaCarregar { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "Boot")
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

    public void NovoJogo()
    {
        EstadoParaCarregar = new SaveSystem.SaveData("Fase1", false, 0);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Fase1");
    }

    public void CarregarSlot(int slot)
    {
        bool carregou = (slot == 1)
            ? SaveSystem.Instance.LoadManualSlot1AndSyncAutosave()
            : SaveSystem.Instance.LoadDataInFile(0);

        if (!carregou) return;

        SaveSystem.SaveData dados = SaveSystem.Instance.GetSaveData(slot);
        EstadoParaCarregar = new SaveSystem.SaveData(dados.sceneName, dados.hasCheckpoint, dados.coinsAtCheckpoint)
        {
            collectedCoinIDs = new List<string>(dados.collectedCoinIDs)
        };

        Time.timeScale = 1f;
        // Força recarregamento da fase mesmo se já estiver nela
        SceneManager.LoadScene(EstadoParaCarregar.sceneName);
    }

    public void AvancarProximaFase(string nomeProximaFase)
    {
        // Reseta moedas e checkpoint ao iniciar nova fase + Autosave no Slot 0
        EstadoParaCarregar = new SaveSystem.SaveData(nomeProximaFase, false, 0);
        SaveSystem.Instance.SetStageProgress(nomeProximaFase, false, 0, new List<string>(), 0);
        SaveSystem.Instance.SaveDataInFile(0);

        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeProximaFase);
    }

    public void VoltarMenuInicial()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}