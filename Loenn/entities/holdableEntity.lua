local HoldableEntity = {
    name = "OqularHelper/HoldableEntity",
    depth = -1500,
    fieldInformation = {
		breakOnSolid = { fieldType = "boolean" },
		oneUse = { fieldType = "boolean" },
		bubble = { fieldType = "boolean" },
		eater = { fieldType = "boolean" },
	},
    texture = "objects/OqularHelper/holdableEntity/idle00",
    placements = {
        {
            name = "Holdable Entity",
            data = {breakOnSolid = false, oneUse = false, bubble = false, eater = false}
        },
        {
            name = "Holdable Entity (One use)",
            data = {breakOnSolid = false, oneUse = true, bubble = false, eater = false}
        },
        {
            name = "Holdable Entity (Break on solid)",
            data = {breakOnSolid = true, oneUse = false, bubble = false, eater = false}
        },
        {
            name = "Holdable Entity (Break on solid, One use)",
            data = {breakOnSolid = true, oneUse = true, bubble = false, eater = false}
        },
    },
}

return HoldableEntity