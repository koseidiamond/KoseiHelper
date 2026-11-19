using Celeste.Mod.Entities;
using Celeste.Mod.KoseiHelper.Triggers;
using Microsoft.Xna.Framework;

namespace Celeste.Mod.KoseiHelper.NemesisGun;

[CustomEntity("KoseiHelper/NemesisAmmoTrigger")] // HIGHLY WIP, UNDONE, ETC
public class NemesisAmmo : Trigger
{
    private TriggerMode triggerMode;

    public bool ammoMode;
    public string texture;
    public bool displayAbovePlayer;
    public float displayOffsetX, displayOffsetY;
    public bool reloadAmmoOnRespawn;

    public NemesisAmmo(EntityData data, Vector2 offset) : base(data, offset)
    {
        triggerMode = data.Enum("triggerMode", TriggerMode.OnEnter);
        ammoMode = data.Bool("ammoMode", true);
        texture = data.Attr("texture", "");
        // todo texture
        displayAbovePlayer = data.Bool("displayAbovePlayer", true);
        displayOffsetX = data.Float("displayOffsetX", 0f);
        displayOffsetY = data.Float("displayOffsetY", 0f);
        reloadAmmoOnRespawn = data.Bool("reloadAmmoOnRespawn", true);
    }

    public override void OnEnter(Player player)
    {
        base.OnEnter(player);
        if (triggerMode == TriggerMode.OnEnter)
            AmmoSettings();
    }

    public override void OnLeave(Player player)
    {
        base.OnLeave(player);
        if (triggerMode == TriggerMode.OnLeave)
            AmmoSettings();
    }

    public override void OnStay(Player player)
    {
        base.OnStay(player);
        if (triggerMode == TriggerMode.OnStay && !player.JustRespawned && !player.IsIntroState)
            AmmoSettings();
    }

    public void AmmoSettings()
    {
    }
}