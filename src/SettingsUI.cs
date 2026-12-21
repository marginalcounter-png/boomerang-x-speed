using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BoomerangXSpeed {
 [HarmonyPatch(typeof(gameplay_options_screen), "set_up")]
 static class SettingsUI {
  static T FindScene<T>() where T : Component {
   foreach (var o in Resources.FindObjectsOfTypeAll(typeof(T))) {
    var t = o as T; if (t && t.gameObject.scene.IsValid()) return t;
   }
   return null;
  }
  static void Postfix(gameplay_options_screen __instance) {
   try {
    var gp = __instance;
    if (!gp || !gp.antigravity_toggle) return;
    var antiCard = gp.antigravity_toggle.transform.parent.gameObject;
    var listParent = antiCard.transform.parent;
    if (listParent.Find("BX_SpeedCard") != null) return;
    var au = FindScene<audio_options_screen>();
    if (!au || !au.master_volume_slider) { Plugin.LogErr("No master_volume_slider"); return; }
    var cardGO = Object.Instantiate(antiCard, listParent);
    cardGO.name = "BX_SpeedCard";
    cardGO.transform.SetAsLastSibling();
    var tmp = (TextMeshProUGUI)cardGO.GetComponentInChildren(typeof(TextMeshProUGUI), true);
    if (tmp) tmp.text = "Game Speed";
    var oldTog = (menu_toggle)cardGO.GetComponentInChildren(typeof(menu_toggle), true);
    if (oldTog) Object.DestroyImmediate(oldTog.gameObject);
    var srcRT = au.master_volume_slider.GetComponent<RectTransform>();
    var slGO = Object.Instantiate(au.master_volume_slider.gameObject, cardGO.transform);
    slGO.name = "BX_SpeedSlider";
    var slRT = slGO.GetComponent<RectTransform>();
    slRT.anchorMin = srcRT.anchorMin; slRT.anchorMax = srcRT.anchorMax;
    slRT.pivot = srcRT.pivot; slRT.sizeDelta = srcRT.sizeDelta;
    slRT.anchoredPosition = srcRT.anchoredPosition; slRT.localScale = srcRT.localScale;
    var ms = slGO.GetComponent<menu_slider>();
    ms.my_menu_option = new menu_option("bx_game_speed", 100f, option_category.gameplay, false);
    ms.this_slider_mode = slider_mode.number;
    ms.onValueChanged = new Slider.SliderEvent();
    ms.minValue=10f; ms.maxValue=500f; ms.wholeNumbers=true; ms.unit_size=5f;
    ms.SetValueWithoutNotify(Mathf.Clamp(Mathf.Round(Plugin.GetSpeed()*100f),10f,500f));
    ms.onValueChanged.AddListener(delegate(float v){Plugin.SetSpeedFromUI(v/100f);});
    var an=gp.antigravity_toggle.navigation; var oldDown=an.selectOnDown;
    an.selectOnDown=ms; gp.antigravity_toggle.navigation=an;
    var mn=ms.navigation; mn.mode=Navigation.Mode.Explicit;
    mn.selectOnUp=gp.antigravity_toggle; mn.selectOnDown=oldDown; ms.navigation=mn;
    if (oldDown){var dn=oldDown.navigation; dn.selectOnUp=ms; oldDown.navigation=dn;}
    slGO.AddComponent<PctFix>().ms=ms; cardGO.SetActive(true); slGO.SetActive(true);
    if (gp.scroll_zone_transform) LayoutRebuilder.ForceRebuildLayoutImmediate(gp.scroll_zone_transform);
    Plugin.LogInfo("Injected Game Speed card");
   } catch (System.Exception e) { Plugin.LogErr("SettingsUI: "+e); }
  }
 }
 class PctFix : MonoBehaviour {
  public menu_slider ms;
  void LateUpdate() {
   if (!ms) return;
   float w=Mathf.Clamp(Mathf.Round(Plugin.GetSpeed()*100f),10f,500f);
   if (Mathf.Abs(ms.value-w)>0.5f) ms.SetValueWithoutNotify(w);
   if (ms.number_text) ms.number_text.text=Mathf.RoundToInt(ms.value)+"%";
  }
 }
}
