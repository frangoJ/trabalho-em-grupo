using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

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
        EstadoParaCarregar = new SaveSystem.SaveData("Fase1", false, Vector3.zero, 0);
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
        EstadoParaCarregar = new SaveSystem.SaveData(dados.sceneName, dados.hasCheckpoint, dados.checkpointPos, dados.coinsAtCheckpoint)
        {
            collectedCoinIDs = new List<string>(dados.collectedCoinIDs)
        };

        Time.timeScale = 1f;
        SceneManager.LoadScene(EstadoParaCarregar.sceneName);
    }

    public void AvancarProximaFase(string nomeProximaFase)
    {
        EstadoParaCarregar = new SaveSystem.SaveData(nomeProximaFase, false, Vector3.zero, 0);
        SaveSystem.Instance.SetStageProgress(nomeProximaFase, false, Vector3.zero, 0, new List<string>(), 0);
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