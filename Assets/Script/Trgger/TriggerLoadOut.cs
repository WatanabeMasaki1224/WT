using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class TriggerLoadOut : MonoBehaviour
{
    public const int SlotCount = 4;
    [SerializeField] private TriggerDefinition[] _mainSlots = new TriggerDefinition[SlotCount];
    [SerializeField] private TriggerDefinition[] _subSlots = new TriggerDefinition[SlotCount];
    [SerializeField,Range(0, SlotCount - 1)] private int _selectedMainIndex;
    [SerializeField,Range(0, SlotCount - 1)] private int _selectedSubIndex;
    public event Action EquipmentChanged;
    public event Action<TriggerSide, int> SelectionChanged;
    public IReadOnlyList<TriggerDefinition> MainSlots => _mainSlots;
    public IReadOnlyList<TriggerDefinition> SubSlots => _subSlots;
    public int SelectedMainNumber => _selectedMainIndex + 1;
    public int SelectedSubNumber => _selectedSubIndex + 1;

    public TriggerDefinition SelectedMain => _mainSlots[_selectedMainIndex];
    public TriggerDefinition SelectedSub => _subSlots[_selectedSubIndex];

    private void Awake()
    {
        NoramalizeSlots();
    }

    private void OnValidate()
    {
        NoramalizeSlots();
        _selectedMainIndex = Mathf.Clamp(_selectedMainIndex, 0, SlotCount - 1);
        _selectedSubIndex = Mathf.Clamp(_selectedSubIndex, 0, SlotCount - 1);
    }

    private void NoramalizeSlots()
    {
        if(_mainSlots == null )
        {
            _mainSlots = new TriggerDefinition[SlotCount];
        }
        else if(_mainSlots.Length != SlotCount)
        {
            Array.Resize(ref _mainSlots, SlotCount);
        }

        if(_subSlots == null )
        {
            _subSlots = new TriggerDefinition[SlotCount];
        }
        else if(_subSlots.Length != SlotCount)
        {
            Array.Resize(ref _subSlots, SlotCount);
        }
    }

    private static bool IsValidSlotNumber(int slotNumber)
    {
        return slotNumber >= 1 && slotNumber <= SlotCount;
    }

    public TriggerDefinition GetMainSlot(int slotNumber)
    {
        return IsValidSlotNumber(slotNumber) ? _mainSlots[slotNumber -1] : null;
    }

    public TriggerDefinition GetSubSlot(int slotNumber)
    {
        return IsValidSlotNumber(slotNumber) ? _subSlots[slotNumber -1] : null;
    }

    public bool TryEquipMain(int slotNumber, TriggerDefinition trigger)
    {
        return TryEquip(TriggerSide.Main, slotNumber, trigger);
    }

    public bool TryEquipSub(int slotNumber, TriggerDefinition definition)
    {
        return TryEquip(TriggerSide.Sub, slotNumber, definition);
    }

    // ゲーム中の選択切り替え。slotNumberは1〜4。
    public bool TrySelectMain(int slotNumber)
    {
        if (!IsValidSlotNumber(slotNumber))
        {
            return false;
        }

        int newIndex = slotNumber - 1;

        if (_selectedMainIndex != newIndex)
        {
            _selectedMainIndex = newIndex;
            SelectionChanged?.Invoke(TriggerSide.Main, slotNumber);
        }

        return true;
    }

    public bool TrySelectSub(int slotNumber)
    {
        if (!IsValidSlotNumber(slotNumber))
        {
            return false;
        }

        int newIndex = slotNumber - 1;

        if (_selectedSubIndex != newIndex)
        {
            _selectedSubIndex = newIndex;
            SelectionChanged?.Invoke(TriggerSide.Sub, slotNumber);
        }

        return true;
    }

    private bool TryEquip(TriggerSide side,int slotNumber,TriggerDefinition definition)
    {
        if (!IsValidSlotNumber(slotNumber))
        {
            return false;
        }

        if (definition != null && !definition.CanEquipOn(side))
        {
            return false;
        }

        int index = slotNumber - 1;

        if (side == TriggerSide.Main)
        {
            _mainSlots[index] = definition;
        }
        else
        {
            _subSlots[index] = definition;
        }

        EquipmentChanged?.Invoke();
        return true;
    }
}
