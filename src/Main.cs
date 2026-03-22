using MegaCrit.Sts2.Core.Modding;
using System;

[ModInitializer("Initialize")]
public static class Main {

  public static void Initialize() {
    Log.debug($"Mod ID: {Consts.modId}; Version: 0.1.0");

    try {
      BashPatch.applyPatch();
      BreakPatch.applyPatch();
      TwinStrikePatch.applyPatch();
      FightMePatch.applyPatch();
      DominatePatch.applyPatch();

      // This must be placed at the end.
      LocalizationPatch.applyPatch();

      Log.debug($"{Consts.modId}: patch success");
    } catch (Exception ex) {
      Log.debug($"{Consts.modId}: patch failed, exception: {ex}");
    }
  }

}
