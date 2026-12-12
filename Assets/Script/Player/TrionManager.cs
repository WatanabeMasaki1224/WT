using UnityEngine;
using System;

public class TrionManager : MonoBehaviour
{
    [SerializeField] private float maxTrion = 100f;
    public float MaxTrion => maxTrion;
    public float CurrentTrion { get; private set; }
    public bool IsEmpty => CurrentTrion <= 0f;
    public event Action<float,float> TrionChanged;
    public event Action TrionDepleted;


    private void Start()
    {
        CurrentTrion = maxTrion;
    }

    // 攻撃コストを消費する。
    // 残量よりコストが大きくても発動でき、残量は0になる。
    public void Consume(float amount)
    {
        ApplyReduction(amount);
        Debug.Log($"トリオン消費：{amount} / 残量：{CurrentTrion}");
    }

    // 受けたダメージ分、トリオンを減らす。
    public void ApplyDamage(float amount)
    {
        ApplyReduction(amount);
        Debug.Log($"トリオン減少：{amount} / 残量：{CurrentTrion}");
    }

    private void ApplyReduction(float amount)
    {
        if (amount <= 0f || IsEmpty)
        {
            return;
        }

        CurrentTrion = Mathf.Max(0f, CurrentTrion - amount);
        TrionChanged?.Invoke(CurrentTrion, MaxTrion);

        if (IsEmpty)
        {
            TrionDepleted?.Invoke();
        }
    }
}
