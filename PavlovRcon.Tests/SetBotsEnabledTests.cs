using PavlovRcon.Commands;
using Xunit;

namespace PavlovRcon.Tests;

public sealed class SetBotsEnabledTests
{
    [Theory]
    [InlineData(true, "SetBotsEnabled True")]
    [InlineData(false, "SetBotsEnabled False")]
    public void Builds_expected_command(bool enabled, string expected)
    {
        Assert.Equal(expected, new SetBotsEnabled(enabled).BuildCommand());
    }
}
