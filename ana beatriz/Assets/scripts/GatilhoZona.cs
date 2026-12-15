using UnityEngine;

public class GatilhoZona : MonoBehaviour
{
    public enum TipoZona { Checkpoint, Vitoria }
    [SerializeField] private TipoZona tipo;

    [Header("Ponto exato de respawn (opcional — se vazio, usa a posição deste objeto)")]
    [SerializeField] private Transform pontoRespawn;

    private bool jaAcionado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (jaAcionado) return;

        bool ehJogador = other.CompareTag("Player")
                         || (other.transform.root != null && other.transform.root.CompareTag("Player"))
                         || other.GetComponentInParent<RoboMovimento3D>() != null;

        if (!ehJogador) return;

        jaAcionado = true;

        if (tipo == TipoZona.Checkpoint)
        {
            if (LevelManager.Instance != null)
            {
                Vector3 posSpawn = pontoRespawn != null ? pontoRespawn.position : transform.position;
                LevelManager.Instance.AtivarCheckpoint(posSpawn);
            }
        }
        else
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.AtivarVitoria();
            }

            HUDAndPauseUI hud = FindFirstObjectByType<HUDAndPauseUI>();
            if (hud != null)
            {
                hud.MostrarVitoria();
            }
        }
    }
}