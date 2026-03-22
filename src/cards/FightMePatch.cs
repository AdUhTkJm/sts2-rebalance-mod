using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

public static class FightMePatch {

  public static void applyPatch() {
    var harmony = new Harmony(Consts.modId);

    // We're patching:
    //  public FightMe(): base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy, true)
    // Here 2 is the cost. We reduce it to 1.
    ConstructorInfo ctor = typeof(FightMe).GetConstructor(
      BindingFlags.Instance | BindingFlags.Public,
      null, System.Type.EmptyTypes, null
    )!;
    if (ctor == null) {
      Log.debug("FightMe.<ctor>() not found!");
      return;
    }

    MethodInfo transpiler = typeof(FightMePatch).GetMethod("ctorTranspiler", BindingFlags.Static | BindingFlags.NonPublic)!;

    harmony.Patch(ctor, transpiler: transpiler);

    // We must also patch the numbers.
    MethodInfo target = AccessTools.Method(typeof(FightMe), "get_CanonicalVars");
    if (target == null) {
      Log.debug("FightMe.get_CanonicalVars() not found!");
      return;
    }

    MethodInfo prefix = typeof(FightMePatch).GetMethod("prefix", BindingFlags.Static | BindingFlags.NonPublic)!;
    
    harmony.Patch(target, prefix: prefix);

    Log.debug("Fight Me patch done.");
  }

  static IEnumerable<CodeInstruction> ctorTranspiler(IEnumerable<CodeInstruction> instructions) {
    foreach (var instr in instructions) {
      if (instr.opcode == OpCodes.Ldc_I4_2)
        instr.opcode = OpCodes.Ldc_I4_1;
      yield return instr;
    }
  }

  static bool prefix(ref IEnumerable<DynamicVar> __result) {
    __result = new DynamicVar[] {
    	new DamageVar(4m, ValueProp.Move),
    	new RepeatVar(2),
    	new PowerVar<StrengthPower>(2m),
    	new DynamicVar("EnemyStrength", 1m)
    };
    return false;
  }

}
