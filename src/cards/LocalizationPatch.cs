using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;

public static class LocalizationPatch {
  public static void applyPatch() {
    var harmony = new Harmony(Consts.modId);
    
    // Original method:
    //   private static Dictionary<string, string> LoadTable(string path);
    var loadTable = AccessTools.Method(typeof(LocManager), "LoadTable");
    if (loadTable == null) {
      Log.debug("LocManager.LoadTable() not found!");
      return;
    }
    
    harmony.Patch(loadTable, 
      postfix: new HarmonyMethod(typeof(LocalizationPatch), nameof(postfix)));
    
    Log.debug("Localization patch done.");
  }
  
  static void postfix(ref Dictionary<string, string> __result, string path) {
    if (__result == null)
      return;

    // For now, patch Chinese/English versions only.
    var patched = path.Contains("zhs/cards.json")
      ? Consts.patchedZhsText
      : path.Contains("eng/cards.json")
      ? Consts.patchedEngText
      : null;
    if (patched == null)
      return;
    
    Log.debug($"Patching localization table: {path}.");
    int modif = 0;
    foreach (var kv in patched) {
      if (__result.ContainsKey(kv.Key)) {
        __result[kv.Key] = kv.Value;
        modif++;
        Log.debug($"Modified: {kv.Key} = {kv.Value}");
      }
    }
    
    Log.debug($"Modified {modif} localization entries.");
    
  }
}