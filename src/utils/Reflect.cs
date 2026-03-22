using System;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

public static class Reflect {

  public static MethodInfo findOnPlay(Type type) {
    MethodInfo target = AccessTools.Method(
      type, "OnPlay", new Type[] { typeof(PlayerChoiceContext), typeof(CardPlay) }
    );
    if (target == null) {
      Log.debug($"{type.Name}.OnPlay() not found!");
      throw new InvalidOperationException($"{type.Name}.OnPlay() failed");
    }
    return target;
  }

  public static MethodInfo findCanonicalVars(Type type) {
    MethodInfo target = AccessTools.Method(type, "get_CanonicalVars");
    if (target == null) {
      Log.debug($"{type.Name}.get_CanonicalVars() not found!");
      throw new InvalidOperationException($"{type.Name}.get_CanonicalVars() failed");
    }
    return target;
  }

  public static MethodInfo findCanonicalKeywords(Type type) {
    MethodInfo target = AccessTools.Method(type, "get_CanonicalKeywords");
    if (target == null) {
      Log.debug($"{type.Name}.get_CanonicalKeywords() not found!");
      throw new InvalidOperationException($"{type.Name}.get_CanonicalKeywords() failed");
    }
    return target;
  }

  public static MethodInfo findOnUpgrade(Type type) {
    MethodInfo target = AccessTools.Method(type, "OnUpgrade");
    if (target == null) {
      Log.debug($"{type.Name}.OnUpgrade() not found!");
      throw new InvalidOperationException($"{type.Name}.OnUpgrade() failed");
    }
    return target;
  }

  public static ConstructorInfo findCtor(Type type) {
    ConstructorInfo ctor = type.GetConstructor(
      BindingFlags.Instance | BindingFlags.Public,
      null, System.Type.EmptyTypes, null
    )!;
    if (ctor == null) {
      Log.debug($"{type.Name}.<ctor>() not found!");
      throw new InvalidOperationException($"{type.Name}.<ctor>() failed");
    }
    return ctor;
  }

}
