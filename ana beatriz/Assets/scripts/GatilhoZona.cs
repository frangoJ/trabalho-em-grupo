using UnityEngine;

public class GatilhoZona : MonoBehaviour
{
    public enum TipoZona { Checkpoint, Vitoria }
    [SerializeField] private TipoZona tipo;

    private void OnTriggerEnter(Collider other) // OnTriggerEnter2D se 2D
    {
        if (!other.CompareTag("Player")) return;

        if (tipo == TipoZona.Checkpoint)
            LevelManager.Instance.AtivarCheckpoint();
        else
            LevelManager.Instance.AtivarVitoria();
    }
}