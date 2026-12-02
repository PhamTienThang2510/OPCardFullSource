"""Generate UnityProject/Assets/_Game/Resources/UI/UIAssetMap.asset.

Maps the UI keys the client code loads (UIAssets.LoadSprite/LoadTexture, e.g. "Bg/home_bg")
to sprites inside UnityProject/Assets/AssetResources. Paths ending in .png/.jpg use the
texture's single sprite (fileID 21300000, type 3); .asset paths are standalone Sprite assets
(atlas cut-outs, type 2).

Usage: python tools/gen-ui-asset-map.py
"""
import json
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ASSETS = os.path.join(ROOT, "UnityProject", "Assets")
AR = os.path.join(ASSETS, "AssetResources")
OUT = os.path.join(ASSETS, "_Game", "Resources", "UI", "UIAssetMap.asset")
SCRIPT_GUID = "7d3c2b6a9e4f4c1b8a5d0e2f3b4c5d6e"  # _Game/Scripts/UI/UIAssetMap.cs
ASSET_GUID = "4b1e6f0c2d8a4e7f9c3b5a6d7e8f9a0b"

HEROES = [1001, 1002, 1003, 1004, 1011, 1020]

MAP = {
    "Baratie/food_1": "UI/uiadventuredaily/food_1.asset",
    "Baratie/food_2": "UI/uiadventuredaily/food_2.asset",
    "Baratie/food_3": "UI/uiadventuredaily/food_3.asset",
    "Baratie/food_4": "UI/uiadventuredaily/food_4.asset",
    "Baratie/food_5": "UI/uiadventuredaily/food_5.asset",
    "Baratie/food_6": "UI/uiadventuredaily/food_6.asset",
    "Baratie/kitchen": "UI/images/uiadventuredaily/cufang.asset",
    "Baratie/counter": "UI/images/uiadventuredaily/UIAdventureDaily_13.asset",
    "Baratie/sanji": "UI/uiadventuredaily/shanzhi.asset",
    "Baratie/card": "UI/uiadventuredaily/UIAdventureDaily_1.asset",
    "Baratie/card_selected": "UI/uiadventuredaily/UIAdventureDaily_2.asset",
    "Baratie/panel": "UI/uiadventuredaily/UIAdventureDaily_3.asset",
    "Baratie/lock": "UI/uiadventuredaily/UIAdventureDaily_5.asset",
    "Baratie/bubble": "UI/uiadventuredaily/UIAdventureDaily_6.asset",
    "Baratie/cloche": "UI/uiadventuredaily/UIAdventureDaily_14.asset",
    "Baratie/list": "UI/uiadventuredaily/UIAdventureDaily_15.asset",
    "Baratie/cup": "UI/uiadventuredaily/UIAdventureDaily_16.asset",
    "Baratie/divider": "UI/uiadventuredaily/UIAdventureDaily_17.asset",
    "Tower/floor_bg": "UI/images/uitower/ui_tower_floor_bg.asset",
    "Tower/floor_plate": "UI/uitower/ui_tower_5.asset",
    "Tower/chains": "UI/uitower/ui_tower_4.asset",
    "Tower/war": "UI/uitower/ui_tower_warbutton.asset",
    "Tower/clean": "UI/uitower/ui_tower_clean.asset",
    "Bag/item_1001": "UI/item/item_1001.asset",
    "Bag/item_1012": "UI/item/item_1012.asset",
    "Bag/item_1201": "UI/item/item_1201.asset",
    "Bag/item_1202": "UI/item/item_1202.asset",
    "Bag/item_8028": "UI/item/item_8028.asset",
    # Backgrounds
    "Bg/adventure_bg": "UI/images/uiadventuremap/adventuremap_bg.png",
    "Bg/arena_bg": "UI/images/uiarena/arena_bg_1.png",
    "Bg/cabin_bg": "UI/images/uicabin/UICabin_bg_2.png",
    "Bg/campaign_bg": "UI/common_bg/common_bg_102.png",
    "Bg/formation_bg": "UI/images/uiline/begin_bg_5.png",
    "Bg/guild_bg": "UI/common_bg/common_bg_104.png",
    "Bg/hero_bg": "UI/common_bg/common_bg_100.png",
    "Bg/home_bg": "UI/images/uirole/ui_role_0.png",
    "Bg/inventory_bg": "UI/common_bg/common_bg_103.png",
    "Bg/loading_bg": "UI/images/uiloading/loding_bg_5.png",
    "Bg/loading_hancock": "Texture/loding_bg_2_en.png",
    "Bg/loading_nika": "Texture/loding_bg_4_en.png",
    "Bg/loading_whitebeard": "Texture/loding_bg_5_en.png",
    "Bg/login_beach": "UI/images/uiactivitysupportbuy/activitysupportbuy_bg.png",
    "Bg/login_bg": "UI/images/login_bg.png",
    "Bg/profile_bg": "UI/images/uirole/ui_role_0.png",
    "Bg/shop_bg": "UI/images/uishopcentre/shopcentre_bg.png",
    "Bg/summon_bg": "UI/images/uiobtain/obtain_bg_1.png",
    "Bg/victory_bg": "UI/images/uifightend/fightend_bg_1.png",
    # Home menu buttons
    "Home/adventure": "Texture/ui_city_4_en.png",
    "Home/arena": "Texture/ui_city_5_en.png",
    "Home/cabin": "Texture/ui_city_40_en.png",
    "Home/formation": "Texture/ui_city_38_en.png",
    "Home/guild": "Texture/ui_city_36_en.png",
    "Home/hero": "Texture/ui_city_32_en.png",
    "Home/inventory": "Texture/ui_city_34_en.png",
    "Home/quest_go": "Texture/ui_city_91_en.png",
    "Home/set_sail": "Texture/ui_city_3_en.png",
    "Home/summon": "Texture/ui_city_30_en.png",
    "Home/banner": "Texture/ui_city_banner_2_en.png",
    "Home/chat": "UI/uicity/ui_city_corol_1.asset",
    "Home/crew": "UI/uiactivityicon/activity_119.asset",
    "Home/cycle": "UI/uicity/ui_city_change_btn.asset",
    "Home/events": "UI/uiactivityicon/activity_1.asset",
    "Home/first": "UI/uiactivityicon/activity_2.asset",
    "Home/fish": "UI/uicity/ui_city_95.asset",
    "Home/fund": "UI/uiactivityicon/activity_126.asset",
    "Home/market": "UI/uicity/ui_city_14.asset",
    "Home/notice": "UI/uimain/push_tips.asset",
    "Home/power": "UI/uimainhometitle/ui_mainhometitle_12.asset",
    "Home/profile": "UI/headframe/headframe_1.asset",
    "Home/rewards": "UI/uiactivityicon/activity_69.asset",
    "Home/shop": "UI/uiactivityicon/activity_11.asset",
    "Home/signin": "UI/uiactivityicon/activity_9.asset",
    "Home/skip": "UI/uiactivityicon/activity_81.asset",
    "Home/thousand": "UI/uiactivityicon/activity_87.asset",
    "Home/time": "UI/uiactivityicon/activity_18.asset",
    "Home/topup": "UI/uiactivityicon/activity_14.asset",
    "Home/wish": "UI/uiactivityicon/activity_30.asset",
    "Home/mail": "UI/common/common_237.asset",
    "Home/friends": "UI/common/common_238.asset",
    "Home/plus": "UI/common/common_121.asset",
    "GoldExchange/sanji": "UI/uigold/ui_gold_1.asset",
    "GoldExchange/brook": "UI/uigold/ui_gold_2.asset",
    "GoldExchange/nami": "UI/uigold/ui_gold_3.asset",
    "GoldExchange/board": "UI/uigold/ui_gold_6.asset",
    "GoldExchange/chopper": "UI/uigold/ui_gold_11.asset",
    "Home/beli": "UI/common/common_579.asset",
    "Home/gem": "UI/item/item_1001.asset",
    "Home/level": "UI/common/common_413.asset",
    "Home/banner_time": "UI/uicity/ui_city_90.asset",
    "Home/avatar": "UI/headcircle/headcircle_10010.asset",
    "Home/profile_strip": "UI/common/common_406.asset",
    # Campaign map
    "Voyage/title": "UI/uihook/ui_hook_2.asset",
    "Voyage/assignment": "UI/uihook/ui_hookfunction_circle_bg.asset",
    "Voyage/task": "UI/uihook/ui_hook_30.asset",
    "Voyage/skip": "UI/uihook/ui_hook_29.asset",
    "Voyage/skirmish": "UI/uihook/ui_hook_21.asset",
    "Voyage/farm": "UI/uihook/ui_hook_23.asset",
    "Voyage/start": "UI/uihook/ui_hook_22.asset",
    "Voyage/banner": "UI/uihook/ui_hook_33.asset",
    "Voyage/track": "UI/uihook/ui_hook_11.asset",
    "Voyage/fill": "UI/uihook/ui_hook_12.asset",
    "Voyage/clock": "UI/uihook/ui_hook_31.asset",
    "Voyage/cleared": "UI/uihookmap/ui_hookmap_1.asset",
    "Voyage/node": "UI/uihookmap/ui_hookmap_2.asset",
    "Voyage/selected": "UI/uihookmap/ui_hookmap_6.asset",
    "Voyage/reward": "UI/uihook/ui_hook_34.asset",
    "Profile/settings": "UI/common/common_279.asset",
    "Profile/copy": "UI/common/common_332.asset",
    # Summoning
    "Summon/near": "Texture/ui_call_36_en.png",
    "Summon/near_active": "Texture/ui_call_37_en.png",
    "Hero/power": "UI/uimyhero/ui_myhero_74.asset",
    "Hero/action": "UI/uimyhero/ui_myhero_82.asset",
    "Hero/lineup": "UI/uimyhero/ui_myhero_card_2.asset",
    "Hero/star": "UI/uimyhero/ui_myhero_73.asset",
    "Summon/far": "Texture/ui_call_41_en.png",
    "Summon/far_active": "Texture/ui_call_42_en.png",
    "Summon/friendship": "Texture/ui_call_39_en.png",
    "Summon/friendship_active": "Texture/ui_call_40_en.png",
    "Summon/faction": "Texture/ui_call_43_en.png",
    "Summon/faction_active": "Texture/ui_call_44_en.png",
    "Summon/pity": "Texture/ui_call_29_en.png",
    "Summon/rope": "UI/uicall/ui_call_31.asset",
    "Summon/blue": "UI/uicall/ui_call_56.asset",
    "Summon/gold": "UI/uicall/ui_call_57.asset",
    "Summon/compass": "UI/uicall/ui_call_32.asset",
    "Summon/near_mark": "UI/uicall/ui_call_30.asset",
    "Summon/far_mark": "UI/uicall/ui_call_55.asset",
    "Summon/friendship_mark": "UI/uicall/ui_call_54.asset",
    "Summon/faction_mark": "UI/uicall/ui_call_53.asset",
    "Summon/formation": "UI/uicall/ui_call_20.asset",
    "Summon/exchange": "UI/uicall/ui_call_33.asset",
    "Summon/shop": "UI/uicall/ui_call_21.asset",
    "Summon/convert": "UI/uicall/ui_call_22.asset",
    "Summon/freedom": "UI/uicall/ui_call_51.asset",
    "Summon/order": "UI/uicall/ui_call_49.asset",
    "Summon/passion": "UI/uicall/ui_call_47.asset",
    "Summon/chaos": "UI/uicall/ui_call_45.asset",
    "Summon/wanted": "Texture/TongJiLing_01.png",
    "Summon/more": "UI/images/uiobtain/obtain_bg_2.png",
    "Summon/ring": "UI/uicall/ui_call_60.asset",
    "Summon/wash_near": "UI/uicall/ui_call_16.asset",
    "Summon/wash_friendship": "UI/uicall/ui_call_17.asset",
    "Summon/wash_far": "UI/uicall/ui_call_18.asset",
    "Summon/wash_faction": "UI/uicall/ui_call_19.asset",
    # Server picker
    "ServerPicker/panel": "UI/common_bg/common_bg_173.png",
    "ServerPicker/recommended": "Texture/ui_loginserver_6_en.png",
    "ServerPicker/tab": "UI/common_bg/common_bg_176.png",
    "ServerPicker/avatar": "UI/headcircle/headcircle_10360.asset",
    "ServerPicker/avatar_frame": "UI/headframe/headframe_1.asset",
    "ServerPicker/full": "UI/uiloginserver/ui_loginserver_1.asset",
    "ServerPicker/hot": "UI/uiloginserver/ui_loginserver_2.asset",
    "ServerPicker/online": "UI/uiloginserver/ui_loginserver_3.asset",
    "ServerPicker/maintenance": "UI/uiloginserver/ui_loginserver_4.asset",
    "ServerPicker/server_card": "UI/uiloginserver/ui_loginserver_5.asset",
    # Inventory ("Hành trang") screen
    "Bag/back": "UI/common/common_60.asset",
    "Bag/title": "UI/common/common_backbg_1.asset",
    "Bag/tab_selected": "UI/common/common_103.asset",
    "Bag/slot_empty": "UI/common/quality_bg_kong.asset",
    "Bag/quality_0": "UI/common/quality_bg_0.asset",
    "Bag/quality_1": "UI/common/quality_bg_1.asset",
    "Bag/quality_2": "UI/common/quality_bg_2.asset",
    "Bag/quality_3": "UI/common/quality_bg_3.asset",
    "Bag/quality_4": "UI/common/quality_bg_4.asset",
    "Bag/quality_5": "UI/common/quality_bg_5.asset",
    "Bag/quality_6": "UI/common/quality_bg_6.asset",
    "Bag/head_0": "UI/tipsquality/tipsquality_1.asset",
    "Bag/head_1": "UI/tipsquality/tipsquality_2.asset",
    "Bag/head_2": "UI/tipsquality/tipsquality_3.asset",
    "Bag/head_3": "UI/tipsquality/tipsquality_4.asset",
    "Bag/head_4": "UI/tipsquality/tipsquality_5.asset",
    "Bag/head_5": "UI/tipsquality/tipsquality_6.asset",
    "Bag/head_6": "UI/tipsquality/tipsquality_7.asset",
    "Bag/glow": "UI/common/common_49.asset",
    "Bag/star": "UI/common/ui_star_2.asset",
    "Bag/shard": "UI/common/common_59.asset",
    "Bag/parchment": "UI/common/common_356.asset",
    "Bag/section": "UI/common/common_454.asset",
    "Bag/zoom": "UI/common/common_70.asset",
    "Bag/panel_gold": "UI/common/common_12.asset",
    "Bag/panel_blue": "UI/common/common_13.asset",
    "Bag/wide_gold": "UI/common/common_9.asset",
    "Bag/wide_blue": "UI/common/common_10.asset",
    "Bag/coin": "UI/item/item_8001.asset",
    "Bag/diamond": "UI/item/item_8002.asset",
    # item_<project item id>; project id 8001 (hero EXP) uses the original EXP ticket art
    "Bag/item_1004": "UI/item/item_1004.asset",
    "Bag/item_1005": "UI/item/item_1005.asset",
    "Bag/item_8001": "UI/item/item_8005.asset",
    # equip_<project equip id>; art choice only (markdown/equipment.md has no icon mapping)
    "Bag/equip_3001": "UI/item/item_8049.asset",
    "Bag/equip_3002": "UI/item/item_8049.asset",
    "Bag/equip_3003": "UI/item/item_8049.asset",
    "Bag/equip_3101": "UI/item/item_1400205.asset",
    "Bag/equip_3102": "UI/item/item_1400207.asset",
    "Bag/equip_3201": "UI/item/item_1400405.asset",
    "Bag/equip_3202": "UI/item/item_1400406.asset",
    "Bag/equip_3203": "UI/item/item_1400215.asset",
    # Shared sprites
    "Sprites/bag_left_panel": "UI/uibag/ui_bag_leftfloor.png",
    "Sprites/bag_num_bg": "UI/uibag/ui_bag_numfloor.png",
    "Sprites/login_tap_to_play": "Texture/ui_loginmain_5_en.png",
    "Sprites/tap_flare": "UI/hym_hyh_star_004.png",
    "Sprites/tap_spark": "UI/Tex_effect_star053.png",
    "Sprites/loading_track": "UI/common/common_601.asset",
    "Sprites/loading_ship": "UI/uiactivityislemap/UIActivityIsleMap_icon_15.asset",
    "Sprites/server_bar": "UI/uiloginmain/ui_loginmain_17.asset",
    "Sprites/dot_green": "UI/uiloginmain/ui_loginmain_3.asset",
    "Sprites/btn_broom": "UI/uiloginmain/ui_loginmain_10.asset",
    "Sprites/btn_megaphone": "UI/uiloginmain/ui_loginmain_9.asset",
    "Sprites/game_logo": "UI/uiloginmain/ui_loginmain_13.asset",
    "Sprites/btn_blue": "UI/common/common_2.asset",
    "Sprites/btn_gold": "UI/common/common_1.asset",
    "Sprites/badge_sr": "UI/common/quality_letter_4.asset",
    "Sprites/badge_ssr": "UI/common/quality_letter_5.asset",
    "Sprites/badge_ssr_plus": "UI/common/quality_letter_6.asset",
    "Sprites/card_blue": "UI/heroquality/quality_2.asset",
    "Sprites/card_purple": "UI/heroquality/quality_3.asset",
    "Sprites/card_gold": "UI/heroquality/quality_4.asset",
    "Sprites/card_wanted_red": "UI/heroquality/quality_item_5.asset",
    "Sprites/elem_flame": "UI/race/race_2.asset",
    "Sprites/elem_water": "UI/race/race_3.asset",
    "Sprites/elem_iron": "UI/race/race_1.asset",
    "Sprites/elem_all": "UI/race/race_6.asset",
    "Sprites/race_1": "UI/race/race_1.asset",
    "Sprites/race_2": "UI/race/race_2.asset",
    "Sprites/race_3": "UI/race/race_3.asset",
    "Sprites/race_4": "UI/race/race_4.asset",
    "Sprites/race_5": "UI/race/race_5.asset",
    "Sprites/race_7": "UI/race/race_27.asset",
    "Sprites/island_skypiea": "UI/uiadventuremap/ui_adventuremap_1.asset",
    "Sprites/island_impel": "UI/uiadventuremap/ui_adventuremap_3.asset",
    "Sprites/island_wano": "UI/uiadventuremap/ui_adventuremap_5.asset",
    "Sprites/island_water7": "UI/uiadventuremap/ui_adventuremap_11.asset",
    "Sprites/island_egghead": "UI/uiadventuremap/ui_adventuremap_7.asset",
    "Sprites/icon_arena": "UI/uiadventuremap/ui_adventuremap_10.asset",
    "Sprites/island_plate": "UI/uiadventuremap/ui_adventuremap_floor.asset",
    # Lucky wheel (fishing, original UILucky) and idle rewards (UIHookReward)
    "Bg/wheel_bg": "UI/images/uiactivitytitlehang/activitytitlehang_bg.png",
    "Lucky/btn_normal": "UI/uilucky/ui_lucky_35.asset",
    "Lucky/btn_special": "UI/uilucky/ui_lucky_36.asset",
    "Lucky/tab_normal": "Texture/ui_lucky_38_en.png",
    "Lucky/tab_special": "Texture/ui_lucky_44_en.png",
    "Lucky/sea": "UI/uilucky/ui_lucky_34.asset",
    "Lucky/board": "UI/uilucky/ui_lucky_43.asset",
    "Lucky/shell_normal": "UI/uilucky/ui_lucky_41.asset",
    "Lucky/shell_special": "UI/uilucky/ui_lucky_42.asset",
    "Lucky/highlight": "UI/uilucky/ui_lucky_1.asset",
    "Hook/chest": "UI/uihookreward/ui_hookreward_002.asset",
    "Hook/earnings_title": "Texture/ui_hookreward_en.png",
    "Hook/earnings_portrait": "UI/headcircle/headcircle_10360.asset",
    "Hook/earnings_portrait_frame": "UI/headframe/headframe_bg.asset",
    "Hook/earnings_exp_background": "UI/uihookreward/hookreward_expbg.asset",
    "Hook/earnings_exp_fill": "UI/uihookreward/hookreward_expbar.asset",
    "Hook/earnings_time": "UI/uihookreward/ui_hookreward_005.asset",
    "Hook/earnings_card": "UI/callcard/quality_3.asset",
    "Hook/earnings_gold": "UI/item/item_8001.asset",
    "Hook/earnings_exp": "UI/item/item_8004.asset",
    "Hook/earnings_hero_exp": "UI/item/item_8005.asset",
    "Formation/header": "UI/uiline/ui_line_36.asset",
    "Formation/versus": "UI/uiline/ui_line_7.asset",
    "Formation/filter": "Texture/ui_line_32_en.png",
    "Formation/challenge": "UI/common/common_9.asset",
    "Formation/arrange": "UI/common/common_10.asset",
    "Hook/hourglass": "UI/uihook/ui_hook_23.asset",
    "Hook/compass": "UI/uihookpassreward/ui_hookpassreward_2.asset",
    "Hook/robin": "UI/uihookpassreward/ui_hookpassreward_1.asset",
}
# Crew shout bubbles (Luffy, Chopper) popping up when a chest is about to hit the voyage ship (original OP_guaji_tex018).
MAP["Voyage/crew_bubbles"] = "Texture/OP_guaji_tex018.png"
for q in range(1, 8):
    MAP[f"Lucky/bubble_{q}"] = f"UI/uilucky/ui_lucky_quality_{q}.asset"
    MAP[f"Lucky/ring_{q}"] = f"UI/uilucky/ui_lucky_quality_{q * 10}.asset"
