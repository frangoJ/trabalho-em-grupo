using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class HUDAndPauseUI : MonoBehaviour
{
    [SerializeField] private GameObject painelPause;
    [SerializeField] private GameObject painelVitoria;
    [SerializeField] private TextMeshProUGUI textoMoedasHUD;
    [SerializeField] private TextMeshProUGUI textoVitoria;

    [SerializeField] private IntEventChannelSO onMoedasMudaram;
    [SerializeField] private VoidEventChannelSO onVitoria;

    private bool pausado;
    private bool venceu;

    private void OnEnable()
    {
        onMoedasMudaram.OnEventRaised += AtualizarHUD;
        onVitoria.OnEventRaised += MostrarVitoria;
    }

    private void OnDisable()
    {
        onMoedasMudaram.OnEventRaised -= AtualizarHUD;
        onVitoria.OnEventRaised -= MostrarVitoria;
    }

    private void Update()
    {
        if (venceu && Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            LevelManager.Instance.IrParaProximaFase();
        }
    }

    // Conecte à tecla P no Input System
    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed && !venceu)
        {
            pausado = !pausado;
            painelPause.SetActive(pausado);
            Time.timeScale = pausado ? 0f : 1f;
        }
    }

    private void AtualizarHUD(int qtd) => textoMoedasHUD.text = $"Moedas: {qtd}";

    private void MostrarVitoria()
    {
        venceu = true;
        painelVitoria.SetActive(true);
        textoVitoria.text = $"Fase Concluída!\nMoedas: {LevelManager.Instance.GetMoedasAtuais()} / {LevelManager.Instance.GetTotalMoedasFase()}\nPressione qualquer tecla para continuar";
    }

    public void ClicarSalvarJogo() => LevelManager.Instance.SalvarNoSlot1();
    public void ClicarCarregarJogo() => GameManager.Instance.CarregarSlot(1);
    public void ClicarVoltarMenu() => GameManager.Instance.VoltarMenuInicial();
}