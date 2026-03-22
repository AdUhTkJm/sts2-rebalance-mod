using System.Reflection;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

public static class CinderPatch {

  public static void applyPatch() {
    var harmony = new Harmony(Consts.modId);

    MethodInfo vars = Reflect.findCanonicalVars(typeof(Cinder));
    MethodInfo varsPrefix = typeof(CinderPatch).GetMethod("varsPrefix", Consts.flags)!;
    harmony.Patch(vars, prefix: varsPrefix);

    MethodInfo target = Reflect.findOnPlay(typeof(Cinder));
    MethodInfo prefix = typeof(CinderPatch).GetMethod("prefix", Consts.flags)!;
    harmony.Patch(target, prefix: prefix);

    Consts.registerZhsText("CINDER.description",
      "造成{Damage:diff()}点伤害。[gold]消耗[/gold]抽牌堆中所有状态牌，每[gold]消耗[/gold]一张，造成一次{ExtraDamage:diff()}点伤害。"
    );
    Consts.registerEngText("CINDER.description",
      "Deal {Damage:diff()} damage.\n[gold]Exhaust[/gold] all status cards in your [gold]Draw Pile[/gold]. Deal {ExtraDamage:diff()} damage for each card [gold]exhausted[/gold]. [gold]Exhaust[/gold]."
    );
    Log.debug("Cinder patch done.");
  }

  static bool prefix(Cinder __instance, ref Task __result, PlayerChoiceContext choiceContext, CardPlay cardPlay) {
    __result = patchedOnPlay(__instance, choiceContext, cardPlay);
    return false;
  }

  static async Task patchedOnPlay(Cinder self, PlayerChoiceContext choiceContext, CardPlay cardPlay) {
    await DamageCmd
      .Attack(self.DynamicVars.Damage.BaseValue)
      .FromCard(self)
      .Targeting(cardPlay.Target!)
      .WithHitVfxNode((Creature t) => NFireBurstVfx.Create(t, 0.75f))
      .Execute(choiceContext);
    
    CardPile drawPile = PileType.Draw.GetPile(self.Owner);
    await CardPileCmd.ShuffleIfNecessary(choiceContext, self.Owner);
    for (int i = drawPile.Cards.Count - 1; i >= 0; i--) {
      CardModel card = drawPile.Cards[i];
      if (card.Type != CardType.Status)
        continue;
      await CardCmd.Exhaust(choiceContext, card);
      await DamageCmd
        .Attack(self.DynamicVars.ExtraDamage.BaseValue)
        .FromCard(self)
        .Targeting(cardPlay.Target!)
        .WithHitVfxNode((Creature t) => NFireBurstVfx.Create(t, 0.75f))
        .Execute(choiceContext);
    }
  }

  static bool varsPrefix(ref IEnumerable<DynamicVar> __result) {
    __result = new DynamicVar[] {
      new DamageVar(17m, ValueProp.Move),
      new ExtraDamageVar(3m)
    };
    return false;
  }

}
