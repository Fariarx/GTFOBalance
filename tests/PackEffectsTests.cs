using NUnit.Framework;

namespace GTFOBalance.Tests;

[NonParallelizable]
public class PackEffectsTests
{
    [SetUp]
    public void Start()
    {
        var settings = Enumerable.Repeat(100, SharedLobby.N).ToArray();
        settings[PackEffects.Health] = 150;
        settings[PackEffects.Ammo] = 200;
        settings[PackEffects.Tool] = 300;
        settings[PackEffects.Disinfection] = 0;
        PackEffects.Configure(settings);
    }

    [TearDown]
    public void Clear() => PackEffects.Configure(null);

    [Test]
    public void ScopeIsLimitedToOneUse()
    {
        float hp = 10;
        PackEffects.Scale(PackEffects.Health, ref hp);
        Assert.That(hp, Is.EqualTo(10));
        PackEffects.Begin();
        PackEffects.Scale(PackEffects.Health, ref hp);
        PackEffects.Begin();
        PackEffects.Scale(PackEffects.Health, ref hp);
        PackEffects.End();
        PackEffects.End();
        Assert.That(hp, Is.EqualTo(15));
        PackEffects.Scale(PackEffects.Health, ref hp);
        Assert.That(hp, Is.EqualTo(15));
        PackEffects.Begin();
        PackEffects.Scale(PackEffects.Health, ref hp);
        PackEffects.End();
        Assert.That(hp, Is.EqualTo(22.5f));
    }

    [Test]
    public void GunAndToolAreIndependent()
    {
        PackEffects.Begin();
        float primary = 1, special = 2, tool = 3, infection = 4;
        PackEffects.Refill(ref primary, ref special, ref tool);
        PackEffects.Refill(ref primary, ref special, ref tool);
        PackEffects.Scale(PackEffects.Disinfection, ref infection);
        Assert.That(new[]{primary, special, tool, infection}, Is.EqualTo(new float[]{2,4,9,0}));
        PackEffects.End();
    }

    [Test]
    public void DefaultsAndCleanupLeaveAmountsAlone()
    {
        foreach (var values in new[]{Enumerable.Repeat(100, SharedLobby.N).ToArray(), null})
        {
            PackEffects.Configure(values);
            PackEffects.Begin();
            float amount = 0.2f;
            PackEffects.Scale(PackEffects.Health, ref amount);
            Assert.That(amount, Is.EqualTo(0.2f));
            PackEffects.End();
        }
    }
}
