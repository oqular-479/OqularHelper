local drawableSprite = require("structs.drawable_sprite")

local HoldableEntity = {
    name = "OqularHelper/HoldableEntity",
    depth = -1500,
    fieldInformation = {
		breakOnSolid = { fieldType = "boolean" },
		oneUse = { fieldType = "boolean" },
		bubble = { fieldType = "boolean" },
		eater = { fieldType = "boolean" },
		infinite = { fieldType = "boolean" },
	},
    texture = "objects/OqularHelper/holdableEntity/idle00",
    placements = {
        {
            name = "Holdable Entity",
            data = {breakOnSolid = false, oneUse = false, bubble = false, eater = false, infinite = false}
        },
        {
            name = "Holdable Entity (One use)",
            data = {breakOnSolid = false, oneUse = true, bubble = false, eater = false, infinite = false}
        },
        {
            name = "Holdable Entity (Break on solid)",
            data = {breakOnSolid = true, oneUse = false, bubble = false, eater = false, infinite = false}
        },
        {
            name = "Holdable Entity (Break on solid, One use)",
            data = {breakOnSolid = true, oneUse = true, bubble = false, eater = false, infinite = false}
        },
    },
}

function HoldableEntity.sprite(room, entity)
	local sprite

	if entity.breakOnSolid then
        sprite = drawableSprite.fromTexture("objects/OqularHelper/holdableEntity/inverse00", entity)
    else
        sprite = drawableSprite.fromTexture("objects/OqularHelper/holdableEntity/idle00", entity)
	end

	if entity.infinite then
		sprite.color = {1.0, 0.05, 1.0, 1.0}
	elseif entity.eater then
		sprite.color = {0.03, 1.0, 1.0, 1.0}
	elseif entity.oneUse then
		sprite.color = {0.22, 0.63, 0.26, 1.0}
    else
		sprite.color = {1.0, 0.76, 0.12, 1.0}
	end

	return sprite
end

return HoldableEntity