using UnityEngine;

public class MoedaController : MonoBehaviour
{
    public enum TipoMoeda { Pequena, Grande }

    [Header("Identificação Única (para o Save)")]
    public string moedaID;

    [Header("Configuração da Moeda")]
    [SerializeField] private TipoMoeda tipo = TipoMoeda.Pequena;
    [SerializeField] private int tirosNecessarios = 5;
    [SerializeField] private int valorPontos = 1;
    [SerializeField] private float velocidadeRotacao = 90f;

    [Header("Referência Opcional (caso não use LevelManager)")]
    [SerializeField] private HUDAndPauseUI hudUI;

    private int vidaAtual;
    private bool jaColetada = false;

    private void OnValidate()
    {
        if (tipo == TipoMoeda.Pequena)
        {
            tirosNecessarios = 5;
            valorPontos = 1;
        }
        else
        {
            tirosNecessarios = 10;
            valorPontos = 3;
        }
    }

    private void Awake()
    {
        vidaAtual = tirosNecessarios;

        if (string.IsNullOrEmpty(moedaID))
        {
            moedaID = $"{gameObject.scene.name}_{gameObject.name}_{transform.position.x:F1}_{transform.position.y:F1}_{transform.position.z:F1}";
        }
    }

    private void OnEnable()
    {
        vidaAtual = tirosNecessarios;
        jaColetada = false;
    }

    public void ReceberTiro()
    {
        if (jaColetada) return;

        vidaAtual--;

        if (vidaAtual <= 0)
        {
            Coletar();
        }
    }

    private void Update()
    {
        transform.Rotate(0f, velocidadeRotacao * Time.deltaTime, 0f);
    }

    private void Coletar()
    {
        jaColetada = true;

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.ColetarMoeda(moedaID, valorPontos);

            // Garante que o texto na tela atualize mesmo se o EventChannelSO não estiver ligado no Inspector
            HUDAndPauseUI hud = hudUI != null ? hudUI : FindFirstObjectByType<HUDAndPauseUI>();
            if (hud != null)
            {
                hud.AtualizarContagemVisual(LevelManager.Instance.GetMoedasAtuais());
            }
        }
        else
        {
            HUDAndPauseUI hud = hudUI != null ? hudUI : FindFirstObjectByType<HUDAndPauseUI>();
            if (hud != null)
            {
                hud.AtualizarContagemVisual(valorPontos);
            }
        }

        gameObject.SetActive(false);
    }

    public int GetValorPontos() => valorPontos;
}