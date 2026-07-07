using RandomMobDrops.Config;
using RandomMobDrops.Models;
using RandomMobDrops.Services;
using Terraria.ID;
using TShockAPI;

namespace RandomMobDrops.Commands;

public sealed class CommandHandler
{
    private readonly Func<RuntimeConfig> _getConfig;
    private readonly Action<TSPlayer> _reloadConfig;

    public CommandHandler(Func<RuntimeConfig> getConfig, Action<TSPlayer> reloadConfig)
    {
        _getConfig = getConfig;
        _reloadConfig = reloadConfig;
    }

    public void Register()
    {
        TShockAPI.Commands.ChatCommands.Add(new Command(
            Permissions.Admin,
            HandleCommand,
            "randomdrops")
        {
            HelpText = "Manages the RandomMobDrops plugin. Subcommands: reload, test"
        });
    }

    public void Deregister()
    {
        TShockAPI.Commands.ChatCommands.RemoveAll(c => c.CommandDelegate == HandleCommand);
    }

    private void HandleCommand(CommandArgs args)
    {
        if (args.Parameters.Count == 0)
        {
            args.Player.SendInfoMessage("Usage: /randomdrops <reload|test>");
            return;
        }

        string subcommand = args.Parameters[0].ToLowerInvariant();

        switch (subcommand)
        {
            case "reload":
                _reloadConfig(args.Player);
                break;
            case "test":
                HandleTest(args);
                break;
            default:
                args.Player.SendErrorMessage($"Unknown subcommand: {subcommand}. Use: reload, test");
                break;
        }
    }

    private void HandleTest(CommandArgs args)
    {
        RuntimeConfig config = _getConfig();

        if (!config.Enabled)
        {
            args.Player.SendWarningMessage("[RandomMobDrops] Plugin is currently disabled.");
            return;
        }

        int dropCount = Random.Shared.Next(config.MinDropsPerKill, config.MaxDropsPerKill + 1);
        args.Player.SendInfoMessage($"[RandomMobDrops] Preview ({dropCount} drops, mode: ALL ITEMS):");

        for (int i = 0; i < dropCount; i++)
        {
            int itemId = Random.Shared.Next(1, ItemID.Count);
            int maxStack = LootManager.GetMaxStack(itemId);
            int stack = Random.Shared.Next(config.MinStack, Math.Min(config.MaxStack, maxStack) + 1);
            if (stack < 1) stack = 1;
            string itemName = LootManager.GetItemName(itemId);
            args.Player.SendSuccessMessage($"  {itemName} (ID:{itemId}) x{stack}");
        }
    }
}
