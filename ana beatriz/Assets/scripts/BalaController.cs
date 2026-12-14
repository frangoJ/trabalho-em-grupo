using UnityEngine;

public class BalaController : MonoBehaviour
{
    [SerializeField] private float velocidade = 15f;
    [SerializeField] private float tempoMaximoVida = 3f;

    private Vector3 direcao;
    private float timerVida;
    private bool jaLiberada;

    public void Disparar(Vector3 posicaoInicial, Vector3 posicaoAlvo)
    {
        transform.position = posicaoInicial;
        direcao = (posicaoAlvo - posicaoInicial).normalized;
        timerVida = 0f;
        jaLiberada = false;
    }

    private void Update()
    {
        transform.position += direcao * velocidade * Time.deltaTime;

        timerVida += Time.deltaTime;
        if (timerVida >= tempoMaximoVida)
        {
            DevolverParaPool();
        }
    }

    private void OnTriggerEnter(Collider other) // Use OnTriggerEnter2D se o jogo for 2D
    {
        if (other.TryGetComponent(out MoedaController moeda))
        {
            moeda.ReceberTiro();
            DevolverParaPool();
        }
    }

    private void DevolverParaPool()
    {
        if (!jaLiberada)
        {
            jaLiberada = true;
            BalaPoolManager.Instance.BalaPool.Release(this);
        }
    }
}