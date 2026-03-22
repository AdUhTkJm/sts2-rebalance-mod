using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

public static class DemonFormPatch {

  public static void applyPatch() {
    var harmony = new Harmony(Consts.modId);

    MethodInfo vars = Reflect.findCanonicalVars(typeof(DemonForm));
    MethodInfo varsPrefix = typeof(DemonFormPatch).GetMethod("varsPrefix", Consts.flags)!;
    harmony.Patch(vars, prefix: varsPrefix);

    MethodInfo target = Reflect.findOnPlay(typeof(DemonForm));
    MethodInfo prefix = typeof(DemonFormPatch).GetMethod("prefix", Consts.flags)!;
    harmony.Patch(target, prefix: prefix);

    MethodInfo upgrade = Reflect.findOnUpgrade(typeof(DemonForm));
    MethodInfo upgradePrefix = typeof(DemonFormPatch).GetMethod("upgradePrefix", Consts.flags)!;
    harmony.Patch(upgrade, prefix: upgradePrefix);

    // Register translation.
    Consts.registerZhsText("DEMON_FORM.description",
      "获得 {StrengthPower:diff()} 层[gold]力量[/gold]。你的回合结束时，失去 {DemonFormPower:diff()} 层[gold]力量[/gold]。"
    );
    Consts.registerEngText("DEMON_FORM.description",
      "Gain {StrengthPower:diff()} [gold]Strength[/gold].\nAt the start of your turn, lose {DemonFormPower:diff()} strength."
    );
    Log.debug("Demon form patch done.");
  }

  static bool prefix(DemonForm __instance, ref Task __result, PlayerChoiceContext choiceContext, CardPlay cardPlay) {
    __result = patchedOnPlay(__instance, choiceContext, cardPlay);
    return false;
  }

  static bool varsPrefix(ref IEnumerable<DynamicVar> __result) {
    __result = new DynamicVar[] {
      new PowerVar<StrengthPower>(10m),
      new PowerVar<DemonFormPower>(2m)
    };
    return false;
  }

  static async Task patchedOnPlay(DemonForm self, PlayerChoiceContext ctx, CardPlay cardPlay) {
    await CreatureCmd.TriggerAnim(self.Owner.Creature, "Cast", self.Owner.Character.CastAnimDelay);
    await PowerCmd.Apply<StrengthPower>(
      self.Owner.Creature,
      self.DynamicVars["StrengthPower"].BaseValue,
      self.Owner.Creature,
      self, false
    );
    await PowerCmd.Apply<DemonFormPower>(
      self.Owner.Creature, 
      -self.DynamicVars["DemonFormPower"].BaseValue,
      self.Owner.Creature,
      self, false
    );
  }

  static bool upgradePrefix(DemonForm __instance) {
    __instance.EnergyCost.UpgradeBy(-1);
    return false;
  }

}
