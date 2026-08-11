local LaunchRefill = {
    name = "OqularHelper/LaunchRefill",
    depth = -1500,
    fieldInformation = {
		oneUse = { fieldType = "boolean" },
        axis = {
            options = {
                {"Both", "both"},
                {"Only X", "onlyx"},
                {"Only Y", "onlyy"}
            },
            editable = false,
        },
	},
    texture = "objects/OqularHelper/LaunchRefill/both/both00",
    placements = {
        {
            name = "Launch Refill (Both)",
            data = { oneUse = false, axis = "both" }
        },
        {
            name = "Launch Refill (Only X)",
            data = { oneUse = false, axis = "onlyx" }
        },
        {
            name = "Launch Refill (Only Y)",
            data = { oneUse = false, axis = "onlyy" }
        },
    }
}

return LaunchRefill