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

    private bool estaPausado = false;

    private void Start()
    {
        Time.timeScale = 1f;
        estaPausado = false;

        if (painelPause != null) painelPause.SetActive(false);
        if (painelVitoria != null) painelVitoria.SetActive(false);
        if (textoAvisoSave != null) textoAvisoSave.gameObject.SetActive(false);

        AtualizarContagemVisual();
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

    // Conecte ao botão "Salvar Jogo" do Menu de Pause
    public void BotaoSalvarJogo()
    {
        if (LevelManager.Instance == null)
        {
            Debug.LogWarning("[SAVE] LevelManager não encontrado na cena!");
            return;
        }

        if (LevelManager.Instance.GetMoedasAtuais() <= 0)
        {
            Debug.LogWarning("[SAVE] Bloqueado: colete pelo menos 1 moeda antes de salvar!");
            MostrarAviso("Colete pelo menos 1 moeda para salvar!");
            return;
        }

        LevelManager.Instance.SalvarNoSlot1();
        Debug.Log("[SAVE] Progresso salvo no Slot 1 pelo LevelManager!");
        MostrarAviso("Jogo salvo com sucesso!");
    }

    // Conecte ao botão "Voltar ao Menu"
    public void BotaoVoltarAoMenu(string nomeCenaMenu)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaMenu);
    }

    // Conecte ao botão "Próxima Fase" na tela de Vitória
    public void BotaoProximaFase()
    {
        Time.timeScale = 1f;
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.IrParaProximaFase();
        }
    }

    // Pode ser ligado ao IntEventChannelSO (onMoedasMudaram) no Inspector ou chamado pelo MoedaController
    public void AtualizarContagemVisual(int moedasRecebidas = -1)
    {
        if (textoMoedas == null) return;

        if (LevelManager.Instance != null)
        {
            int atuais = moedasRecebidas >= 0 ? moedasRecebidas : LevelManager.Instance.GetMoedasAtuais();
            int total = LevelManager.Instance.GetTotalMoedasFase();
            textoMoedas.text = total > 0 ? $"Moedas: {atuais} / {total}" : $"Moedas: {atuais}";
        }
        else if (moedasRecebidas >= 0)
        {
            textoMoedas.text = $"Moedas: {moedasRecebidas}";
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