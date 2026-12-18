local EditAudioTimelineTrigger = {}

EditAudioTimelineTrigger.name = "KoseiHelper/EditAudioTimelineTrigger"
EditAudioTimelineTrigger.category = "audio"
EditAudioTimelineTrigger.placements = {
    name = "EditAudioTimelineTrigger",
    data = {
		triggerMode = "OnEnter",
		onlyOnce = false,
		flag = "",
		audioEvent = "event:/none",
		audioType = "Music",
		timeline = 0,
		interval = 1000,
		pauseUpdate = false
    }
}

EditAudioTimelineTrigger.fieldOrder =
{
	"x",
	"y",
	"width",
	"height",
	"triggerMode",
	"flag",
	"audioType",
	"audioEvent",
	"timeline",
	"interval",
	"pauseUpdate",
	"onlyOnce"
}

EditAudioTimelineTrigger.fieldInformation = function (entity) return {
	triggerMode = {
		options = {
		"OnEnter",
		"OnLeave",
		"OnStay",
		"OnInterval"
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
	},
	timeline = {
		fieldType = "integer",
		minimumValue = 0
	},
	interval = {
		fieldType = "integer",
		minimumValue = 0
	}
}
end

function EditAudioTimelineTrigger.ignoredFields(entity)
	local ignored = {
	"_name",
	"_id",
	"interval"
	}
    local function doNotIgnore(value)
        for i = #ignored, 1, -1 do
            if ignored[i] == value then
                table.remove(ignored, i)
                return
            end
        end
    end

	if entity.triggerMode == "OnInterval" then
		doNotIgnore("interval")
	end
	return ignored
end

return EditAudioTimelineTrigger