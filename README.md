# OqularHelper

Have fun with this poorly programmed entity (yes there is only one)

## Holdable Entity

If you want to see this entity in video [click here](https://youtu.be/arlUDhW6r_0).

A holdable that can store any entity that is colliding with it when the room is loaded, then you can break the holdable to free the entities that were contained.

Warning: The holdable entity only allows entities with a constructor wich only requires the EntityData and the Offset, the majority of the entities are like this, but other entities will cause a crash when being summoned.

Current list of supported entities with different constructor:
- Spikes
- Spring

By default the holdable will summon his entities when released, but with the option *break on solid* the entities will be summoned when the holdable collides with any solid entity, this also will flip the sprite.

Another option is *One use*, having it will destroy the holdable once it summons an entity, and it also will change the holdable color to green.

With the *infinite* option you could summon the contained entities as much as you want, also changing the color of the holdable to fuchsia.

And finally the *eater* option, with this enabled, the entities that are inside the holdable when loaded they won't be able to be summoned, instead they'll act as a filter, and when the holdable is released it will try to capture any entity in the filter. Once it has at least one entity to summon it'll act as a normal holdable. This option will change the color to cyan.

Even if it's possible, you shouldn't enable one of the 3 options mentioned before at the same time.

## Launch Refill

A refill that gives you the ability of launching yourself at any direction when you press jump in the air.

You will be still able to dash normaly, because the launch is triggered with the jump button.

You can set it as *One Use* and it will dissapear when you touch it and never come back.

Also, with the options *Only X* and *Only Y* you can set wich directions is the player allowed to be launched.