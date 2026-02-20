using NUnit.Framework;
using UnityEngine;

public class AbilityHitTests
{
    [Test]
    public void Ability_WithAccuracyOne_AlwaysHits()
    {
        var enemy = new GameObject();
        enemy.AddComponent<MockHealth>();

        var ability = new MockAbility { accuracy = 1f, damage = 20f };
        var agro = new MockAgro();

        ability.Use(enemy, agro);

        Assert.AreEqual(80f, enemy.GetComponent<MockHealth>().health);
        Assert.IsFalse(agro.hasAgro);
    }
}