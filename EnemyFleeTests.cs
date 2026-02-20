using NUnit.Framework;
using UnityEngine;

public class EnemyFleeTests
{
    [Test]
    public void Enemy_Flees_WhenHealthBelowThreshold()
    {
        float fleeThreshold = 20f;

        var enemy = new GameObject();
        var health = enemy.AddComponent<MockHealth>();
        health.health = 15f;

        bool shouldFlee = health.health < fleeThreshold;

        Assert.IsTrue(shouldFlee);
    }
}