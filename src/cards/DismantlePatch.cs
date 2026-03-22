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

public static class DismantlePatch {

  public static void applyPatch() {
    var harmony = new Harmony(Consts.modId);

    // Patch the constructor to add weakness variable.
    MethodInfo vars = Reflect.findCanonicalVars(typeof(Dismantle));
    MethodInfo varsPrefix = typeof(DismantlePatch).GetMethod("varsPrefix", Consts.flags)!;
    harmony.Patch(vars, prefix: varsPrefix);

    // Patch the played effect.
    MethodInfo target = Reflect.findOnPlay(typeof(Dismantle));
    MethodInfo prefix = typeof(DismantlePatch).GetMethod("prefix", Consts.flags)!;
    harmony.Patch(target, prefix: prefix);

    // Patch upgrades.
    MethodInfo upgrade = Reflect.findOnUpgrade(typeof(Dismantle));
    MethodInfo upgradePrefix = typeof(DismantlePatch).GetMethod("upgradePrefix", Consts.flags)!;
    harmony.Patch(upgrade, prefix: upgradePrefix);

    // Register translation.
    Consts.registerZhsText("DISMANTLE.description",
      "造成{Damage:diff()}点伤害。\n如果该敌人有[gold]易伤[/gold]状态，施加{WeakPower:diff()}层[gold]虚弱[/gold]。"
    );
    Consts.registerEngText("DISMANTLE.description",
      "Deal {Damage:diff()} damage.\nIf the enemy is [gold]Vulnerable[/gold], apply {WeakPower:diff()} Weak."
    );
    Log.debug("Dismantle patch done.");
  }

  static bool prefix(Dismantle __instance, ref Task __result, PlayerChoiceContext choiceContext, CardPlay cardPlay) {
    __result = patchedOnPlay(__instance, choiceContext, cardPlay);
    return false;
  }

  static async Task patchedOnPlay(Dismantle self, PlayerChoiceContext ctx, CardPlay cardPlay) {
    await DamageCmd.Attack(self.DynamicVars.Damage.BaseValue)
      .FromCard(self)
      .Targeting(cardPlay.Target!)
      .WithHitFx("vfx/vfx_attack_blunt", null, "heavy_attack.mp3")
      .Execute(ctx);
    if (!(cardPlay.Target!).HasPower<VulnerablePower>())
      return;
    await PowerCmd.Apply<WeakPower>(
      cardPlay.Target,
      self.DynamicVars.Weak.BaseValue,
      self.Owner.Creature,
      self,
      false
    );
  }

  static bool varsPrefix(ref IEnumerable<DynamicVar> __result) {
    __result = new DynamicVar[] {
      new DamageVar(8m, ValueProp.Move),
      new PowerVar<WeakPower>(1m)
    };
    return false;
  }

  static bool upgradePrefix(Dismantle __instance) {
    __instance.DynamicVars.Damage.UpgradeValueBy(3m);
    __instance.DynamicVars.Weak.UpgradeValueBy(1m);
    return false;
  }

}
