using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuInicialUI : MonoBehaviour
{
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

        // Verifica nos arquivos do SaveSystem se existe save no Slot 1 (manual) ou Slot 0 (autosave)
        bool temSave = SaveSystem.Instance != null &&
                       (SaveSystem.Instance.HasSaveFile(1) || SaveSystem.Instance.HasSaveFile(0));

        if (botaoContinuar != null)
        {
            botaoContinuar.interactable = temSave;
        }
    }

    // Conecte ao botão "Novo Jogo"
    public void BotaoNovoJogo()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.NovoJogo();
        }
        else
        {
            Debug.LogError("[MENU] GameManager.Instance não encontrado! Inicie o jogo pela cena 'Boot' ou adicione o GameManager.");
        }
    }

    // Conecte ao botão "Carregar Jogo"
    public void BotaoCarregarJogo()
    {
        if (GameManager.Instance == null || SaveSystem.Instance == null)
        {
            Debug.LogError("[MENU] GameManager ou SaveSystem não encontrado na cena! Inicie pela cena 'Boot'.");
            return;
        }

        // Prioriza o Slot 1 (Save Manual), se não existir tenta o Slot 0 (Autosave)
        if (SaveSystem.Instance.HasSaveFile(1))
        {
            Debug.Log("[MENU] Carregando Slot 1 (Save Manual)...");
            GameManager.Instance.CarregarSlot(1);
        }
        else if (SaveSystem.Instance.HasSaveFile(0))
        {
            Debug.Log("[MENU] Carregando Slot 0 (Autosave)...");
            GameManager.Instance.CarregarSlot(0);
        }
        else
        {
            Debug.LogWarning("[MENU] Nenhum arquivo de save encontrado no disco.");
            if (textoAviso != null)
            {
                textoAviso.text = "Nenhum jogo salvo encontrado!";
                textoAviso.gameObject.SetActive(true);
            }
        }
    }

    // Conecte ao botão "Sair do Jogo"
    public void BotaoSair()
    {
        Application.Quit();
    }
}