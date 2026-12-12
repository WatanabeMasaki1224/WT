using System;
using UnityEngine;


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


