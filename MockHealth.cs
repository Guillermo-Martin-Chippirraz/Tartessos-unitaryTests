using UnityEngine;

public class MockHealth : MonoBehaviour
{
    public float health = 100;

    public void TakeDamage(float dmg)
    {
        health -= dmg;
    }
}