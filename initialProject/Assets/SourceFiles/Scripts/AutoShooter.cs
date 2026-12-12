using UnityEngine;

public class AutoShooter : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireInterval = 0.4f;
    [SerializeField] private float maxRange = 25f;

    private Player _player;
    private float _nextFireTime;

    private void Awake()
    {
        _player = GetComponentInParent<Player>();
        if (firePoint == null) firePoint = transform;
    }

    private void Update()
    {
        if (Time.time < _nextFireTime) return;

        Coin target = FindNearestCoin();
        if (target == null) return;

        Vector3 targetPos = GetCenter(target);
        Vector3 direction = targetPos - firePoint.position;

        Bullet bullet = Instantiate(bulletPrefab);
        bullet.Launch(firePoint.position, direction, _player != null ? _player.PlayerID : 1);

        _nextFireTime = Time.time + fireInterval;
    }

    private Coin FindNearestCoin()
    {
        Coin[] coins = FindObjectsByType<Coin>(FindObjectsSortMode.None);
        Coin nearest = null;
        float best = maxRange * maxRange;

        foreach (Coin c in coins)
        {
            float d = (GetCenter(c) - firePoint.position).sqrMagnitude;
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
        return col != null ? col.bounds.center : coin.transform.position;
    }
}