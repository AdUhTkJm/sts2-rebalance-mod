using System;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

public static class BreakPatch {

  public static void applyPatch() {
    var harmony = new Harmony(Consts.modId);

    MethodInfo target = AccessTools.Method(
      typeof(Break), "OnPlay", new Type[] { typeof(PlayerChoiceContext), typeof(CardPlay) }
    );
    if (target == null) {
      Log.debug("Break.OnPlay() not found!");
      return;
    }

    MethodInfo prefix = typeof(BreakPatch).GetMethod("prefix", BindingFlags.Static | BindingFlags.NonPublic)!;

    harmony.Patch(target, prefix: prefix);

    // Register translation.
    Consts.registerZhsText("BREAK.description",
      "给予{VulnerablePower:diff()}层[gold]易伤[/gold]。\n造成{Damage:diff()}点伤害。"
    );
    Consts.registerEngText("BREAK.description",
      "Apply {VulnerablePower:diff()} [gold]Vulnerable[/gold].\nDeal {Damage:diff()} damage."
    );
    Log.debug("Break patch done.");
  }

  static bool prefix(Bash __instance, ref Task __result, PlayerChoiceContext choiceContext, CardPlay cardPlay) {
    __result = patchedOnPlay(__instance, choiceContext, cardPlay);
    return false;
  }

  static async Task patchedOnPlay(Bash __instance, PlayerChoiceContext ctx, CardPlay cardPlay) {
    await PowerCmd.Apply<VulnerablePower>(
      cardPlay.Target,
      __instance.DynamicVars.Vulnerable.BaseValue,
      __instance.Owner.Creature,
      __instance,
      false
    );
    await DamageCmd.Attack(__instance.DynamicVars.Damage.BaseValue).FromCard(__instance).Targeting(cardPlay.Target!)
      .WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
      .Execute(ctx);
  }

}
