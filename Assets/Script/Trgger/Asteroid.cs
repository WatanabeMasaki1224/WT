using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private float damagePerCube = 10f;

    private Combatant combatant;
    private TriggerUseController triggerUse;
    private CubeAssemblyShooter cubeShooter;

    private void Awake()
    {
        combatant = GetComponent<Combatant>();
        triggerUse = GetComponent<TriggerUseController>();
        cubeShooter = GetComponent<CubeAssemblyShooter>();
    }

    private void OnEnable()
    {
        triggerUse.ActivationRequested += OnActivationRequested;
        cubeShooter.ShotSequenceCompleted += OnShotCompleted;

        Debug.Log("AsteroidShooter: 発動要求を購読しました。", this);
    }

    private void OnDisable()
    {
        triggerUse.ActivationRequested -= OnActivationRequested;
        cubeShooter.ShotSequenceCompleted -= OnShotCompleted;
    }

    private void OnActivationRequested(TriggerActivationRequest request)
    {
        Debug.Log(
            $"AsteroidShooter: 発動要求を受信 Kind={request.Kind}",
            this);

        TriggerDefinition trigger = null;

        if (request.Kind == TriggerUseKind.Main)
        {
            trigger = request.MainTrigger;
        }
        else if (request.Kind == TriggerUseKind.Sub)
        {
            trigger = request.SubTrigger;
        }

        if (trigger == null || trigger.Id != TriggerId.Asteroid)
        {
            Debug.Log("AsteroidShooter: 選択中のトリガーはアステロイドではありません。", this);
            return;
        }

        Vector3 aimDirection = combatant.Aim.transform.forward;

        bool started = cubeShooter.TryStartShot(
            combatant,
            aimDirection,
            damagePerCube);

        Debug.Log($"AsteroidShooter: 発射開始={started}", this);

        if (!started)
        {
            triggerUse.CompleteCurrentUse();
        }
    }

    private void OnShotCompleted()
    {
        triggerUse.CompleteCurrentUse();
    }
}
