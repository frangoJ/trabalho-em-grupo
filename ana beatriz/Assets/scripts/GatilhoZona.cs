using UnityEngine;

public class GatilhoZona : MonoBehaviour
{
    public enum TipoZona { Checkpoint, Vitoria }
    [SerializeField] private TipoZona tipo;

    private bool jaAcionado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (jaAcionado) return;

        // Verifica se é o jogador tanto pela Tag "Player" (no objeto ou no pai) quanto pelo script RoboMovimento3D
        bool ehJogador = other.CompareTag("Player")
                         || (other.transform.root != null && other.transform.root.CompareTag("Player"))
                         || other.GetComponentInParent<RoboMovimento3D>() != null;

        if (!ehJogador) return;

        jaAcionado = true;

        if (tipo == TipoZona.Checkpoint)
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.AtivarCheckpoint();
                Debug.Log("[GATILHO] Checkpoint ativado!");
            }
            else
            {
                Debug.LogWarning("[GATILHO] LevelManager.Instance não encontrado na cena!");
            }
        }
        else
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.AtivarVitoria();
            }

            // Garante que o painel de vitória da HUD abra mesmo se o VoidEventChannelSO não estiver conectado
            HUDAndPauseUI hud = FindFirstObjectByType<HUDAndPauseUI>();
            if (hud != null)
            {
                hud.MostrarVitoria();
            }

            Debug.Log("[GATILHO] Vitória ativada!");
        }
    }
}