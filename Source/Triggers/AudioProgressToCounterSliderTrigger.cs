using Celeste.Mod.Entities;
using Celeste.Mod.KoseiHelper.Triggers;
using FMOD.Studio;
using Microsoft.Xna.Framework;
using Monocle;
using System;
using System.Reflection;

namespace Celeste.Mod.KoseiHelper.Entities;

[CustomEntity("KoseiHelper/AudioProgressToCounterSliderTrigger")]
[Tracked]
public class AudioProgressToCounterSliderTrigger : Trigger
{
    public TriggerMode triggerMode;
    public bool onlyOnce;
    public string flag;
    public string audioEvent;
    public string counterName, sliderName;
    public enum AudioType
    {
        Music,
        Ambience,
        Sound
    }
    public AudioType audioType;
    private const int MillisecondReducer = 10;

    public AudioProgressToCounterSliderTrigger(EntityData data, Vector2 offset) : base(data, offset)
    {
        triggerMode = data.Enum("triggerMode", TriggerMode.OnStay);
        flag = data.Attr("flag", "");
        onlyOnce = data.Bool("onlyOnce", false);
        counterName = data.String("counterName");
        sliderName = data.String("sliderName");
        audioEvent = data.String("audioEvent", "event:/none");
        audioType = data.Enum("audioType", AudioType.Music);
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

    public void TranslateCs()
    {
        Level level = SceneAs<Level>();
        Session session = level.Session;

        switch (audioType)
        { // I divided by 100 because high numbers are annoying and useless
            case AudioType.Sound:
                if (!string.IsNullOrEmpty(counterName))
                    session.SetCounter(counterName, GetAudioEventTimelinePosition() / MillisecondReducer);
                if (!string.IsNullOrEmpty(sliderName))
                    session.SetSlider(sliderName, GetAudioEventTimelinePosition() / MillisecondReducer);
                break;
            case AudioType.Ambience:
                if (!string.IsNullOrEmpty(counterName))
                    session.SetCounter(counterName, GetTimelinePosition(Audio.currentAmbientEvent) / MillisecondReducer);
                if (!string.IsNullOrEmpty(sliderName))
                    session.SetSlider(sliderName, GetTimelinePosition(Audio.currentAmbientEvent) / MillisecondReducer);
                break;
            case AudioType.Music: // Music
                if (!string.IsNullOrEmpty(counterName))
                    session.SetCounter(counterName, GetTimelinePosition(Audio.currentMusicEvent) / MillisecondReducer);
                if (!string.IsNullOrEmpty(sliderName))
                    session.SetSlider(sliderName, GetTimelinePosition(Audio.currentMusicEvent) / MillisecondReducer);
                break;
            default:
                break;
        }
        if (onlyOnce)
            RemoveSelf();
    }

    private int GetTimelinePosition(EventInstance instance)
    {
        try
        {
            if (instance.isValid() && instance.getTimelinePosition(out int position) == FMOD.RESULT.OK)
                return position;
            return 0;
        }
        catch (NullReferenceException)
        {
            return 0;
        }
    }

    private int GetAudioEventTimelinePosition()
    {
        EventDescription description = Audio.GetEventDescription(audioEvent);

        if (description == null || !description.isValid() || description.getInstanceList(out EventInstance[] instances) != FMOD.RESULT.OK)
            return 0;

        int smallestPosition = int.MaxValue;
        bool found = false;

        foreach (EventInstance instance in instances)
        {
            if (!instance.isValid() || instance.getPlaybackState(out PLAYBACK_STATE state) != FMOD.RESULT.OK || (state != PLAYBACK_STATE.PLAYING && state != PLAYBACK_STATE.SUSTAINING))
                continue;

            int position = GetTimelinePosition(instance);

            if (position >= 0)
            {
                smallestPosition = Math.Min(smallestPosition, position);
                found = true;
            }
        }

        return found ? smallestPosition : 0;
    }
}