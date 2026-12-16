using UnityEngine;

[RequireComponent(typeof(Combatant))]
[RequireComponent(typeof(TriggerUseController))]
public sealed class AsteroidShooter : MonoBehaviour
{
    [SerializeField] private CubeAssemblyShooter cubeShooter;
    [SerializeField] private float _damage = 10f;
    [SerializeField] private float _shotCost = 5f;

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
        if (cubeShooter == null || cubeShooter.Muzzle == null)
        {
            Debug.LogError("CubeAssemblyShooterが見つかりません。", this);
            triggerUse.CompleteCurrentUse();
            return;
        }

        Vector3 aimDirection = combatant.AimAssist.GetAssistedAimDirection(cubeShooter.Muzzle, combatant.Aim.transform.forward);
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
}