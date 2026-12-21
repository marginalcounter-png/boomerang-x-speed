using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace BoomerangXSpeed {
 [BepInPlugin("com.marginalcounter.boomerangxspeed","Boomerang X Speed","1.0.0")]
 public class Plugin : BaseUnityPlugin {
  const float BaseFixed = 1f/60f;
  static ConfigEntry<float> Speed, Step;
  static ConfigEntry<bool> ScaleHitpause, ScaleTimers, AlwaysHud, ShowFps;
  static ConfigEntry<KeyCode> KeyDec, KeyInc, KeyTog;
  static core LastCore;
  static float LastCustom = 1.5f, HudUntil, sUT, fpsDt = 0.016f;
  static int nDt, nT, nTs;
  void Awake() {
   Speed = Config.Bind("Speed","Multiplier",1f,"0.1 to 10.0");
   Step = Config.Bind("Speed","Step",0.1f,"Shift uses 0.5");
   ScaleHitpause = Config.Bind("Speed","ScaleHitpause",true,"Fair hitstop");
   ScaleTimers = Config.Bind("Speed","ScalePlayerTimers",true,"Fair slowmo/comet timers");
   AlwaysHud = Config.Bind("HUD","AlwaysShow",false,"Keep HUD visible");
   ShowFps = Config.Bind("HUD","ShowFPS",true,"Real-time FPS counter");
   KeyDec = Config.Bind("Keys","Decrease",KeyCode.LeftBracket,"Slower");
   KeyInc = Config.Bind("Keys","Increase",KeyCode.RightBracket,"Faster");
   KeyTog = Config.Bind("Keys","Toggle",KeyCode.Backslash,"Toggle 1x");
   sUT = Time.unscaledTime;
   LogRef = Logger; var h = new Harmony("com.marginalcounter.boomerangxspeed"); h.PatchAll();
   var pt = new HarmonyMethod(typeof(Plugin), "PFTS");
   foreach (var n in new[]{"player_control","beetle","fire_bomber","flying_enemy","frisbee","grub","magma_eagle","moth","moth_butterfly","walking_enemy","wheel_boss","worm_enemy"}) {
    var tp = AccessTools.TypeByName(n);
    var m = tp != null ? AccessTools.Method(tp, "FixedUpdate") : null;
    if (m != null) h.Patch(m, null, null, pt);
   }
   Logger.LogInfo("BoomerangXSpeed ready ([ ] \\) transpiled dt="+nDt+" t="+nT+" ts="+nTs);
  }
  static float Cur() { return Mathf.Clamp(Speed.Value, 0.1f, 10f); }
  public static float GetSpeed() { return Cur(); }
  public static void SetSpeedFromUI(float v) { SetSpeed(v, false); }
  static BepInEx.Logging.ManualLogSource LogRef;
  public static void LogErr(string m) { if (LogRef!=null) LogRef.LogError(m); }
  public static void LogInfo(string m) { if (LogRef!=null) LogRef.LogInfo(m); }
  static bool Paused() { return LastCore && LastCore.game_paused; }
  public static float ScaledUDT() {
   return (!ScaleTimers.Value || Paused()) ? Time.unscaledDeltaTime : Time.unscaledDeltaTime * Cur();
  }
  public static float ScaledUT() { return ScaleTimers.Value ? sUT : Time.unscaledTime; }
  void Update() {
   fpsDt += (Time.unscaledDeltaTime - fpsDt) * 0.1f;
   if (!Paused()) sUT += Time.unscaledDeltaTime * Cur();
   bool sh = Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
   float d = sh ? 0.5f : Step.Value;
   if (Input.GetKeyDown(KeyDec.Value)) SetSpeed(Speed.Value - d);
   else if (Input.GetKeyDown(KeyInc.Value)) SetSpeed(Speed.Value + d);
   else if (Input.GetKeyDown(KeyTog.Value)) {
    if (Mathf.Abs(Speed.Value - 1f) > 0.01f) { LastCustom = Speed.Value; SetSpeed(1f); }
    else SetSpeed(LastCustom);
   }
  }
  static void SetSpeed(float v, bool hud=true) {
   v = Mathf.Clamp(Mathf.Round(v * 100f) / 100f, 0.1f, 10f);
   Speed.Value = v; if (hud) HudUntil = Time.unscaledTime + 2.5f;
   if (!LastCore) LastCore = FindObjectOfType<core>();
   if (LastCore) LastCore.set_timescale(LastCore.cached_time_scale);
   else { Time.timeScale = v; Time.fixedDeltaTime = Mathf.Min(v, 1f)*BaseFixed; }
  }
  void OnGUI() {
   if (AlwaysHud.Value || Time.unscaledTime < HudUntil)
    GUI.Label(new Rect(14,12,180,28), "SPEED: "+Mathf.RoundToInt(Speed.Value*100f)+"%");
   if (ShowFps.Value) GUI.Label(new Rect(Screen.width-96,12,88,26), "FPS: "+Mathf.RoundToInt(1f/Mathf.Max(fpsDt,0.0001f)));
  }
  void OnApplicationFocus(bool focus) {
   if (!focus) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
  }
  [HarmonyPatch(typeof(Screen), "set_fullScreenMode")]
  static class PFs {
   static void Prefix(ref FullScreenMode value) {
    if (value == FullScreenMode.ExclusiveFullScreen) value = FullScreenMode.FullScreenWindow;
   }
  }
  [HarmonyPatch(typeof(core), "set_timescale")]
  static class PTime {
   static bool Prefix(core __instance, bool ___hitpausing, float rate) {
    LastCore = __instance; __instance.cached_time_scale = rate;
    if (!___hitpausing) {
     float e = rate <= 0f ? 0f : rate * Cur();
     Time.timeScale = e;
     Time.fixedDeltaTime = e <= 0f ? BaseFixed : Mathf.Min(e, 1f)*BaseFixed;
    }
    return false;
   }
  }
  [HarmonyPatch(typeof(core),"hitpause")]
  static class PHit {
   static void Prefix(ref float delay, ref float time) {
    if (!ScaleHitpause.Value) return;
    float s = Cur(); delay /= s; time /= s;
   }
  }
  public static float FixedTS() { return Mathf.Min(Time.timeScale, 1f); }
  static readonly MethodInfo M_TS=AccessTools.PropertyGetter(typeof(Time),"timeScale");
  static readonly MethodInfo M_FTS=AccessTools.Method(typeof(Plugin),"FixedTS");
  static IEnumerable<CodeInstruction> PFTS(IEnumerable<CodeInstruction> ins) {
   foreach (var ci in ins) {
    if (ci.opcode==OpCodes.Call && (ci.operand as MethodInfo)==M_TS) { ci.operand=M_FTS; nTs++; }
    yield return ci;
   }
  }
  static readonly MethodInfo M_UDT=AccessTools.PropertyGetter(typeof(Time),"unscaledDeltaTime");
  static readonly MethodInfo M_UT=AccessTools.PropertyGetter(typeof(Time),"unscaledTime");
  static readonly MethodInfo M_SUDT=AccessTools.Method(typeof(Plugin),"ScaledUDT");
  static readonly MethodInfo M_SUT=AccessTools.Method(typeof(Plugin),"ScaledUT");
  static IEnumerable<CodeInstruction> PU(IEnumerable<CodeInstruction> ins) {
   foreach (var ci in ins) {
    var mi = ci.operand as MethodInfo;
    if (ci.opcode==OpCodes.Call && mi==M_UDT) { ci.operand=M_SUDT; nDt++; }
    else if (ci.opcode==OpCodes.Call && mi==M_UT) { ci.operand=M_SUT; nT++; }
    yield return ci;
   }
  }
  [HarmonyPatch(typeof(player_control),"Update")]
  static class PUpd { static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> i) { return PU(i); } }
  [HarmonyPatch(typeof(player_control),"FireBoomerang")]
  static class PFire { static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> i) { return PU(i); } }
 }
}
