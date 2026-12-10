using System;
using UnityEngine;

public enum TriggerUseKind
{
    Main,
    Sub,
    Composite
}

[Serializable]
public sealed class CompositeRecipe
{
    [SerializeField] private string recipeName;
    [SerializeField] private TriggerId mainTrigger;
    [SerializeField] private TriggerId subTrigger;

    public string RecipeName => recipeName;

    public bool Matches(
        TriggerDefinition selectedMain,
        TriggerDefinition selectedSub)
    {
        return selectedMain != null &&
               selectedSub != null &&
               selectedMain.Id == mainTrigger &&
               selectedSub.Id == subTrigger;
    }
}

public sealed class TriggerActivationRequest
{
    public TriggerUseKind Kind { get; }
    public TriggerSide ActivatedSide { get; }
    public TriggerDefinition MainTrigger { get; }
    public TriggerDefinition SubTrigger { get; }
    public CompositeRecipe Recipe { get; }

    public TriggerActivationRequest(
        TriggerUseKind kind,
        TriggerSide activatedSide,
        TriggerDefinition mainTrigger,
        TriggerDefinition subTrigger,
        CompositeRecipe recipe = null)
    {
        Kind = kind;
        ActivatedSide = activatedSide;
        MainTrigger = mainTrigger;
        SubTrigger = subTrigger;
        Recipe = recipe;
    }
}

[RequireComponent(typeof(TriggerLoadOut))]
public sealed class TriggerUseController : MonoBehaviour
{
    [SerializeField] private CompositeRecipe[] compositeRecipes =
        Array.Empty<CompositeRecipe>();

    public event Action<TriggerActivationRequest> ActivationRequested;
    public event Action UseCompleted;

    public bool IsBusy { get; private set; }
    public TriggerActivationRequest CurrentRequest { get; private set; }

    private TriggerLoadOut loadout;
    private TriggerActivationMode currentMode;

    private void Awake()
    {
        loadout = GetComponent<TriggerLoadOut>();
    }

    // PlayerInputControllerから呼ばれる武器選択用の窓口。
    public bool TrySelectMainByNumber(int slotNumber)
    {
        return !IsBusy && loadout.TrySelectMain(slotNumber);
    }

    public bool TrySelectSubByNumber(int slotNumber)
    {
        return !IsBusy && loadout.TrySelectSub(slotNumber);
    }

    // 左クリック相当。メイン側の選択中トリガーを使う。
    public bool TryUseMain()
    {
        TriggerDefinition main = loadout.SelectedMain;
        TriggerDefinition sub = loadout.SelectedSub;

        if (main == null || !main.CanActivateWith(sub))
        {
            return false;
        }

        var request = new TriggerActivationRequest(
            TriggerUseKind.Main,
            TriggerSide.Main,
            main,
            sub);

        return BeginUse(request, main.ActivationMode);
    }

    // 右クリック相当。サブ側の選択中トリガーを使う。
    public bool TryUseSub()
    {
        TriggerDefinition main = loadout.SelectedMain;
        TriggerDefinition sub = loadout.SelectedSub;

        if (sub == null || !sub.CanActivateWith(main))
        {
            return false;
        }

        var request = new TriggerActivationRequest(
            TriggerUseKind.Sub,
            TriggerSide.Sub,
            main,
            sub);

        return BeginUse(request, sub.ActivationMode);
    }

    // Eキー相当。両方がシューターで、対応レシピがある場合だけ発動。
    public bool TryUseComposite()
    {
        if (IsBusy)
        {
            return false;
        }

        TriggerDefinition main = loadout.SelectedMain;
        TriggerDefinition sub = loadout.SelectedSub;

        if (main == null ||
            sub == null ||
            main.Category != TriggerCategory.Shooter ||
            sub.Category != TriggerCategory.Shooter)
        {
            return false;
        }

        CompositeRecipe recipe = FindRecipe(main, sub);

        if (recipe == null)
        {
            return false;
        }

        var request = new TriggerActivationRequest(
            TriggerUseKind.Composite,
            TriggerSide.Main,
            main,
            sub,
            recipe);

        return BeginUse(request, TriggerActivationMode.OneShot);
    }

    // OneShotの攻撃が終わったときに、実行側から呼ぶ。
    public void CompleteCurrentUse()
    {
        if (!IsBusy)
        {
            return;
        }

        IsBusy = false;
        CurrentRequest = null;
        UseCompleted?.Invoke();
    }

    // Holdタイプのボタンを離したときに呼ぶ。
    public void ReleaseHoldUse()
    {
        if (IsBusy && currentMode == TriggerActivationMode.Hold)
        {
            CompleteCurrentUse();
        }
    }

    private bool BeginUse(
        TriggerActivationRequest request,
        TriggerActivationMode mode)
    {
        if (IsBusy || ActivationRequested == null)
        {
            return false;
        }

        IsBusy = true;
        currentMode = mode;
        CurrentRequest = request;

        ActivationRequested.Invoke(request);

        // Toggleは押した瞬間に切り替えるため、
        // 発動要求を送った後すぐに武器切り替え可能にする。
        if (mode == TriggerActivationMode.Toggle)
        {
            CompleteCurrentUse();
        }

        return true;
    }

    private CompositeRecipe FindRecipe(
        TriggerDefinition main,
        TriggerDefinition sub)
    {
        if (compositeRecipes == null)
        {
            return null;
        }

        foreach (CompositeRecipe recipe in compositeRecipes)
        {
            if (recipe != null && recipe.Matches(main, sub))
            {
                return recipe;
            }
        }

        return null;
    }
}