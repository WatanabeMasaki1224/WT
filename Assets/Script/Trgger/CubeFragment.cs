using UnityEngine;

public class CubeFragment : MonoBehaviour
{
    private Rigidbody _body;
    private BoxCollider _hitCollider;
    private Combatant _owner;
    private float _damage;
    private bool _hasHit;

    public Vector3 AssemblyLocalPosition { get; private set; }
    public Rigidbody Body => _body;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
        _hitCollider = GetComponent<BoxCollider>();

        _body.useGravity = false;
        _body.isKinematic = true;

        // 生成時から当たり判定を有効にする。
        _hitCollider.isTrigger = true;
        _hitCollider.enabled = true;
    }

    public void Initialize(
        Combatant owner,
        float damage,
        Vector3 localPosition)
    {
        _owner = owner;
        _damage = damage;
        _hasHit = false;
        AssemblyLocalPosition = localPosition;

        _body.linearVelocity = Vector3.zero;
        _body.angularVelocity = Vector3.zero;
        _body.isKinematic = true;

        _hitCollider.enabled = true;
        _hitCollider.isTrigger = true;
    }

    public void ReleaseFromAssembly(float lifetime)
    {
        transform.SetParent(null, true);

        _body.isKinematic = false;
        _body.useGravity = false;
        _body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        if (lifetime > 0f)
        {
            Destroy(gameObject, lifetime);
        }
    }

    // 直進弾など、単純な挙動用。
    // ハウンドやバイパーは後で別の挙動を渡せる。
    public void LaunchStraight(Vector3 direction, float speed)
    {
        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = transform.forward;
        }

        _body.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_hasHit)
        {
            return;
        }

        Combatant target = other.GetComponentInParent<Combatant>();

        if (target == null || target == _owner)
        {
            return;
        }

        _hasHit = true;
        target.DamageReceiver.ReceiveDamage(_damage);

        Destroy(gameObject);
    }
}
