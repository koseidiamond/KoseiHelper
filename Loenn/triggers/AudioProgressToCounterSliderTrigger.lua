local AudioProgressToCounterSliderTrigger = {}

AudioProgressToCounterSliderTrigger.name = "KoseiHelper/AudioProgressToCounterSliderTrigger"
AudioProgressToCounterSliderTrigger.category = "audio"
AudioProgressToCounterSliderTrigger.placements = {
    name = "AudioProgressToCounterSliderTrigger",
    data = {
		triggerMode = "OnStay",
		onlyOnce = false,
		flag = "",
		counterName = "",
		sliderName = "",
		audioEvent = "event:/none",
		audioType = "Music"
    }
}

AudioProgressToCounterSliderTrigger.fieldOrder =
{
	"x",
	"y",
	"width",
	"height",
	"triggerMode",
	"flag",
	"audioType",
	"audioEvent",
	"counterName",
	"sliderName",
	"onlyOnce"
}

AudioProgressToCounterSliderTrigger.fieldInformation = function (entity) return {
	triggerMode = {
		options = {
		"OnEnter",
		"OnLeave",
		"OnStay"
		},
		editable = false
	},
	audioType = {
		options = {
		"Music",
		"Ambience",
		"Sound"
		},
		editable = false
	}
}
end

return AudioProgressToCounterSliderTrigger