# Battle cut-in art (SkillShowType 1 skills, e.g. Hancock's Slave Arrows): keyed by heroes.json modelKey,
# one shared atlas (Texture/sactx-...-HeroCutSee-...png).
for name in sorted(os.listdir(os.path.join(AR, "UI", "herocutsee"))):
    if name.startswith("herocutsee_") and name.endswith(".asset"):
        MAP[f"Heroes/cutin_{name[len('herocutsee_'):-len('.asset')]}"] = f"UI/herocutsee/{name}"
for h in HEROES:
    MAP[f"Heroes/portrait_{h}"] = f"UI/heroportrait/HeroPortrait_{h}0.png"
    MAP[f"Heroes/splash_{h}"] = f"UI/images/herobigmove/herobigmove_{h}0.png"


# Card bust and large art for every configured hero, keyed like the client does: modelKey, else id.
with open(os.path.join(ROOT, "Configs", "heroes.json"), encoding="utf-8") as fh:
    _heroes = json.load(fh)
for hero in (_heroes if isinstance(_heroes, list) else _heroes["heroes"]):
    art = str(hero.get("modelKey") or hero["id"])
    for key, rel in ((f"Heroes/card_{art}", f"UI/heroheadbig/heroheadbig_{art}.asset"),
                     (f"Heroes/art_{art}", f"UI/images/herobigmove/herobigmove_{art}.png")):
        if os.path.exists(os.path.join(AR, rel)):
            MAP[key] = rel
