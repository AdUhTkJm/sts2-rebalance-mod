using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

public static class SetupStrikePatch {

  public static void applyPatch() {
    var harmony = new Harmony(Consts.modId);

    MethodInfo target = Reflect.findOnPlay(typeof(SetupStrike));
    MethodInfo prefix = typeof(SetupStrikePatch).GetMethod("prefix", Consts.flags)!;
    harmony.Patch(target, prefix: prefix);

    Consts.registerZhsText("SETUP_STRIKE.description",
      "在本回合获得{StrengthPower:diff()}层[gold]力量[/gold]。\n造成{Damage:diff()}点伤害。"
    );
    Consts.registerEngText("SETUP_STRIKE.description",
      "Gain {StrengthPower:diff()} [gold]Strength[/gold] this turn.\nDeal {Damage:diff()} damage."
    );
    Log.debug("Setup Strike patch done.");
  }

  static bool prefix(SetupStrike __instance, ref Task __result, PlayerChoiceContext choiceContext, CardPlay cardPlay) {
    __result = patchedOnPlay(__instance, choiceContext, cardPlay);
    return false;
  }

  static async Task patchedOnPlay(SetupStrike self, PlayerChoiceContext choiceContext, CardPlay cardPlay) {
    await PowerCmd.Apply<SetupStrikePower>(self.Owner.Creature, self.DynamicVars.Strength.BaseValue, self.Owner.Creature, self, false);
    await DamageCmd.Attack(self.DynamicVars.Damage.BaseValue).FromCard(self).Targeting(cardPlay.Target!)
      .WithHitFx("vfx/vfx_attack_slash", null, null)
      .Execute(choiceContext);
  }

}
