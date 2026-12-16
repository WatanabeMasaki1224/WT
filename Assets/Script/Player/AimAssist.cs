using UnityEngine;

public class AimAssist : MonoBehaviour
{
    [SerializeField] private float _assistDistance = 30f;
    [SerializeField, Range(0f, 180f)]
    private float _assistAngle = 8f;

    private Combatant _owner;

    private void Awake()
    {
        _owner = GetComponent<Combatant>();
    }

    public Vector3 GetAssistedAimDirection(Transform muzzle, Vector3 forward)
    {
         if (forward.sqrMagnitude < 0.0001f)
        {
            forward = transform.forward;
        }

        forward.Normalize();

        if (muzzle == null)
        {
            return forward;
        }

        Vector3 origin = muzzle.position;
        Collider[] colliders = Physics.OverlapSphere(
            origin,
            _assistDistance
        );

        Combatant bestTarget = null;
        Vector3 bestPoint = Vector3.zero;
        float bestAngle = float.MaxValue;
        float bestDistance = float.MaxValue;

        foreach(Collider collider in colliders)
        {
            Combatant target = collider.GetComponentInParent<Combatant>();
            
            if(target == null ||
                target == _owner ||
                target.DamageReceiver == null)
            {
                continue;
            }

            Collider targetCollider = target.GetComponentInChildren<Collider>();
            Vector3 point = targetCollider != null
                ? targetCollider.bounds.center
                : target.transform.position + Vector3.up;
            Vector3 toTarget = point - origin;
            float distance = toTarget.magnitude;

            if(distance <= 0.0001f || distance > _assistDistance)
            {
                continue;
            }

            float angle = Vector3.Angle(forward, toTarget);

            if(angle > _assistAngle)
            {
                continue;
            }

            if(angle < bestAngle ||
                (Mathf.Approximately(angle, bestAngle) &&
                 distance < bestDistance))
            {
                bestTarget = target;
                bestPoint = point;
                bestAngle = angle;
                bestDistance = distance;
            }
        }

        if(bestTarget == null)
            {
                return forward;
            }

            return (bestPoint - origin).normalized;
    }
}
