using MegaCrit.Sts2.Core.Modding;
using System;

[ModInitializer("Initialize")]
public static class Main {

  public static void Initialize() {
    Log.debug($"Mod ID: {Consts.modId}; Version: 0.1.0");

    try {
      // Ironclad cards.
      BashPatch.applyPatch();
      BloodWallPatch.applyPatch();
      BreakPatch.applyPatch();
      CinderPatch.applyPatch();
      DemonFormPatch.applyPatch();
      DismantlePatch.applyPatch();
      DominatePatch.applyPatch();
      FightMePatch.applyPatch();
      HemokinesisPatch.applyPatch();
      SetupStrikePatch.applyPatch();
      TwinStrikePatch.applyPatch();

      // This must be placed at the end.
      LocalizationPatch.applyPatch();

      Log.debug($"{Consts.modId}: patch success");
    } catch (Exception ex) {
      Log.debug($"{Consts.modId}: patch failed, exception: {ex}");
    }
  }

}
