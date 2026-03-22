using System.Reflection;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

public static class HemokinesisPatch {

  public static void applyPatch() {
    var harmony = new Harmony(Consts.modId);

    MethodInfo target = Reflect.findCanonicalVars(typeof(Hemokinesis));
    MethodInfo prefix = typeof(HemokinesisPatch).GetMethod("prefix", Consts.flags)!;

    harmony.Patch(target, prefix: prefix);
    Log.debug("Hemokinesis patch done.");
  }

  static bool prefix(ref IEnumerable<DynamicVar> __result) {
    __result = new DynamicVar[] {
      new HpLossVar(2m),
      new DamageVar(15m, ValueProp.Move)
    };
    return false;
  }

}
