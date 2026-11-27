using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>10_shop: Top hero banner, left category tabs, center daily offer rows on parchment.</summary>
    public sealed class ShopScreen : UIScreen
    {
        private RectTransform _list;
        private int _tab = 1;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "shop_bg");
            UIAssets.TopBar(root, "Cửa Hàng", App);

            var banner = UIFactory.Panel(root, "Banner", new Color(0.12f, 0.16f, 0.28f, 0.85f), new Vector2(0.16f, 0.75f), new Vector2(0.99f, 0.88f));
            UIAssets.PlaceTexture(banner, "ShopHero", UIAssets.HeroSplash(1003), new Vector2(0.01f, 0f), new Vector2(0.24f, 1f));
            UIFactory.Label(banner, "<b>Daily Limited Offers · Exchange Heroes</b>\n<size=17>Nhận điểm VIP cho mỗi gói ưu đãi hàng ngày!</size>", 24, TextAnchor.MiddleLeft, Color.white)
                .At(0.25f, 0.05f, 0.96f, 0.95f);

            var tabs = UIFactory.Panel(root, "Tabs", UIAssets.NavyBar, new Vector2(0.01f, 0.04f), new Vector2(0.15f, 0.88f));
            string[] names = { "Perk Cửa Hàng", "Gói Hàng Ngày", "Bộ đội ngũ", "VIP", "Nạp Tiền" };
            for (int i = 0; i < names.Length; i++)
            {
                int idx = i;
                float y1 = 0.96f - i * 0.14f;
                var b = UIFactory.Button(tabs, names[i], () => { _tab = idx; Refresh(); }, idx == _tab ? UIAssets.GoldBtn : new Color(0.16f, 0.22f, 0.34f), 16)
                    .At(0.05f, y1 - 0.12f, 0.95f, y1);
                if (idx == _tab) b.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            }

            var board = UIFactory.Panel(root, "Board", UIAssets.Parchment, new Vector2(0.16f, 0.04f), new Vector2(0.85f, 0.74f));
            _list = UIFactory.ScrollList(board, new Vector2(0.02f, 0.14f), new Vector2(0.98f, 0.98f), 8f);
            var quickBuy = UIFactory.Button(board, "Mua nhanh $2.99", () => App.Toast("Đã chọn mua nhanh gói ngày (demo)"), UIAssets.GoldBtn, 20)
                .At(0.35f, 0.02f, 0.65f, 0.12f);
            quickBuy.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            quickBuy.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;

            UIFactory.Button(root, "Quà giá trị", () => App.Toast("Đang ở mục Quà tặng giá trị"), UIAssets.GoldBtn, 16)
                .At(0.865f, 0.60f, 0.99f, 0.72f).GetComponentInChildren<Text>().color = UIAssets.InkDark;
            UIFactory.Button(root, "Bộ Siêu Cấp", () => App.Toast("Mở khóa gói Siêu Cấp ở VIP 3"), UIAssets.NavyBar, 16)
                .At(0.865f, 0.45f, 0.99f, 0.57f);
            UIFactory.Button(root, "Anh hùng\nCửa Hàng", () => App.UI.Push(new HeroListScreen()), UIAssets.NavyBar, 15)
                .At(0.865f, 0.05f, 0.99f, 0.22f);
        }

        public override void Refresh()
        {
            UIFactory.ClearChildren(_list);
            (string title, string desc, string price)[] items =
            {
                ("Thưởng hàng ngày", "Vật phẩm triệu hồi x1 · Đá cường hóa x10", "Free"),
                ("Gói Bạc", "120 Kim cương · Vé triệu hồi x1 · 100 Đá · 3 Mảnh", "$0.99"),
                ("Bộ Vàng", "120 Kim cương · 50K Beli · Vé triệu hồi x2 · 6 Mảnh", "$0.99"),
                ("Gói Bạch Kim", "240 Kim cương · 100K Beli · EXP 200K · 10 Mảnh", "$1.99"),
            };
            foreach (var it in items)
            {
                var row = UIFactory.Row(_list, 88, UIAssets.ParchmentDark);
                UIFactory.Label(row, $"<b>{it.title}</b>\n<size=16>{it.desc}</size>", 20, TextAnchor.MiddleLeft, UIAssets.InkDark)
                    .At(0.03f, 0.05f, 0.72f, 0.95f);
                string p = it.price;
                string t = it.title;
                var b = UIFactory.Button(row, p, () => App.Toast($"Đã chọn {t} ({p})"), UIAssets.GoldBtn, 19)
                    .At(0.75f, 0.18f, 0.97f, 0.82f);
                b.GetComponentInChildren<Text>().color = UIAssets.InkDark;
                b.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;
            }
        }
    }

    /// <summary>11_arena: 3 big mode cards (Normal Arena, Peak Arena, Seven Warlords).</summary>
    public sealed class ArenaScreen : UIScreen
    {
        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "arena_bg");
            UIAssets.TopBar(root, "Sân Đấu", App);

            var leftTab = UIFactory.Panel(root, "Tab", UIAssets.NavyBar, new Vector2(0f, 0.04f), new Vector2(0.12f, 0.88f));
            UIFactory.Button(leftTab, "Sân Đấu", () => { }, UIAssets.GoldBtn, 18)
                .At(0.06f, 0.82f, 0.94f, 0.95f).GetComponentInChildren<Text>().color = UIAssets.InkDark;

            int lv = App.State.Player.Info?.Level ?? 1;
            ArenaCard(root, "Sân Đấu", "CẠNH TRANH THÔNG THƯỜNG\nMở cả ngày", 1002, new Vector2(0.14f, 0.08f), new Vector2(0.41f, 0.86f), false,
                () => App.Toast("Đang tìm đối thủ Sân Đấu..."));
            ArenaCard(root, "Trận đấu Đỉnh điểm", "SÂN VẬN ĐỘNG ĐỈNH CAO\nMở cửa mỗi tuần", 1004, new Vector2(0.43f, 0.08f), new Vector2(0.70f, 0.86f), false,
                () => App.Toast("Trận đấu Đỉnh điểm mở vào cuối tuần!"));
            ArenaCard(root, "Bảy Lãnh chúa", "CHỖ NGỒI CỦA BẢY LÃNH CHÚA\nMở khóa ở Lv.35", 1011, new Vector2(0.72f, 0.08f), new Vector2(0.985f, 0.86f), lv < 35,
                () => App.Toast(lv < 35 ? "Cần đạt Lv.35 để mở khóa!" : "Sẵn sàng khiêu chiến Thất Vũ Hải!"));
        }

        private static void ArenaCard(Transform parent, string title, string sub, int heroId, Vector2 min, Vector2 max, bool locked, UnityEngine.Events.UnityAction onClick)
        {
            var card = UIFactory.Panel(parent, "Card_" + title, UIAssets.Parchment, min, max);
            UIFactory.Label(card, $"<b>{title}</b>", 24, TextAnchor.UpperCenter, UIAssets.InkDark).At(0.05f, 0.82f, 0.95f, 0.96f);
            UIAssets.PlaceTexture(card, "Art", UIAssets.HeroSplash(heroId), new Vector2(0.06f, 0.30f), new Vector2(0.94f, 0.80f));
            UIFactory.Label(card, sub, 16, TextAnchor.MiddleCenter, UIAssets.InkDark).At(0.05f, 0.14f, 0.95f, 0.29f);
            var btn = UIFactory.Button(card, locked ? "Khoá (Lv.35)" : "Khiêu chiến", onClick, locked ? UIFactory.DisabledColor : UIAssets.GoldBtn, 18)
                .At(0.15f, 0.03f, 0.85f, 0.13f);
            if (!locked) btn.GetComponentInChildren<Text>().color = UIAssets.InkDark;
        }
    }

    /// <summary>12_adventure: World map with 6 iconic islands.</summary>
    public sealed class AdventureMapScreen : UIScreen
    {
        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "adventure_bg");
            UIAssets.TopBar(root, "Phiêu lưu", App);

            int lv = App.State.Player.Info?.Level ?? 1;
            Island(root, "Đảo Trên Trời", "Mở khóa ở Lv.30", "Sprites/island_skypiea", new Vector2(0.08f, 0.54f), lv >= 30);
            Island(root, "Pháo Đài Biển Sâu", "Sẵn sàng thám hiểm", "Sprites/island_impel", new Vector2(0.39f, 0.54f), true);
            Island(root, "Hoa Quốc", "Yêu cầu Lv.105", "Sprites/island_wano", new Vector2(0.71f, 0.54f), lv >= 105);
            Island(root, "Nước 7", "Mở khóa ở Lv.25", "Sprites/island_water7", new Vector2(0.08f, 0.10f), lv >= 25);
            Island(root, "Nhà Hàng Nổi", "Sẵn sàng ra khơi!", "Sprites/icon_arena", new Vector2(0.39f, 0.10f), true);
            Island(root, "Đảo Khoa Học", "Mở khóa ở Lv.78", "Sprites/island_egghead", new Vector2(0.71f, 0.10f), lv >= 78);
        }

        private void Island(Transform parent, string name, string sub, string spritePath, Vector2 pos, bool open)
        {
            var box = UIFactory.Rect(parent, "Island_" + name, pos, new Vector2(pos.x + 0.22f, pos.y + 0.30f));
            var artBtn = UIFactory.Button(box, "", () =>
            {
                if (open) App.UI.Push(new CampaignMapScreen());
                else App.Toast($"{name}: {sub}");
            }, new Color(0, 0, 0, 0), 14).At(0f, 0.20f, 1f, 1f);
            artBtn.transition = Selectable.Transition.None;
            UIAssets.PlaceTexture(artBtn.transform, "Art", UIAssets.LoadTexture(spritePath), new Vector2(0.05f, 0f), new Vector2(0.95f, 1f));

            var plate = UIAssets.SpritePanel(box, "Plate", "Sprites/island_plate", new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.26f), new Vector4(16, 8, 16, 8)).rectTransform;
            UIFactory.Label(plate, $"<b>{name}</b>", 18, TextAnchor.MiddleCenter, Color.white);
            var subTxt = UIFactory.Label(box, sub, 14, TextAnchor.MiddleCenter, open ? UIFactory.Gold : new Color(0.92f, 0.92f, 0.92f)).At(0f, 0f, 1f, 0.09f);
            subTxt.gameObject.AddComponent<Outline>().effectColor = Color.black;
        }
    }

    /// <summary>17_cabin: Ship cabin view with crew bonuses and idle reward claim.</summary>
    public sealed class CabinScreen : UIScreen
    {
        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "cabin_bg");
            UIAssets.TopBar(root, "Cabin Tàu", App);

            var panel = UIFactory.Panel(root, "CabinInfo", UIAssets.NavyBar, new Vector2(0.03f, 0.06f), new Vector2(0.45f, 0.86f));
            UIFactory.Label(panel, "<b>Khoang Tàu Chính</b>", 24, TextAnchor.UpperCenter, UIFactory.Gold).At(0.05f, 0.84f, 0.95f, 0.96f);
            var crew = string.Join("\n", App.State.Heroes.All.Take(5).Select(h => $"• {App.HeroName(h.HeroId)} (Lv.{h.Level}) — Đang nghỉ ngơi"));
            UIFactory.Label(panel, "Thủy thủ đoàn:\n" + crew, 19, TextAnchor.UpperLeft, Color.white).At(0.06f, 0.25f, 0.94f, 0.80f);
            var claim = UIFactory.Button(panel, "Nhận thưởng treo máy", () => App.Toast("Đã thu thập tài nguyên Cabin!"), UIAssets.GoldBtn, 20)
                .At(0.15f, 0.05f, 0.85f, 0.17f);
            claim.GetComponentInChildren<Text>().color = UIAssets.InkDark;

            UIAssets.PlaceTexture(root, "CrewSplash", UIAssets.HeroSplash(1002), new Vector2(0.48f, 0.05f), new Vector2(0.95f, 0.88f));
        }
    }

    /// <summary>18_guild: Guild Hall with member info, Boss, War, and Treasure Hunt.</summary>
    public sealed class GuildScreen : UIScreen
    {
        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "guild_bg");
            UIAssets.TopBar(root, "Bang Hội", App);

            var info = UIFactory.Panel(root, "GuildInfo", UIAssets.NavyBar, new Vector2(0.03f, 0.08f), new Vector2(0.44f, 0.86f));
            UIFactory.Label(info, "<b>Hạm Đội Tự Do</b>\n<size=18>Cấp Bang: 5 · Thành viên: 24/30</size>", 24, TextAnchor.UpperLeft, UIFactory.Gold)
                .At(0.06f, 0.72f, 0.94f, 0.95f);
            UIFactory.Label(info, "• Thuyền trưởng: " + (App.State.Player.Info?.Name ?? "Captain") + "\n• Thông báo: Điểm danh & đánh Boss mỗi ngày!", 19, TextAnchor.UpperLeft, Color.white)
                .At(0.06f, 0.25f, 0.94f, 0.68f);
            var sign = UIFactory.Button(info, "Điểm danh Bang", () => App.Toast("Đã điểm danh Bang Hội hôm nay!"), UIAssets.GoldBtn, 20)
                .At(0.15f, 0.05f, 0.85f, 0.17f);
            sign.GetComponentInChildren<Text>().color = UIAssets.InkDark;

            UIFactory.Button(root, "Boss Bang Hội", () => App.Toast("Boss Bang Hội mở lúc 20:00"), UIAssets.BlueBtn, 22).At(0.48f, 0.56f, 0.72f, 0.82f);
            UIFactory.Button(root, "Chiến Tranh Bang", () => App.Toast("Đăng ký Bang Chiến vào Thứ 6"), new Color(0.82f, 0.36f, 0.26f), 22).At(0.74f, 0.56f, 0.97f, 0.82f);
            UIFactory.Button(root, "Kho Báu Bang", () => App.Toast("Chưa có rương kho báu mới"), new Color(0.32f, 0.66f, 0.45f), 22).At(0.48f, 0.22f, 0.72f, 0.48f);
            UIFactory.Button(root, "Kỹ Năng Bang", () => App.Toast("Tất cả kỹ năng Bang đã đồng bộ"), new Color(0.55f, 0.40f, 0.82f), 22).At(0.74f, 0.22f, 0.97f, 0.48f);
        }
    }

    /// <summary>04_NapTien: Top-up 980 Diamonds promo popup.</summary>
    public sealed class TopUpScreen : UIScreen
    {
        protected override Color Background => new Color(0.02f, 0.04f, 0.10f, 0.88f);

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceTexture(root, "FeaturedHero", UIAssets.HeroSplash(1004), new Vector2(0.02f, 0.02f), new Vector2(0.56f, 0.98f));
            UIFactory.Button(root, "X", () => App.UI.Pop(), UIFactory.DangerColor, 22).At(0.93f, 0.89f, 0.985f, 0.97f);

            var title = UIFactory.Label(root, "<b>Top up 980 Diamonds in total</b>\n<size=22>Claim SSR+ AoE Burst Hero Grand Admiral</size>", 32, TextAnchor.MiddleCenter, Color.white)
                .At(0.32f, 0.68f, 0.95f, 0.88f);
            title.fontStyle = FontStyle.Bold;

            for (int i = 0; i < 3; i++)
            {
                float x0 = 0.34f + i * 0.20f;
                var box = UIFactory.Panel(root, "Tier_" + i, UIAssets.Parchment, new Vector2(x0, 0.36f), new Vector2(x0 + 0.18f, 0.64f));
                var head = UIFactory.Panel(box, "Head", new Color(0.28f, 0.44f, 0.78f), new Vector2(0f, 0.72f), Vector2.one);
                UIFactory.Label(head, "Nhận miễn phí", 18, TextAnchor.MiddleCenter, Color.white);
                UIAssets.PlaceTexture(box, "Icon", UIAssets.HeroPortrait(1004 - i), new Vector2(0.18f, 0.16f), new Vector2(0.82f, 0.68f));
            }

            var pay = UIFactory.Button(root, "Nạp Tiền", () => App.Toast("Tính năng Nạp Tiền đang ở chế độ demo"), UIAssets.GoldBtn, 24)
                .At(0.49f, 0.18f, 0.69f, 0.29f);
            pay.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            pay.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;
            UIFactory.Label(root, "Nạp Tiền Đã Thực Hiện: 0", 20, TextAnchor.MiddleLeft, Color.white).At(0.71f, 0.18f, 0.96f, 0.29f);
        }
    }
}