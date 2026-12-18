using Celeste.Mod.Entities;
using Celeste.Mod.KoseiHelper.Triggers;
using FMOD.Studio;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.KoseiHelper.Entities;

[CustomEntity("KoseiHelper/EditAudioTimelineTrigger")]
[Tracked]
public class EditAudioTimelineTrigger : Trigger
{
    public TriggerMode triggerMode;
    public bool onlyOnce;
    public string flag;
    public string audioEvent;
    public enum AudioType
    {
        Music,
        Ambience,
        Sound
    }
    public AudioType audioType;
    public int timeline; // ms
    public int interval; // also in milliseconds
    public float intervalCooldown;

    public EditAudioTimelineTrigger(EntityData data, Vector2 offset) : base(data, offset)
    {
        triggerMode = data.Enum("triggerMode", TriggerMode.OnEnter); // todo: cassette mode that ADDS instead of jumping to timeline
        flag = data.Attr("flag", "");
        onlyOnce = data.Bool("onlyOnce", false);
        audioEvent = data.String("audioEvent", "event:/none");
        audioType = data.Enum("audioType", AudioType.Music);
        timeline = data.Int("timeline", 0);
        interval = data.Int("interval", 1000);
        if (data.Bool("pauseUpdate", false) && triggerMode == TriggerMode.OnInterval)
        {
            base.Tag = Tags.PauseUpdate;
            base.Tag = Tags.FrozenUpdate; // todo: doesnt work for some reason
            base.Tag = Tags.TransitionUpdate;
        }
    }

    public override void OnEnter(Player player)
    {
        base.OnEnter(player);
        if (triggerMode == TriggerMode.OnEnter && KoseiHelperUtils.CheckFlag(SceneAs<Level>(), flag))
            TranslateCs();
    }

    public override void OnLeave(Player player)
    {
        base.OnLeave(player);
        if (triggerMode == TriggerMode.OnLeave && KoseiHelperUtils.CheckFlag(SceneAs<Level>(), flag))
            TranslateCs();
    }

    public override void OnStay(Player player)
    {
        base.OnStay(player);
        if (triggerMode == TriggerMode.OnStay && KoseiHelperUtils.CheckFlag(SceneAs<Level>(), flag))
            TranslateCs();
    }

    public override void Update()
    {
        base.Update();
        if (triggerMode == TriggerMode.OnInterval && KoseiHelperUtils.CheckFlag(SceneAs<Level>(), flag))
        {
            intervalCooldown += Engine.DeltaTime;
            if (intervalCooldown >= interval / 1000f)
            {
                intervalCooldown = 0f;
                TranslateCs();
            }
        }
        else
            intervalCooldown = 0f;
    }

    public void TranslateCs()
    {
        Level level = SceneAs<Level>();
        Session session = level.Session;

        switch (audioType)
        {
            case AudioType.Sound:
                SetAudioEventTimelinePosition();
                break;
            case AudioType.Ambience:
                SetTimelinePosition(Audio.currentAmbientEvent);
                break;
            case AudioType.Music:
                SetTimelinePosition(Audio.currentMusicEvent);
                break;
            default:
                break;
        }
        if (onlyOnce)
            RemoveSelf();
    }

    private void SetTimelinePosition(EventInstance instance)
    {
        if (!instance.isValid())
            return;

        instance.setTimelinePosition(timeline);
    }

    private void SetAudioEventTimelinePosition()
    {
        EventDescription description = Audio.GetEventDescription(audioEvent);

        if (description == null || !description.isValid() || description.getInstanceList(out EventInstance[] instances) != FMOD.RESULT.OK)
            return;

        foreach (EventInstance instance in instances)
        { // todo test
            if (!instance.isValid() || instance.getPlaybackState(out PLAYBACK_STATE state) != FMOD.RESULT.OK || (state != PLAYBACK_STATE.PLAYING && state != PLAYBACK_STATE.SUSTAINING))
                continue;
            instance.setTimelinePosition(timeline);
        }
    }
}