using UnityEngine;

[RequireComponent(typeof(CharacterMotor))]
[RequireComponent(typeof(AimController))]
[RequireComponent(typeof(TrionManager))]
[RequireComponent(typeof(DamageReceiver))]
[RequireComponent(typeof(TriggerLoadOut))]
[RequireComponent(typeof(TriggerUseController))]
public class Combatant : MonoBehaviour
{
    private CharacterMotor _characterMotor;
    private AimController _aimController;
    public CharacterMotor Motor => _characterMotor;
    public AimController Aim => _aimController;
    public AimAssist AimAssist { get; private set; }
    public TrionManager Trion { get; private set; }
    public DamageReceiver DamageReceiver { get; private set; }
    public TriggerLoadOut Loadout { get; private set; }
    public TriggerUseController TriggerUse { get; private set; }

    private void Awake()
    {
        _characterMotor = GetComponent<CharacterMotor>();
        _aimController = GetComponent<AimController>();
        Trion = GetComponent<TrionManager>();
        DamageReceiver = GetComponent<DamageReceiver>();
        Loadout = GetComponent<TriggerLoadOut>();
        TriggerUse = GetComponent<TriggerUseController>();
        AimAssist = GetComponent<AimAssist>();
    }
}
