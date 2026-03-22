using System.Reflection;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

public static class TwinStrikePatch {

  public static void applyPatch() {
    var harmony = new Harmony(Consts.modId);

    MethodInfo target = AccessTools.Method(typeof(TwinStrike), "get_CanonicalVars");
    if (target == null) {
      Log.debug("TwinStrike.get_CanonicalVars() not found!");
      return;
    }

    MethodInfo prefix = typeof(TwinStrikePatch).GetMethod(
      "prefix", BindingFlags.Static | BindingFlags.NonPublic
    )!;

    harmony.Patch(target, prefix: prefix);
    Log.debug("Twin strike patch done.");
  }

  static bool prefix(ref IEnumerable<DynamicVar> __result) {
    __result = new List<DynamicVar> { new DamageVar(6m, ValueProp.Move) };
    return false;
  }

}
