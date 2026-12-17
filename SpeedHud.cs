using System.Text.Json.Serialization;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Core.Capabilities;
using CounterStrikeSharp.API.Modules.Commands;
using MenuManager;

namespace SpeedHud;

public class SpeedHudConfig : BasePluginConfig
{
    [JsonPropertyName("SpeedColor")]
    public string SpeedColor { get; set; } = "#ffffff";

    [JsonPropertyName("SpeedSuffix")]
    public string SpeedSuffix { get; set; } = " u/s";

    [JsonPropertyName("KeyWColor")]
    public string KeyWColor { get; set; } = "#00ff66";

    [JsonPropertyName("KeyAColor")]
    public string KeyAColor { get; set; } = "#ff3333";

    [JsonPropertyName("KeySColor")]
    public string KeySColor { get; set; } = "#00ff66";

    [JsonPropertyName("KeyDColor")]
    public string KeyDColor { get; set; } = "#ff3333";

    [JsonPropertyName("KeyJumpColor")]
    public string KeyJumpColor { get; set; } = "#00ff66";

    [JsonPropertyName("KeyAltColor")]
    public string KeyAltColor { get; set; } = "#00ff66";

    [JsonPropertyName("InactiveColor")]
    public string InactiveColor { get; set; } = "#777777";
}

public class SpeedHud : BasePlugin, IPluginConfig<SpeedHudConfig>
{
    public override string ModuleName => "SpeedHud";
    public override string ModuleVersion => "1.1.0";

    public SpeedHudConfig Config { get; set; } = new();
    private static readonly PluginCapability<IMenuApi?> MenuCapability = new("menu:nfcore");
    private IMenuApi? _menus;
    private readonly HashSet<ulong> _hidden = new();

    public void OnConfigParsed(SpeedHudConfig config)
    {
        Config = config;
    }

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
            var speed = (int)Math.Round(Math.Sqrt(v.X * v.X + v.Y * v.Y));
            var b = player.Buttons;
            string Key(PlayerButtons k, string label, string color) =>
                (b & k) != 0 ? $"<font color='{color}'>{label}</font>" : $"<font color='{Config.InactiveColor}'>_</font>";

            player.PrintToCenterHtml(
                $"<font color='{Config.SpeedColor}'>{speed}{Config.SpeedSuffix}</font><br>" +
                $"{Key(PlayerButtons.Forward, "W", Config.KeyWColor)} {Key(PlayerButtons.Walk, "ALT", Config.KeyAltColor)}<br>" +
                $"{Key(PlayerButtons.Moveleft, "A", Config.KeyAColor)} {Key(PlayerButtons.Back, "S", Config.KeySColor)} {Key(PlayerButtons.Moveright, "D", Config.KeyDColor)} | {Key(PlayerButtons.Jump, "JUMP", Config.KeyJumpColor)}");
        }
    }
}
