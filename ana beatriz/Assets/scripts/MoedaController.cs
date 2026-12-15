using UnityEngine;

public class MoedaController : MonoBehaviour
{
    [Header("Configuração da Moeda")]
    public string moedaID;
    [SerializeField] private int valorPontos = 1;
    [SerializeField] private float velocidadeRotacao = 90f;

    [Header("Referência Opcional (caso não use LevelManager)")]
    [SerializeField] private HUDAndPauseUI hudUI;

    private bool jaColetada = false;

    private void Awake()
    {
        if (string.IsNullOrEmpty(moedaID))
        {
            moedaID = $"{gameObject.name}_{transform.position.x:F1}_{transform.position.y:F1}_{transform.position.z:F1}";
        }

        if (hudUI == null)
        {
            hudUI = FindFirstObjectByType<HUDAndPauseUI>();
        }
    }

    private void Update()
    {
        transform.Rotate(Vector3.up * velocidadeRotacao * Time.deltaTime, Space.World);
    }

    public int GetValorPontos()
    {
        return valorPontos;
    }

    public void ReceberTiro()
    {
        ColetarMoeda();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<RoboMovimento3D>() != null)
        {
            ColetarMoeda();
        }
    }

    private void ColetarMoeda()
    {
        if (jaColetada) return;
        jaColetada = true;

        // Registra a moeda no LevelManager oficial do projeto
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.ColetarMoeda(moedaID, valorPontos);
        }

        // Atualiza também a HUD direta caso ela não esteja escutando o IntEventChannelSO
        if (hudUI == null)
        {
            hudUI = FindFirstObjectByType<HUDAndPauseUI>();
        }

        if (hudUI != null)
        {
            hudUI.AtualizarContagemVisual();
        }

        Debug.Log($"[MOEDA] Coletada e enviada ao LevelManager! ID: {moedaID} | Pontos: {valorPontos}");
        gameObject.SetActive(false);
    }
}