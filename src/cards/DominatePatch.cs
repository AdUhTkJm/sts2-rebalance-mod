using System;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

public static class DominatePatch {

  class Record {
    public int strengthAmount;

    public Record(int x) {
      strengthAmount = x;
    }
  };

  static ConditionalWeakTable<Dominate, Record> table = new();

  public static void applyPatch() {
    var harmony = new Harmony(Consts.modId);

    MethodInfo target = Reflect.findOnPlay(typeof(Dominate));
    MethodInfo prefix = typeof(DominatePatch).GetMethod(
      "prefix", Consts.flags
    )!;

    harmony.Patch(target, prefix: prefix);

    MethodInfo keyword = Reflect.findCanonicalKeywords(typeof(Dominate));
    MethodInfo keywordPrefix = typeof(DominatePatch).GetMethod(
      "keywordPrefix", Consts.flags
    )!;

    harmony.Patch(keyword, prefix: keywordPrefix);

    MethodInfo vars = Reflect.findCanonicalVars(typeof(Dominate));
    MethodInfo varsPrefix = typeof(DominatePatch).GetMethod(
      "varsPrefix", Consts.flags
    )!;

    harmony.Patch(vars, prefix: varsPrefix);

    MethodInfo upgrade = Reflect.findOnUpgrade(typeof(Dominate));
    MethodInfo upgradePrefix = typeof(DominatePatch).GetMethod(
      "upgradePrefix", Consts.flags
    )!;

    harmony.Patch(upgrade, prefix: upgradePrefix);
    
    // Register translation.
    // Note that the internal text is using "StrengthPerVulnerable" as a dynamic var.
    // This means we need to change that value as well.

    Consts.registerZhsText("DOMINATE.description",
      "如果敌人身上有[gold]易伤[/gold]，就获得{StrengthPerVulnerable:diff()}层[gold]力量[/gold]。"
    );
    Consts.registerEngText("DOMINATE.description",
      "When the enemy has [gold]Vulnerable[/gold], gain {StrengthPerVulnerable:diff()} [gold]Strength[/gold]."
    );
    Log.debug("Dominate patch done.");
  }

  static bool prefix(Dominate __instance, ref Task __result, PlayerChoiceContext choiceContext, CardPlay cardPlay) {
    __result = patchedOnPlay(__instance, choiceContext, cardPlay);
    return false;
  }

  static async Task patchedOnPlay(Dominate self, PlayerChoiceContext ctx, CardPlay cardPlay) {
    VulnerablePower? power = (cardPlay.Target!).GetPower<VulnerablePower>();
    if (power == null)
      return;
    
    Record? rec;
    if (!table.TryGetValue(self, out rec)) {
      table.Add(self, new Record(3));
      rec = new Record(3);
    }
    
    await CreatureCmd.TriggerAnim(self.Owner.Creature, "Cast", self.Owner.Character.CastAnimDelay);
    await PowerCmd.Apply<StrengthPower>(self.Owner.Creature, rec.strengthAmount, self.Owner.Creature, self, false);
  }

  // The card used to have Exhaust. Now we remove the keyword.
  static bool keywordPrefix(ref IEnumerable<CardKeyword> __result) {
    __result = new CardKeyword[] {};
    return false;
  }

  // The variable is used for localization display. We must change its initial value.
  static bool varsPrefix(ref IEnumerable<DynamicVar> __result) {
    __result = new DynamicVar[] {
      new DynamicVar("StrengthPerVulnerable", 3m)
    };
    return false;
  }
  
  // The upgrade used to remove Exhaust. Now we simply increase the variable by 1.
  static bool upgradePrefix(Dominate __instance) {
    DynamicVar v;
    if (!__instance.DynamicVars.TryGetValue("StrengthPerVulnerable", out v!)) {
      Log.debug("Dominate: upgrade: cannot upgrade!");
      return false;
    }

    v.UpgradeValueBy(1m);
    return false;
  }

}
