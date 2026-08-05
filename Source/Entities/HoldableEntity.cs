using Microsoft.Xna.Framework;
using Monocle;
using Celeste.Mod.Entities;
using Celeste;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System;
using MonoMod.Utils;

namespace Celeste.Mod.OqularHelper.Entities;

[CustomEntity("OqularHelper/HoldableEntity")]
public class HoldableEntity : Actor {
	public Holdable Hold;
	private Sprite sprite;
	private Vector2 speed;
	private float noGravityTimer;
	private bool onGround;
	private List<Entity> allHits = new List<Entity>();
	private Dictionary<Entity, EntityData> allHitsData = new Dictionary<Entity, EntityData>();
	private Dictionary<Entity, Vector2> allHitsOrig = new Dictionary<Entity, Vector2>();
	private Dictionary<Entity, Vector2> allHitsDist = new Dictionary<Entity, Vector2>();
	private List<Entity> allHitsEaten = new();
	private bool breakOnWalls;
	private bool oneUse;
	private bool bubble;
	private bool canSummon = false;
	private bool hadPickup;
    private float trailTimer;
	private bool eater;
	private List<Type> EdibleTypes = new();

    public HoldableEntity(EntityData data, Vector2 offset)
		: this(data.Position + offset)
	{
		breakOnWalls = data.Bool("breakOnSolid", false);
		oneUse = data.Bool("oneUse", false);
		bubble = data.Bool("bubble", false);
		eater = data.Bool("eater", false);
	}

	public HoldableEntity(Vector2 position) : base(position) {
		Collider = new Hitbox(20f, 20f, -10f, -10f);

		sprite = new Sprite(GFX.Game, "objects/OqularHelper/HoldableEntity/");
		Add(sprite);

		Add(Hold = new Holdable());
		Hold.PickupCollider = new Hitbox(20f, 20f, -10f, -10f);
		Hold.OnPickup = OnPickup;
		Hold.OnRelease = OnRelease;
		Hold.OnHitSpring = OnSpring;
		Hold.SpeedGetter = () => speed;
		Hold.DangerousCheck = (player) => false;
		Depth = -8500;
	}

    private bool OnSpring(Spring spring)
    {
		if (spring.Orientation == Spring.Orientations.Floor)
		{
			speed.Y = -200f;
			noGravityTimer = 0.1f;
		}
        return true;
    }

    public override void Awake(Scene scene)
	{
		if (breakOnWalls)
		{
			sprite.AddLoop("breakable", "breakable", 0.1f);
			sprite.Play("breakable");	
		} else
		{
			sprite.AddLoop("idle", "idle", 0.1f);
			sprite.Play("idle");
		}
		sprite.CenterOrigin();

		base.Awake(scene);
		foreach (Entity entity in Scene.Entities) {
			if (entity != this
				&& !(entity is Player)
				&& !(entity is SolidTiles)
				&& CollideCheck(entity)
			) {
				allHits.Add(entity);
				allHitsData.Add(entity, entity.SourceData);
				allHitsDist.Add(entity, entity.Position - Position);
				allHitsOrig.Add(entity, entity.Position);
				entity.Collidable = false;
				entity.Active = false;
				entity.Depth = -7000;

				if (eater)
				{
					EdibleTypes.Add(entity.GetType());
					Sprite spr = entity.Get<Sprite>();
					if (spr != null) spr.Color = Color.White * 0.25f;
				}
			}
		}
	}

	private void OnPickup() {
		speed = Vector2.Zero;
		sprite.Position = new Vector2(0, -10);
		hadPickup = true;
		foreach (Entity entity in allHits)
		{
			entity.Depth = 1000;
		}
	}

	public override void Removed(Scene scene) {
		base.Removed(scene);
		foreach (Entity entity in allHits) {
			if (entity.Scene != null) {
				entity.Position = allHitsOrig[entity];
			}
		}
		allHits.Clear();
		allHitsData.Clear();
		allHitsDist.Clear();
		allHitsOrig.Clear();
	}

