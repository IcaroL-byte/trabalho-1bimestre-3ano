using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifeTime = 3f;

    private Vector3 _direction;
    private int _ownerID;
    private float _timer;

    // Na etapa 5 a Pool vai preencher isso para devolver a bala em vez de destruir.
    public Action<Bullet> OnFinished;

    public void Launch(Vector3 position, Vector3 direction, int ownerID)
    {
        transform.position = position;
        _direction = direction.normalized;
        transform.forward = _direction;
        _ownerID = ownerID;
        _timer = 0f;
    }

    private void Update()
    {
        transform.position += _direction * speed * Time.deltaTime;

        _timer += Time.deltaTime;
        if (_timer >= lifeTime)
            Finish();
    }

    private void OnTriggerEnter(Collider other)
    {
        Coin coin = other.GetComponentInParent<Coin>();
        if (coin != null)
        {
            coin.TakeHit(_ownerID);
            Finish();
            return;
        }

        // Ignora triggers (checkpoint, zona de vitória) e o próprio jogador
        if (other.isTrigger) return;
        if (other.GetComponentInParent<Player>() != null) return;

        // Bateu em parede/chão
        Finish();
    }

    private void Finish()
    {
        if (OnFinished != null) OnFinished(this);
        else Destroy(gameObject);
    }
}