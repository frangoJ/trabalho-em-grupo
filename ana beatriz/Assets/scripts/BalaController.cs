using UnityEngine;

public class BalaController : MonoBehaviour
{
    [SerializeField] private float velocidade = 15f;
    [SerializeField] private float tempoMaximoVida = 3f;
    [SerializeField] private float raioDeteccao = 0.4f;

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
        if (jaLiberada) return;

        float distanciaFrame = velocidade * Time.deltaTime;

        // Varre um cilindro/esfera de raio 0.4 no trajeto deste frame, ignorando o próprio Player
        RaycastHit[] hits = Physics.SphereCastAll(
            transform.position,
            raioDeteccao,
            direcao,
            distanciaFrame,
            ~0,
            QueryTriggerInteraction.Collide
        );

        foreach (RaycastHit hit in hits)
        {
            if (TentarAcertarMoeda(hit.collider))
            {
                return;
            }
        }

        transform.position += direcao * distanciaFrame;

        timerVida += Time.deltaTime;
        if (timerVida >= tempoMaximoVida)
        {
            DevolverParaPool();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (jaLiberada) return;
        TentarAcertarMoeda(other);
    }

    private bool TentarAcertarMoeda(Collider col)
    {
        if (col == null) return false;

        // Ignora o próprio robô/jogador
        if (col.GetComponentInParent<RoboMovimento3D>() != null) return false;

        // Procura MoedaController no próprio objeto, nos pais ou nos filhos
        MoedaController moeda = col.GetComponent<MoedaController>();
        if (moeda == null) moeda = col.GetComponentInParent<MoedaController>();
        if (moeda == null) moeda = col.GetComponentInChildren<MoedaController>();

        if (moeda != null)
        {
            Debug.Log($"[BALA] Acertou a moeda: {moeda.gameObject.name}");
            moeda.ReceberTiro();
            DevolverParaPool();
            return true;
        }

        return false;
    }

    private void DevolverParaPool()
    {
        if (!jaLiberada)
        {
            jaLiberada = true;
            if (BalaPoolManager.Instance != null)
            {
                BalaPoolManager.Instance.BalaPool.Release(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}