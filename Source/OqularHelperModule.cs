using System;
using System.Collections.Generic;
using System.Linq;
using Celeste.Mod.OqularHelper.Entities;
using Microsoft.Xna.Framework;
using Monocle;
using Celeste;

namespace Celeste.Mod.OqularHelper;

public class OqularHelperModule : EverestModule {
    private static float trailTimer;
    private static bool wasOnWall;
    private static bool wasInAir;

    public static OqularHelperModule Instance { get; private set; }

	public override Type SettingsType => typeof(OqularHelperModuleSettings);
	public static OqularHelperModuleSettings Settings => (OqularHelperModuleSettings) Instance._Settings;

	public override Type SessionType => typeof(OqularHelperModuleSession);
	public static OqularHelperModuleSession Session => (OqularHelperModuleSession) Instance._Session;

	public override Type SaveDataType => typeof(OqularHelperModuleSaveData);
	public static OqularHelperModuleSaveData SaveData => (OqularHelperModuleSaveData) Instance._SaveData;

    public static CurrentLaunchRefillTypes CurrentLaunchRefill { get; set; }
	= CurrentLaunchRefillTypes.none;

    public enum CurrentLaunchRefillTypes
	{
		both,
		onlyx,
		onlyy,
		none,
	}

	public OqularHelperModule() {
	Instance = this;
#if DEBUG
	// debug builds use verbose logging
	Logger.SetLogLevel(nameof(OqularHelperModule), LogLevel.Verbose);
#else
	// release builds use info logging to reduce spam in log files
	Logger.SetLogLevel(nameof(OqularHelperModule), LogLevel.Info);
#endif
	}

	public override void Load()
	{
		On.Celeste.Player.Update += OnPlayerUpdate;
		On.Celeste.Player.Added += OnPlayerAdded;
	}

    public override void Unload() {
		On.Celeste.Player.Update -= OnPlayerUpdate;
		On.Celeste.Player.Added -= OnPlayerAdded;
	}

    private static void OnPlayerAdded(On.Celeste.Player.orig_Added orig, Player self, Scene scene)
    {
        orig(self, scene);
		CurrentLaunchRefill = CurrentLaunchRefillTypes.none;
    }

    private static void OnPlayerUpdate(On.Celeste.Player.orig_Update orig, Player self)
	{
		orig(self);
		if (CurrentLaunchRefill != CurrentLaunchRefillTypes.none)
		{
			trailTimer -= Engine.DeltaTime;
			if (trailTimer <= 0f)
			{
				TrailManager.Add(self, Color.OrangeRed, 1f);
				trailTimer = 0.1f;
			}

			bool inAir = !self.OnGround();
			bool onWall = self.ClimbCheck(-1) || self.ClimbCheck(1);
			bool jumpPressed = Input.Jump.Pressed;

			if (inAir && wasInAir && !wasOnWall && jumpPressed && self.StateMachine.State != 14) {
				Input.Jump.ConsumePress();

				Vector2 dir = Input.LastAim.Round();

				if (CurrentLaunchRefill == CurrentLaunchRefillTypes.onlyx)
				{
					dir.Y = 0;
				}
				else if (CurrentLaunchRefill == CurrentLaunchRefillTypes.onlyy)
				{
					dir.X = 0;
					if (dir.Y == 0) dir.Y = -1;
				}

				self.ExplodeLaunch(
					self.Center - dir, false, false
				);

				self.SceneAs<Level>().ParticlesFG.Emit(LaunchRefill.P_explode, 8, self.Position, Vector2.One, dir.Angle());
				Audio.Play("event:/game/04_cliffside/greenbooster_dash", self.Position);

				CurrentLaunchRefill = CurrentLaunchRefillTypes.none;
			}

			wasOnWall = onWall;
			wasInAir = inAir;
		}
	}
}