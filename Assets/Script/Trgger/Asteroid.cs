using UnityEngine;

[RequireComponent(typeof(Combatant))]
[RequireComponent(typeof(TriggerUseController))]
public sealed class AsteroidShooter : MonoBehaviour
{
    [SerializeField] private CubeAssemblyShooter cubeShooter;
    [SerializeField] private float _damage = 10f;
    [SerializeField] private float _shotCost = 5f;
    [SerializeField] private float _assistDistance = 30f;
    [SerializeField, Range(0f, 180f)] private float _assistAngle = 8f;

    private Combatant combatant;
    private TriggerUseController triggerUse;

    private void Awake()
    {
        combatant = GetComponent<Combatant>();
        triggerUse = GetComponent<TriggerUseController>();

        if (cubeShooter == null)
        {
            cubeShooter = GetComponent<CubeAssemblyShooter>();
        }
    }

    private void OnEnable()
    {
        triggerUse.ActivationRequested += OnActivationRequested;

        if (cubeShooter != null)
        {
            cubeShooter.ShotSequenceCompleted += OnShotCompleted;
        }
    }

    private void OnDisable()
    {
        if (triggerUse != null)
        {
            triggerUse.ActivationRequested -= OnActivationRequested;
        }

        if (cubeShooter != null)
        {
            cubeShooter.ShotSequenceCompleted -= OnShotCompleted;
        }
    }

    private void OnActivationRequested(TriggerActivationRequest request)
    {
        if (request.Kind == TriggerUseKind.Main &&
            request.MainTrigger != null &&
            request.MainTrigger.Id == TriggerId.Asteroid)
        {
            Fire();
        }
        else if (request.Kind == TriggerUseKind.Sub &&
                 request.SubTrigger != null &&
                 request.SubTrigger.Id == TriggerId.Asteroid)
        {
            Fire();
        }
    }

    private void Fire()
    {
        if (cubeShooter == null)
        {
            Debug.LogError("CubeAssemblyShooterが見つかりません。", this);
            triggerUse.CompleteCurrentUse();
            return;
        }

        Vector3 aimDirection = GetShotDirection();

        bool started = cubeShooter.TryStartShot(
            combatant,
            aimDirection,
            _damage);

        if (started)
        {
            combatant.Trion.Consume(_shotCost);
        }
        else
        {
            triggerUse.CompleteCurrentUse();
        }
    }

    private void OnShotCompleted()
    {
        triggerUse.CompleteCurrentUse();
    }

    private Vector3 GetShotDirection()
{
    Vector3 forward = combatant.Aim.transform.forward.normalized;
    Vector3 origin = cubeShooter.Muzzle.position;

    Combatant[] targets =
        FindObjectsByType<Combatant>(FindObjectsSortMode.None);

    Combatant bestTarget = null;
    Vector3 bestPoint = Vector3.zero;
    float bestAngle = float.MaxValue;
    float bestDistance = float.MaxValue;

    foreach (Combatant target in targets)
    {
        if (target == null ||
            target == combatant ||
            target.DamageReceiver == null)
        {
            continue;
        }

        Collider targetCollider =
            target.GetComponentInChildren<Collider>();

        Vector3 point = targetCollider != null
            ? targetCollider.bounds.center
            : target.transform.position + Vector3.up;

        Vector3 toTarget = point - origin;
        float distance = toTarget.magnitude;

        if (distance <= 0.0001f || distance > _assistDistance)
        {
            continue;
        }

        float angle = Vector3.Angle(forward, toTarget);

        if (angle > _assistAngle)
        {
            continue;
        }

        // 照準に近い相手を優先。同じ角度なら近い相手を選ぶ。
        if (angle < bestAngle ||
            (Mathf.Approximately(angle, bestAngle) &&
             distance < bestDistance))
        {
            bestTarget = target;
            bestPoint = point;
            bestAngle = angle;
            bestDistance = distance;
        }
    }

    if (bestTarget == null)
    {
        return forward;
    }

    return (bestPoint - origin).normalized;
}
}