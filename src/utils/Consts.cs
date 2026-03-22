using System.Collections.Generic;
using System.Reflection;

public static class Consts {
  public const string modId = "aduhtkjm.rebalance";

  // Chinese simplified text.
  public static Dictionary<string, string> patchedZhsText = new Dictionary<string, string>();
  public static Dictionary<string, string> patchedEngText = new Dictionary<string, string>();

  public static void registerZhsText(string key, string value) {
    patchedZhsText[key] = value;
  }
  public static void registerEngText(string key, string value) {
    patchedEngText[key] = value;
  }

  public const System.Reflection.BindingFlags flags = BindingFlags.Static | BindingFlags.NonPublic;
}
