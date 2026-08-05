using System;
using System.Collections.Generic;
using System.Linq;
using Celeste.Mod.OqularHelper.Entities;
using Microsoft.Xna.Framework;

namespace Celeste.Mod.OqularHelper;

public class OqularHelperModule : EverestModule {
    public static OqularHelperModule Instance { get; private set; }

    public override Type SettingsType => typeof(OqularHelperModuleSettings);
    public static OqularHelperModuleSettings Settings => (OqularHelperModuleSettings) Instance._Settings;

    public override Type SessionType => typeof(OqularHelperModuleSession);
    public static OqularHelperModuleSession Session => (OqularHelperModuleSession) Instance._Session;

    public override Type SaveDataType => typeof(OqularHelperModuleSaveData);
    public static OqularHelperModuleSaveData SaveData => (OqularHelperModuleSaveData) Instance._SaveData;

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

	public override void Load() {
	}

	public override void Unload() {
	}
}