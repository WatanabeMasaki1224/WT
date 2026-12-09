using UnityEngine;

[RequireComponent(typeof(CharacterMotor))]
[RequireComponent(typeof(AimController))]
[RequireComponent(typeof(TrionManager))]
[RequireComponent(typeof(DamageReceiver))]
public class Combatant : MonoBehaviour
{
    private CharacterMotor _characterMotor;
    private AimController _aimController;

    public CharacterMotor Motor => _characterMotor;
    public AimController Aim => _aimController;

    private void Awake()
    {
        _characterMotor = GetComponent<CharacterMotor>();
        _aimController = GetComponent<AimController>();
    }
}
