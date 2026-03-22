using System.Reflection;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

public static class TwinStrikePatch {

  public static void applyPatch() {
    var harmony = new Harmony(Consts.modId);

    MethodInfo target = Reflect.findCanonicalVars(typeof(TwinStrike));
    MethodInfo prefix = typeof(TwinStrikePatch).GetMethod(
      "prefix", Consts.flags
    )!;

    harmony.Patch(target, prefix: prefix);
    Log.debug("Twin strike patch done.");
  }

  static bool prefix(ref IEnumerable<DynamicVar> __result) {
    __result = new List<DynamicVar> { new DamageVar(6m, ValueProp.Move) };
    return false;
  }

}
