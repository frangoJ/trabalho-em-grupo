using UnityEngine;
using UnityEngine.InputSystem;

public class RoboTiroController : MonoBehaviour
{
    [SerializeField] private Transform pontoDisparo;
    [SerializeField] private float raioBusca = 15f;
    [SerializeField] private LayerMask layerMoedas;

    private Animator anim;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }

    // Conecte à ação "Attack" no PlayerInput
    public void OnAtirar(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (anim != null)
        {
            anim.SetTrigger("Atirar");
        }

        if (pontoDisparo == null) return;

        Transform moedaMaisProxima = BuscarMoedaMaisProxima();
        Vector3 alvo;

        if (moedaMaisProxima != null)
        {
            alvo = new Vector3(moedaMaisProxima.position.x, pontoDisparo.position.y, moedaMaisProxima.position.z);

            // Vira o robô na direção da moeda antes de disparar
            Vector3 direcaoParaMoeda = alvo - transform.position;
            direcaoParaMoeda.y = 0f;
            if (direcaoParaMoeda.sqrMagnitude > 0.01f)
            {
                transform.forward = direcaoParaMoeda.normalized;
            }
        }
        else
        {
            // Usa o eixo Z (seta azul) do próprio PontoDisparo para nunca sair invertido
            Vector3 frenteHorizontal = new Vector3(pontoDisparo.forward.x, 0f, pontoDisparo.forward.z).normalized;
            if (frenteHorizontal.sqrMagnitude < 0.01f)
            {
                frenteHorizontal = transform.forward;
            }
            alvo = pontoDisparo.position + frenteHorizontal * raioBusca;
        }

        if (BalaPoolManager.Instance != null)
        {
            BalaController bala = BalaPoolManager.Instance.BalaPool.Get();
            bala.Disparar(pontoDisparo.position, alvo);
        }
    }

    private Transform BuscarMoedaMaisProxima()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, raioBusca, layerMoedas);
        Transform maisProxima = null;
        float menorDistancia = Mathf.Infinity;

        foreach (Collider hit in hits)
        {
            if (!hit.gameObject.activeInHierarchy) continue;

            float dist = Vector3.Distance(transform.position, hit.transform.position);
            if (dist < menorDistancia)
            {
                menorDistancia = dist;
                maisProxima = hit.transform;
            }
        }

        return maisProxima;
    }
}