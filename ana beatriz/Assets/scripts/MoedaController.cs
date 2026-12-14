using UnityEngine;

public class MoedaController : MonoBehaviour
{
    [Header("Identificação Única na Fase")]
    public string moedaID; // Ex: F1_Moeda_01

    [Header("Tipo de Moeda")]
    [SerializeField] private bool moedaGrande = false;

    private int vidaAtual;
    private int valorPontos;

    private void Awake()
    {
        vidaAtual = moedaGrande ? 10 : 5;
        valorPontos = moedaGrande ? 3 : 1;
    }

    public int GetValorPontos() => valorPontos;

    public void ReceberTiro()
    {
        vidaAtual--;
        if (vidaAtual <= 0)
        {
            LevelManager.Instance.ColetarMoeda(moedaID, valorPontos);
            gameObject.SetActive(false);
        }
    }
}