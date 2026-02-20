using NUnit.Framework;
using UnityEngine;

public class AbilityMissTests
{
    [Test]
    public void Ability_WithAccuracyZero_AlwaysTriggersAgro()
    {
        var enemy = new GameObject();
        enemy.AddComponent<MockHealth>();

        var ability = new MockAbility { accuracy = 0f, damage = 20f };
        var agro = new MockAgro();

        ability.Use(enemy, agro);

        Assert.IsTrue(agro.hasAgro);
    }
}