# Original hero card frames: 0 gray, 1 green, 2 blue, 3 purple, 4 gold (frame = star rarity - 1).
# Summon result card frames (callcard: same order as the hero frames).
for q in range(7):
    MAP[f"Summon/card_{q}"] = f"UI/callcard/quality_{q}.asset"
for q in range(5):
    MAP[f"Card/frame_{q}"] = f"UI/heroquality/quality_{q}.asset"


def meta_guid(path):
    with open(path + ".meta", encoding="utf-8") as fh:
        for line in fh:
            if line.startswith("guid:"):
                return line.split()[1]
    raise ValueError("no guid in " + path + ".meta")


NONE = "{fileID: 0}"


def refs(rel):
    """Returns (texture_ref, sprite_ref) YAML for one AssetResources path."""
    path = os.path.join(AR, rel)
    if not os.path.exists(path):
        raise FileNotFoundError(rel)
    guid = meta_guid(path)
    if rel.endswith(".asset"):
        with open(path, encoding="utf-8", errors="ignore") as fh:
            head = fh.read(300)
        if "--- !u!213 &21300000" not in head:
            raise ValueError(rel + " is not a Sprite asset")
        return NONE, f"{{fileID: 21300000, guid: {guid}, type: 2}}"
    with open(path + ".meta", encoding="utf-8") as fh:
        meta = fh.read()
    is_sprite = "\n  textureType: 8" in meta and "\n  spriteMode: 0" not in meta
    tex = f"{{fileID: 2800000, guid: {guid}, type: 3}}"
    return tex, (f"{{fileID: 21300000, guid: {guid}, type: 3}}" if is_sprite else NONE)