	private void SummonEntitites()
	{
		foreach (Entity entity in allHits)
		{   
			if (eater && !allHitsEaten.Contains(entity)) return;

			if (!eater) entity.RemoveSelf();

			Entity newEntity = null;
			entity.Visible = false;

            EntityData newEntityData = new EntityData
            {
                ID = allHitsData[entity].ID,
                Name = allHitsData[entity].Name,
                Values = allHitsData[entity].Values,
                Nodes = allHitsData[entity].Nodes,
                Level = allHitsData[entity].Level,
                Width = allHitsData[entity].Width,
                Height = allHitsData[entity].Height,
                Origin = Position + allHitsDist[entity],
                Position = Position + allHitsDist[entity]
            };

            if (entity is Spikes spikes) {
				newEntity = new Spikes(
					spikes.Position,
					spikes.size,
					spikes.Direction,
					allHitsData[entity].Attr("type", "default")
				);
			} else
			{
				newEntity = (Entity)Activator.CreateInstance(
					entity.GetType(),
					newEntityData,
					Vector2.Zero
				);
			}

			if (eater) allHitsEaten.Remove(entity);
			SceneAs<Level>().Add(newEntity);
			entity.Visible = true;

			if (eater)
			{
				EdibleTypes.Add(entity.GetType());
				Sprite spr = entity.Get<Sprite>();
				if (spr != null) spr.Color = Color.White * 0.25f;
			}
		}
		if (!eater) allHits.Clear();
	}

	private void OnRelease(Vector2 force) {
		sprite.Position = Vector2.Zero;
		canSummon = true;

		if (!breakOnWalls) SummonEntitites();
		if (oneUse) RemoveSelf();
 
		if (force.X != 0f && force.Y == 0f) {
			force.Y = -0.4f;
		}

		speed = force * 200f;

		if (speed != Vector2.Zero) {
			noGravityTimer = 0.1f;
		}
	}

    public override void Render()
    {
		if (oneUse) sprite.DrawOutline(Color.IndianRed);
		else sprite.DrawOutline(Color.Black);
        base.Render();
    }

	public override void Update() {
		base.Update();

		foreach (TouchSwitch touchSwitch in Scene.Tracker.GetEntities<TouchSwitch>()) {
			if (CollideCheck(touchSwitch)) {
				touchSwitch.TurnOn();
			}
		}

		if (canSummon) {
			foreach (Entity entity in Scene.Entities) {
				if (EdibleTypes.Contains(entity.GetType()) && CollideCheck(entity))
				{
					foreach (Entity hit in allHits) {
						if (hit.GetType() == entity.GetType()) {
							if (!allHitsEaten.Contains(hit))
							{
								entity.RemoveSelf();
								Sprite spr = hit.Get<Sprite>();
								if (spr != null) spr.Color = Color.White;
								allHitsEaten.Add(hit);
								canSummon = false;
							}
						}
					}
				}
			}
		}

		if (!Hold.IsHeld) {
			if (noGravityTimer > 0f) {
				noGravityTimer -= Engine.DeltaTime;
			} else if (!onGround) {
				if (bubble && !hadPickup) return;
				speed.Y = Calc.Approach(speed.Y, 160f, 400f * Engine.DeltaTime);
			}

			foreach (Entity e in Scene.Entities) {
				if (e is Spring spring && CollideCheck(spring)) {
					if (spring.Orientation == Spring.Orientations.Floor) {
						speed.Y = -200f;
						noGravityTimer = 0.1f;
						spring.BounceAnimate();
					} else if (spring.Orientation == Spring.Orientations.WallLeft) {
						speed.X = 200f;
						noGravityTimer = 0.1f;
						spring.BounceAnimate();
					} else if (spring.Orientation == Spring.Orientations.WallRight) {
						speed.X = -200f;
						noGravityTimer = 0.1f;
						spring.BounceAnimate();
					}
				}
			}

			speed.X = Calc.Approach(speed.X, 0f, 200f * Engine.DeltaTime);

			MoveH(speed.X * Engine.DeltaTime, OnCollideH);
			MoveV(speed.Y * Engine.DeltaTime, OnCollideV);

			onGround = OnGround();
		}

		trailTimer -= Engine.DeltaTime;
		if ((breakOnWalls || eater) && canSummon)
			if (trailTimer <= 0f) TrailManager.Add(this, Color.Cyan, 0.5f);
		if (eater && !canSummon)
			if (trailTimer <= 0f) TrailManager.Add(this, Color.Gray, 0.5f);

		if (trailTimer <= 0f)
			trailTimer = 0.1f;

		foreach (Entity entity in allHits)
		{
			Vector2 newPos = Position + allHitsDist[entity];
			if (Hold.IsHeld) newPos.Y -= 10;

			entity.Position = newPos;

			if (entity.Get<Sprite>() != null)
				entity.Get<Sprite>().Position = Vector2.Zero;
		}
	}

	private void OnCollideH(CollisionData data) {
		speed.X *= -0.4f;
		if (breakOnWalls && canSummon) SummonEntitites();

		canSummon = false;
	}

	private void OnCollideV(CollisionData data) {
		if (breakOnWalls && canSummon) SummonEntitites();
		if (speed.Y > 0f) {
			onGround = true;
		}
		canSummon = false;
		speed.Y = 0f;
	}
}
