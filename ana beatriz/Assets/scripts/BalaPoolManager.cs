using UnityEngine;
using UnityEngine.Pool;

public class BalaPoolManager : MonoBehaviour
{
    public static BalaPoolManager Instance;

    public ObjectPool<BalaController> BalaPool;
    public GameObject BalaPrefab;

    public int defaultCapacity = 50;
    public int maxSize = 200;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        BalaPool = new ObjectPool<BalaController>(
            CreateBala,
            GetBala,
            ReleaseBala,
            DestroyBala,
            true,
            defaultCapacity,
            maxSize
        );
    }

    private BalaController CreateBala()
    {
        GameObject bala = Instantiate(BalaPrefab, transform);
        return bala.GetComponent<BalaController>();
    }

    public void GetBala(BalaController bala)
    {
        bala.gameObject.SetActive(true);
    }

    public void ReleaseBala(BalaController bala)
    {
        bala.gameObject.SetActive(false);
    }

    public void DestroyBala(BalaController bala)
    {
        Destroy(bala.gameObject);
    }
}