def main():
    lines = [
        "%YAML 1.1",
        "%TAG !u! tag:unity3d.com,2011:",
        "--- !u!114 &11400000",
        "MonoBehaviour:",
        "  m_ObjectHideFlags: 0",
        "  m_CorrespondingSourceObject: {fileID: 0}",
        "  m_PrefabInstance: {fileID: 0}",
        "  m_PrefabAsset: {fileID: 0}",
        "  m_GameObject: {fileID: 0}",
        "  m_Enabled: 1",
        "  m_EditorHideFlags: 0",
        f"  m_Script: {{fileID: 11500000, guid: {SCRIPT_GUID}, type: 3}}",
        "  m_Name: UIAssetMap",
        "  m_EditorClassIdentifier: ",
        "  entries:",
    ]
    for key in sorted(MAP):
        tex, sprite = refs(MAP[key])
        lines.append(f"  - key: {key}")
        lines.append(f"    texture: {tex}")
        lines.append(f"    sprite: {sprite}")
    with open(OUT, "w", encoding="utf-8", newline="\n") as fh:
        fh.write("\n".join(lines) + "\n")
    if not os.path.exists(OUT + ".meta"):
        with open(OUT + ".meta", "w", encoding="utf-8", newline="\n") as fh:
            fh.write(f"fileFormatVersion: 2\nguid: {ASSET_GUID}\nNativeFormatImporter:\n"
                     "  externalObjects: {}\n  mainObjectFileID: 11400000\n  userData: \n"
                     "  assetBundleName: \n  assetBundleVariant: \n")
    print(f"wrote {len(MAP)} entries -> {os.path.relpath(OUT, ROOT)}")


if __name__ == "__main__":
    sys.exit(main())
