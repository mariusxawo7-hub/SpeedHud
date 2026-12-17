using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Core.Capabilities;
using CounterStrikeSharp.API.Modules.Commands;
using MenuManager;

namespace SpeedHud;

public class SpeedHud : BasePlugin
{
    public override string ModuleName => "SpeedHud";
    public override string ModuleVersion => "1.0.0";

    private static readonly PluginCapability<IMenuApi?> MenuCapability = new("menu:nfcore");
    private IMenuApi? _menus;
    private readonly HashSet<ulong> _hidden = new();

    public override void Load(bool hotReload) => RegisterListener<Listeners.OnTick>(OnTick);

    public override void OnAllPluginsLoaded(bool hotReload) => _menus = MenuCapability.Get();

    [ConsoleCommand("css_speedhud", "Show or hide the speed HUD")]
    [ConsoleCommand("css_hud", "Show or hide the speed HUD")]
    public void OnToggle(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null || !player.IsValid) return;
        if (!_hidden.Remove(player.SteamID)) _hidden.Add(player.SteamID);
    }

    private void OnTick()
    {
        foreach (var player in Utilities.GetPlayers())
        {
            if (!player.IsValid || player.IsBot || !player.PawnIsAlive || _hidden.Contains(player.SteamID)) continue;
            if (_menus != null && _menus.HasOpenedMenu(player)) continue;

            var pawn = player.PlayerPawn.Value;
            if (pawn == null || !pawn.IsValid) continue;

            var v = pawn.AbsVelocity;
            var speedUnits = Math.Sqrt(v.X * v.X + v.Y * v.Y);
            var speedMs = (speedUnits * 0.0254).ToString("0.00");
            var b = player.Buttons;
            string Key(PlayerButtons k, string label) =>
                (b & k) != 0 ? $"<font color='#00ff66'>{label}</font>" : "<font color='#777777'>_</font>";

            player.PrintToCenterHtml(
                $"<font class='fontSize-l' color='#ffffff'>{speedMs} m/s</font><br>" +
                $"{Key(PlayerButtons.Forward, "W")}<br>" +
                $"{Key(PlayerButtons.Moveleft, "A")} {Key(PlayerButtons.Back, "S")} {Key(PlayerButtons.Moveright, "D")}<br>" +
                $"{Key(PlayerButtons.Speed, "SHIFT")} {Key(PlayerButtons.Jump, "JUMP")} {Key(PlayerButtons.Duck, "CTRL")} {Key(PlayerButtons.Walk, "ALT")}");
        }
    }
}
