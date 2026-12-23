using NUnit.Framework;
using GTFOBalance;

public class MenuNavigationTests
{
    [TestCase(0, 5)]
    [TestCase(5, 14)]
    [TestCase(14, 34)]
    public void RowsWrapThroughEditableControls(int start, int end)
    {
        foreach (bool host in new[] { true, false })
        {
            var order = (host ? new[] { -3, -2, -1 } : new[] { -2, -1 }).Concat(Enumerable.Range(start, end-start)).ToArray();
            for (int i = 0; i < order.Length; i++)
            {
                int next = order[(i+1) % order.Length];
                Assert.That(MenuNavigation.Row(order[i], 1, start, end, host), Is.EqualTo(next));
                Assert.That(MenuNavigation.Row(next, -1, start, end, host), Is.EqualTo(order[i]));
            }
        }
    }

    [TestCase(16, 0, 0, 0)]
    [TestCase(32, 0, 0, 0)]
    [TestCase(48, 0, 0, Gamepad.Toggle)]
    [TestCase(0, -32768, 0, Gamepad.Left)]
    [TestCase(0, 1000, -30000, Gamepad.Down)]
    [TestCase(0, 12000, 13000, 0)]
    [TestCase(Gamepad.Up, 32000, 0, Gamepad.Up)]
    public void Controller(int buttons, int x, int y, int expected)
        => Assert.That(Gamepad.Decode(buttons, x, y), Is.EqualTo(expected));

    [Test]
    public void TabsWrapBothWays()
    {
        Assert.That(MenuNavigation.Step(0, -1, 0, 4), Is.EqualTo(3));
        Assert.That(MenuNavigation.Step(3, 1, 0, 4), Is.Zero);
    }
}
