using UnityEngine;

public enum TriggerId
{
    None,
    Asteroid,
    Hound,
    Meteora,
    Viper,
    Scorpion,
    Kogetsu,
    Shield,
    Backworm,
    RedBullet,
    Grasshopper,
    Senku
}

public enum TriggerCategory
{
    None,
    Shooter,
    Melee,
    Support
}

public enum TriggerSide
{
    Main,
    Sub
}

public enum TriggerActivationMode
{
    OneShot, // 攻撃など。処理側が終わったときに完了通知する
    Hold,    // シールドなど。ボタンを離したときに完了する
    Toggle   // バックワームなど。クリック要求を受けたらすぐ使用ロックを解除
}

[System.Flags]
public enum TriggerSides
{
    None = 0,
    Main = 1,
    Sub = 2,
    Both = Main | Sub
}

[CreateAssetMenu(fileName = "TriggerDefinition",menuName = "Game/Trigger Definition")]
public class TriggerDefinition : ScriptableObject
{
    [Header("Basic")]
    [SerializeField] private TriggerId _id;
    [SerializeField] private TriggerCategory _category;
    [SerializeField] private TriggerSides allowedSides = TriggerSides.Both;
    [SerializeField] private TriggerActivationMode activationMode = TriggerActivationMode.OneShot;
    [Header("Optional activation requirement")]
    [SerializeField] private TriggerCategory requiredPartnerCategory = TriggerCategory.None;
    [SerializeField] private TriggerId requiredPartnerId =  TriggerId.None;

    public TriggerId Id => _id;
    public TriggerCategory Category => _category;
    public TriggerSides AllowedSides => allowedSides;
    public TriggerActivationMode ActivationMode => activationMode;

    public bool CanEquipOn(TriggerSide side)
    {
        TriggerSides sideFlag = side == TriggerSide.Main ? TriggerSides.Main : TriggerSides.Sub;
        return (allowedSides & sideFlag) != 0;
    }

    public bool CanActivateWith(TriggerDefinition oppositeTrigger)
    {
        if(requiredPartnerCategory != TriggerCategory.None)
        {
            if(oppositeTrigger == null || oppositeTrigger.Category != requiredPartnerCategory)
            {
                return false;
            }
        }
        if (requiredPartnerId != TriggerId.None)
        {
            if (oppositeTrigger == null ||
                oppositeTrigger.Id != requiredPartnerId)
            {
                return false;
            }
        }

        return true;
    }
}
