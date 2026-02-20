using UnityEngine;

public class MockAbility
{
    public float accuracy;
    public float damage;

    public void Use(GameObject target, MockAgro agro)
    {
        bool hit = accuracy >= 1f;

        if (hit)
        {
            target.GetComponent<MockHealth>().TakeDamage(damage);
        }
        else
        {
            agro.TriggerAgro();
        }
    }
}