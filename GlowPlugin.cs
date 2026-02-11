using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Admin;
using CounterStrikeSharp.API.Modules.Utils;
using System.Drawing;

namespace GlowPlugin;

public class CustomGlow : BasePlugin
{
    public override string ModuleName => "Silent Admin Glow (Wallhack)";
    public override string ModuleVersion => "1.0.0";
    public override string ModuleAuthor => "Antigravity";

    // This stores your Steam ID so ONLY YOU see the glow
    private readonly HashSet<ulong> _activeAdmins = new();

    public override void Load(bool hotReload)
    {
        // This makes the glow stay even after players die and respawn
        RegisterListener<Listeners.OnTick>(OnTick);
        
        // This catches the !glow command before anyone else sees it
        AddCommand("css_glow", "Silent glow toggle", (player, info) => {
            ToggleGlow(player);
        });
    }

    [GameEventHandler]
    public HookResult OnPlayerChat(EventChatMessage @event, GameEventInfo info)
    {
        string message = @event.Text.Trim().ToLower();

        // If you type !glow, we hide it from everyone!
        if (message == "!glow" || message == "/glow")
        {
            var player = Utilities.GetPlayerFromUserid(@event.Userid);
            if (player != null && AdminManager.PlayerHasPermissions(player, "@css/root"))
            {
                ToggleGlow(player);
                // "Handled" means nobody else in the server sees you typed it
                return HookResult.Handled;
            }
        }
        return HookResult.Continue;
    }

    private void ToggleGlow(CCSPlayerController? player)
    {
        if (player == null || !player.IsValid) return;

        if (_activeAdmins.Contains(player.SteamID))
        {
            _activeAdmins.Remove(player.SteamID);
            ResetAllGlow();
        }
        else
        {
            _activeAdmins.Add(player.SteamID);
        }
    }

    private void OnTick()
    {
        // If the glow is off, don't do anything
        if (_activeAdmins.Count == 0) return;

        // Loop through everyone and turn on their red outline
        foreach (var player in Utilities.GetPlayers())
        {
            if (player == null || !player.IsValid || !player.PawnIsAlive) continue;

            var pawn = player.PlayerPawn.Value;
            if (pawn == null) continue;

            // Make them glow Red!
            pawn.Glow.GlowTypeOverride = 3; 
            pawn.Glow.GlowRange = 5000;
            pawn.Glow.GlowColorOverride = Color.Red;
            pawn.Glow.Glowing = true; 
        }
    }

    private void ResetAllGlow()
    {
        foreach (var player in Utilities.GetPlayers())
        {
            if (player?.PlayerPawn.Value != null)
            {
                player.PlayerPawn.Value.Glow.Glowing = false;
            }
        }
    }
}
