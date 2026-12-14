
using UnityEngine;
using UnityEngine.Pool;

public class AutoShooter : MonoBehaviour
{
    [Header("Botão de tiro")]
    [SerializeField] private int mouseButton = 0;

    [Header("Tiro")]
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireInterval = 0.4f;
    [SerializeField] private float maxRange = 25f;

    [Header("Object Pool")]
    [SerializeField] private int defaultCapacity = 20;
    [SerializeField] private int maxSize = 50;

    [Header("Debug (só leitura, para mostrar a Pool funcionando)")]
    [SerializeField] private int poolTotalCreated;
    [SerializeField] private int poolInactive;

    private ObjectPool<Bullet> _pool;
    private Transform _container;
    private Player _player;
    private float _nextFireTime;

    private void Awake()
    {
        _player = GetComponentInParent<Player>();

        if (firePoint == null)
            firePoint = transform;

        _container = new GameObject("BulletPool").transform;

        _pool = new ObjectPool<Bullet>(
            createFunc: CreateBullet,
            actionOnGet: OnGetBullet,
            actionOnRelease: OnReleaseBullet,
            actionOnDestroy: OnDestroyBullet,
            collectionCheck: true,
            defaultCapacity: defaultCapacity,
            maxSize: maxSize
        );
    }

    private void OnDestroy()
    {
        if (_pool != null)
            _pool.Dispose();
    }

    private void Update()
    {
        poolTotalCreated = _pool.CountAll;
        poolInactive = _pool.CountInactive;

        // Só dispara enquanto o botão estiver pressionado.
        if (!Input.GetMouseButton(mouseButton))
            return;

        if (Time.time < _nextFireTime)
            return;

        Coin target = FindNearestCoin();

        if (target == null)
            return;

        Vector3 direction = GetCenter(target) - firePoint.position;

        Bullet bullet = _pool.Get();

        bullet.Launch(
            firePoint.position,
            direction,
            _player != null ? _player.PlayerID : 1
        );

        _nextFireTime = Time.time + fireInterval;
    }

    // ---------- Callbacks da ObjectPool ----------

    private Bullet CreateBullet()
    {
        Bullet bullet = Instantiate(bulletPrefab, _container);
        bullet.OnFinished = ReleaseBullet;
        return bullet;
    }

    private void OnGetBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(true);
    }

    private void OnReleaseBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }

    private void OnDestroyBullet(Bullet bullet)
    {
        if (bullet != null)
            Destroy(bullet.gameObject);
    }

    private void ReleaseBullet(Bullet bullet)
    {
        _pool.Release(bullet);
    }

    // ---------- Busca de alvo ----------

    private Coin FindNearestCoin()
    {
        Coin[] coins = FindObjectsByType<Coin>(
            FindObjectsSortMode.None
        );

        Coin nearest = null;
        float best = maxRange * maxRange;

        foreach (Coin c in coins)
        {
            float d = (
                GetCenter(c) - firePoint.position
            ).sqrMagnitude;

            if (d < best)
            {
                best = d;
                nearest = c;
            }
        }

        return nearest;
    }

    private Vector3 GetCenter(Coin coin)
    {
        Collider col = coin.GetComponent<Collider>();

        return col != null
            ? col.bounds.center
            : coin.transform.position;
    }
}
