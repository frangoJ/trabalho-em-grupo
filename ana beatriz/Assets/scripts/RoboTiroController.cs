using UnityEngine;
using UnityEngine.InputSystem;

public class RoboTiroController : MonoBehaviour
{
    [SerializeField] private Transform pontoDisparo;
    [SerializeField] private float raioBusca = 15f;
    [SerializeField] private LayerMask layerMoedas;

    // Vincule no Input System à ação de Atirar
    public void OnAtirar(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Transform moedaMaisProxima = BuscarMoedaMaisProxima();
            if (moedaMaisProxima != null)
            {
                BalaController bala = BalaPoolManager.Instance.BalaPool.Get();
                bala.Disparar(pontoDisparo.position, moedaMaisProxima.position);
            }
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
