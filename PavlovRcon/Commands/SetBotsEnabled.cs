using PavlovRcon.Responses;

namespace PavlovRcon.Commands;

/// <summary>
///     SetBotsEnabled command, enables or disables bots on the server.
///     When enabled, bots fill the server to the player limit.
/// </summary>
public class SetBotsEnabled : RconCommand<RconOkResponse>
{
    /// <summary>
    ///     Creates a new SetBotsEnabled command.
    /// </summary>
    /// <param name="enabled">Whether to enable bots on the server.</param>
    public SetBotsEnabled(bool enabled) : base("SetBotsEnabled")
    {
        Add(enabled.ToString());
    }
}
