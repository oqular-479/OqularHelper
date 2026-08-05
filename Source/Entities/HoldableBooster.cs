using Microsoft.Xna.Framework;
using Monocle;
using Celeste.Mod.Entities;
using Celeste;

namespace Celeste.Mod.OqularHelper.Entities;

[CustomEntity("OqularHelper/HoldableBooster")]
public class HoldableBooster : Actor {
    public Holdable Hold;

    private Sprite sprite;
    private Vector2 speed;
    private float noGravityTimer;
    private bool onGround;

    public HoldableBooster(EntityData data, Vector2 offset)
        : this(data.Position + offset) {
    }

    public HoldableBooster(Vector2 position) : base(position) {
        Collider = new Hitbox(12f, 12f, -6f, -6f);

        sprite = new Sprite(GFX.Game, "objects/OqularHelper/HoldableBooster/");
        Add(sprite);
        sprite.AddLoop("idle", "idle", 0.1f);
        sprite.Play("idle");
        sprite.CenterOrigin();

        Add(Hold = new Holdable());
        Hold.PickupCollider = new Hitbox(20f, 20f, -10f, -10f);
        Hold.OnPickup = OnPickup;
        Hold.OnRelease = OnRelease;
        Hold.SpeedGetter = () => speed;
        Hold.DangerousCheck = (player) => false;
    }

    private void OnPickup() {
        speed = Vector2.Zero;
        AddTag(Tags.Persistent);
    }

    private void OnRelease(Vector2 force) {
        RemoveTag(Tags.Persistent);

        SceneAs<Level>().Add(new Booster(Position, false));
        RemoveSelf();
    }

    public override void Update() {
        base.Update();

        if (!Hold.IsHeld) {
            // Apply gravity when not being carried
            if (noGravityTimer > 0f) {
                noGravityTimer -= Engine.DeltaTime;
            } else if (!onGround) {
                speed.Y = Calc.Approach(speed.Y, 160f, 400f * Engine.DeltaTime);
            }

            speed.X = Calc.Approach(speed.X, 0f, 200f * Engine.DeltaTime);

            MoveH(speed.X * Engine.DeltaTime, OnCollideH);
            MoveV(speed.Y * Engine.DeltaTime, OnCollideV);

            onGround = OnGround();
        }
    }

    private void OnCollideH(CollisionData data) {
        speed.X *= -0.4f;
    }

    private void OnCollideV(CollisionData data) {
        if (speed.Y > 0f) {
            onGround = true;
        }
        speed.Y = 0f;
    }
}
