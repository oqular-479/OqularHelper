using System;
using System.Collections;
using Celeste.Mod.Entities;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.OqularHelper.Entities;

[CustomEntity("OqularHelper/LaunchRefill")]
[TrackedAs(typeof(Refill))]

public class LaunchRefill : Entity {
    private enum Axis
    {
        both,
        onlyx,
        onlyy
    }
    private Axis axis;
	private bool collected = false;
	private Sprite sprite;
	private float randomAnimDelay;
	private bool woobling;
	private float wooble_strenght;
	private BloomPoint bloom;
	private bool OneUse;

	private static readonly ParticleType P_Shatter = new ParticleType(Refill.P_Shatter) { Color = Color.OrangeRed };
	private static readonly ParticleType P_Glow = new ParticleType(Refill.P_Glow) { Color = Color.OrangeRed, Color2 = Color.Orange };
	private static readonly ParticleType P_Regen = new ParticleType(Refill.P_Regen) { Color = Color.OrangeRed, Color2 = Color.Orange };
    public static readonly ParticleType P_explode = new ParticleType {
		Source = GFX.Game["particles/feather"],
		Color = Color.OrangeRed,
		Color2 = Color.Orange,
		ColorMode = ParticleType.ColorModes.Choose,
		FadeMode = ParticleType.FadeModes.Late,
		Size = 1.5f,
		SizeRange = 0.2f,
		SpeedMin = -40f,
		SpeedMax = -80f,
		SpeedMultiplier = 0.8f,
		Acceleration = Vector2.Zero,
		LifeMin = 0.3f,
		LifeMax = 0.5f,
		Direction = (float)Math.PI * 0.5f,
		DirectionRange = (float)Math.PI * 0.5f,
		RotationMode = ParticleType.RotationModes.Random,
		SpinMin = 0f,
		SpinMax = 0f,
	};

	public LaunchRefill(EntityData data, Vector2 offset)
		: base(data.Position + offset) {
        axis = data.Enum("axis", Axis.both);
		OneUse = data.Bool("oneUse", false);

		sprite = GFX.SpriteBank.Create("LaunchRefill");
		Add(sprite);
        sprite.CenterOrigin();
		sprite.Play(axis.ToString());


		bloom = new BloomPoint(0.8f, 16f);
		Add(bloom);
		Add(new VertexLight(Color.White, 1f, 16, 32));
		randomAnimDelay = Calc.Random.Range(10f, 100f);

		Collider = new Hitbox(12, 12, -6, -6);
		Add(new PlayerCollider(OnPlayer));
	}

	private void OnPlayer(Player player) {
		if (collected)
			return;

		collected = true;
		SceneAs<Level>().Shake(0.1f);
        SceneAs<Level>().ParticlesFG.Emit(P_Shatter, 4, Position, Vector2.Zero, (float)Math.PI);
        SceneAs<Level>().ParticlesFG.Emit(P_Shatter, 4, Position, Vector2.Zero, (float)Math.PI * 2f);

		Audio.Play("event:/game/general/diamond_touch");

		Collidable = false;
		Celeste.Freeze(0.07f);

        if (axis == Axis.both)
            OqularHelperModule.CurrentLaunchRefill
            = OqularHelperModule.CurrentLaunchRefillTypes.both;
        else if (axis == Axis.onlyx)
            OqularHelperModule.CurrentLaunchRefill
            = OqularHelperModule.CurrentLaunchRefillTypes.onlyx;
        else
            OqularHelperModule.CurrentLaunchRefill
            = OqularHelperModule.CurrentLaunchRefillTypes.onlyy;

		if (OneUse) RemoveSelf();
		else Add(new Coroutine(RegenCoroutine()));
	}

	private float t;
	public override void Update() {
		base.Update();
		t += Engine.DeltaTime;

		if (!collected)
		{
			SceneAs<Level>().ParticlesBG.Emit(P_Glow, 1, Position, Vector2.One * 8f);
			sprite.Y = (float)Math.Sin(t * 4 + randomAnimDelay);
		}
		if (woobling)
		{
			sprite.Scale.X = 1 + (float)Math.Sin(t * 20) * wooble_strenght;
			sprite.Scale.Y = 1 + (float)Math.Cos(t * 20) * wooble_strenght;
			wooble_strenght -= Engine.DeltaTime * 0.3f;
			if (wooble_strenght < 0) wooble_strenght = 0;
		} else sprite.Scale = Vector2.One;
	}

    public override void Render()
	{
		if (!collected)
			sprite.DrawOutline();
		base.Render();
	}

	private IEnumerator RegenCoroutine() {
		sprite.Play(axis.ToString()+"empty");
		sprite.Y = 0;
		Remove(bloom);

		yield return 3f;

		Add(bloom);
		sprite.Play(axis.ToString());
		collected = false;
		Collidable = true;

		woobling = true;
		wooble_strenght = 0.2f;
		SceneAs<Level>().ParticlesFG.Emit(P_Regen, 16, Position, Vector2.One * 3f);
		yield return 1f;
		woobling = false;
    }
}
