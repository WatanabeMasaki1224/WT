using UnityEngine;

public class DamageReceiver : MonoBehaviour
{
    private TrionManager trionManager;

    private void Awake()
    {
        trionManager = GetComponent<TrionManager>();
    }

    public void ReceiveDamage(float damage)
    {
        if(damage <= 0f || trionManager == null)
        {
            return;
        }

        trionManager.ApplyDamage(damage);
    }
}
