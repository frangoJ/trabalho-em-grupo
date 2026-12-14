using UnityEngine;
using UnityEngine.UI;

public class MenuInicialUI : MonoBehaviour
{
    [SerializeField] private Button botaoContinuar; // Posicionado acima de Novo Jogo
    [SerializeField] private Button botaoCarregar;

    private void Start()
    {
        // Aparece apenas se o arquivo "save0" (autosave) existir
        botaoContinuar.gameObject.SetActive(SaveSystem.Instance.HasSaveFile(0));
        botaoCarregar.interactable = SaveSystem.Instance.HasSaveFile(1);
    }

    public void ClicarContinuar() => GameManager.Instance.CarregarSlot(0);
    public void ClicarNovoJogo() => GameManager.Instance.NovoJogo();
    public void ClicarCarregarJogo() => GameManager.Instance.CarregarSlot(1);
    public void ClicarSair() => Application.Quit();
}