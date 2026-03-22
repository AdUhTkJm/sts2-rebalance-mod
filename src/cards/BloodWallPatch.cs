using System.Reflection;
using System.Reflection.Emit;
using System.Threading.Tasks;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

public static class BloodWallPatch {

  public static void applyPatch() {
    var harmony = new Harmony(Consts.modId);

    // Reduce cost to 1.
    ConstructorInfo ctor = Reflect.findCtor(typeof(BloodWall));
    MethodInfo transpiler = typeof(BloodWallPatch).GetMethod("ctorTranspiler", Consts.flags)!;
    harmony.Patch(ctor, transpiler: transpiler);

    MethodInfo target = Reflect.findOnPlay(typeof(BloodWall));
    MethodInfo prefix = typeof(BloodWallPatch).GetMethod("prefix", Consts.flags)!;
    harmony.Patch(target, prefix: prefix);

    MethodInfo upgrade = Reflect.findOnPlay(typeof(BloodWall));
    MethodInfo upgradePrefix = typeof(BloodWallPatch).GetMethod("upgradePrefix", Consts.flags)!;
    harmony.Patch(upgrade, prefix: upgradePrefix);

    Consts.registerZhsText("BLOOD_WALL.description",
      "失去{HpLoss:diff()}点生命。\n往手牌中加入 2 张[gold]伤口[/gold]。\n获得 16(20) 格挡。"
    );
    Consts.registerEngText("BLOOD_WALL.description",
      "Lose {HpLoss:diff()} HP.\nAdd 2 [gold]Wounds[/gold] to your hand.\nGain {Block:diff()} [gold]Block[/gold]."
    );
    Log.debug("Blood Wall patch done.");
  }

  static bool prefix(BloodWall __instance, ref Task __result, PlayerChoiceContext choiceContext, CardPlay cardPlay) {
    __result = patchedOnPlay(__instance, choiceContext, cardPlay);
    return false;
  }

  static IEnumerable<CodeInstruction> ctorTranspiler(IEnumerable<CodeInstruction> instructions) {
    bool changed = false;
    foreach (var instr in instructions) {
      if (!changed && instr.opcode == OpCodes.Ldc_I4_2) {
        instr.opcode = OpCodes.Ldc_I4_1;
        changed = true;
      }
      yield return instr;
    }
  }

  static async Task patchedOnPlay(BloodWall self, PlayerChoiceContext choiceContext, CardPlay cardPlay) {
    VfxCmd.PlayOnCreatureCenter(self.Owner.Creature, "vfx/vfx_bloody_impact");
    await CreatureCmd.Damage(choiceContext,
      self.Owner.Creature,
      self.DynamicVars.HpLoss.BaseValue,
      ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move,
      self
    );
    await CreatureCmd.TriggerAnim(self.Owner.Creature, "Cast", self.Owner.Character.CastAnimDelay);
    
    for (int i = 0; i < 2; i++) {
      CardModel cardModel = (self.CombatState!).CreateCard<Wound>(self.Owner);
      CardPileAddResult cardPileAddResult =
        await CardPileCmd.AddGeneratedCardToCombat(cardModel, PileType.Hand, true);
    }

    SfxCmd.Play("event:/sfx/characters/ironclad/ironclad_bloodwall", 1f);
    VfxCmd.PlayOnCreature(self.Owner.Creature, "vfx/vfx_blood_wall");
    await CreatureCmd.GainBlock(self.Owner.Creature, self.DynamicVars.Block, cardPlay, false);
  }

  static bool upgradePrefix(BloodWall __instance) {
    __instance.DynamicVars.HpLoss.UpgradeValueBy(-1m);
    __instance.DynamicVars.Block.UpgradeValueBy(4m);
    return false;
  }

}
