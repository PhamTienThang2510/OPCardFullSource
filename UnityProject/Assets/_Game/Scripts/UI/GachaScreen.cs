using System.Collections;
using System.Linq;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    public sealed class GachaScreen : UIScreen
    {
        private static readonly string[] Keys = { "near", "far", "friendship", "faction" };
        private static readonly string[] Titles = { "Biển\nGần", "Far\nSeas", "Tình\nbạn", "Faction" };
        private static readonly Color[] Accent = { new Color(.3f,.76f,1f), new Color(1f,.77f,.29f),
            new Color(.74f,.53f,1f), new Color(1f,.43f,.47f) };
        private readonly Button[] _tabs = new Button[4];
        private int _tabIndex = 1;
        private bool _pulling, _skipFilm;
        private Text _title, _info, _status, _balance, _pity, _skipLabel;
        private Image _stripe;
        private RectTransform _results;
        private GameObject _resultPanel, _faction, _pityPanel, _artwork;
        private Button _x1, _x10, _skipReveal;
        private GachaBannerConfig _banner;
        private SummonShowcase _showcase;
        private Coroutine _reveal;
        private GachaPullResp _pending;

        protected override Color Background => Color.clear;

        protected override void Build(RectTransform root)
        {
            var world = root.gameObject.AddComponent<HubWorldVisibility>().Bind(null, App.transform, "UI/SummonWorld");
            _showcase = world != null ? world.GetComponent<SummonShowcase>() : null;
            if (_showcase == null)
            {
                UIAssets.PlaceBg(root, "summon_bg");
                UIAssets.PlaceTexture(root, "Luffy", UIAssets.HeroSplash(1001),
                    new Vector2(.26f, .17f), new Vector2(.71f, .89f));
            }
            else _showcase.Select(_tabIndex, instant: true);
            _banner = App.Config.BannerList.FirstOrDefault();
            var artwork = UIFactory.Rect(root, "Summon HUD", Vector2.zero, Vector2.one);
            _artwork = artwork.gameObject;

            VoyageArt.Button(artwork, "< Quay lại", "title", () => App.UI.Pop(), 15)
                .At(.005f, .902f, .102f, .978f);
            VoyageArt.Label(artwork, "Triệu Hồi", 30).At(.084f, .902f, .218f, .978f);
            UIFactory.Button(artwork, "!", () => App.Toast("Triệu hồi dùng kim cương. Xem bảo hiểm ở góc dưới."),
                new Color(.07f,.12f,.24f,.77f), 19).At(.213f,.92f,.243f,.967f);
            var cash = UIFactory.Panel(artwork, "Gem", new Color(.07f,.10f,.22f,.57f),
                new Vector2(.848f,.928f), new Vector2(.992f,.985f));
            UIAssets.PlaceSprite(cash, "Diamond", UIAssets.LoadSprite("Home/gem"), Vector2.zero,new Vector2(.25f, 1f));
            _balance = VoyageArt.Label(cash, "", 22).At(.22f,0f,.75f,1f);
            var topUp = UIFactory.Button(cash, "+", () => App.UI.Push(new TopUpScreen()), Color.clear,19).At(.77f,0f,1f,1f);
            UIAssets.PlaceSprite(topUp.transform,"Plus",UIAssets.LoadSprite("Home/plus"),Vector2.zero,Vector2.one);
            topUp.GetComponentInChildren<Text>().enabled = false;

            Art(artwork,"rope",.098f,0f,.123f,.999f,false);
            for (int i = 0; i < Keys.Length; i++)
            {
                int tab = i;
                float top = .865f - i * .177f;
                var button = _tabs[i] = UIFactory.Button(artwork, Keys[i], () => SelectTab(tab), Color.white)
                    .At(.014f, top - .157f, .217f, top);
                button.image.preserveAspect = true;
                button.GetComponentInChildren<Text>().enabled = false;
            }
            _title = VoyageArt.Label(artwork, "", 62).At(.278f,.196f,.477f,.407f);
            _title.lineSpacing = .82f;
            var background = UIFactory.Panel(artwork,"BannerRibbon",Color.clear,new Vector2(.42f,.232f),new Vector2(.829f,.301f));
            _stripe = background.GetComponent<Image>();
            _info = VoyageArt.Label(artwork,"",22).At(.428f,.286f,.828f,.392f);
            VoyageArt.Label(artwork,"Triệu hồi ngẫu nhiên 1 hoặc 10 anh hùng",19).At(.426f,.231f,.821f,.298f);

            _x1 = PullButton(artwork,1,"blue").At(.276f,.025f,.475f,.117f);
            _x10 = PullButton(artwork,10,"gold").At(.594f,.025f,.791f,.117f);
            var skip = UIFactory.Button(artwork,"Bỏ qua cảnh phim",() => { _skipFilm = !_skipFilm; Refresh(); },Color.clear,18)
                .At(.61f,.119f,.814f,.173f);
            _skipLabel = skip.GetComponentInChildren<Text>();
            _skipLabel.gameObject.AddComponent<Outline>().effectColor = UIAssets.NavyBar;

            var pity = UIFactory.Rect(artwork,"Lucky Summoning",new Vector2(.791f,.017f),new Vector2(.902f,.201f));
            _pityPanel = pity.gameObject;
            Art(pity,"pity",0f,0f,1f,1f);
            _pity = VoyageArt.Label(pity,"",18).At(.08f,.02f,.92f,.29f);
            Shortcut(artwork,"Dàn xếp đề xuất","formation",.012f,.02f,.158f,
                () => App.UI.Push(new FormationScreen()));
            _status = VoyageArt.Label(artwork,"",18,color:new Color(1f,.75f,.68f)).At(.265f,.113f,.597f,.169f);

            var factions = UIFactory.Rect(artwork,"Faction Artwork",Vector2.zero,Vector2.one);
            _faction = factions.gameObject;
            Art(factions,"compass",.738f,.45f,.927f,.82f);
            Shortcut(factions,"Lệnh","order",.666f,.657f,.753f,ShowFactionInfo);
            Shortcut(factions,"Nhiệt tình","passion",.867f,.771f,.953f,ShowFactionInfo);
            Shortcut(factions,"Tự do","freedom",.699f,.378f,.787f,ShowFactionInfo);
            Shortcut(factions,"Sáng tạo & Diệt vong","chaos",.904f,.489f,.992f,ShowFactionInfo);
            Shortcut(factions,"Trao đổi anh hùng","exchange",.904f,.291f,.992f,ShowFactionInfo);
            Shortcut(factions,"Cửa hàng phái","shop",.904f,.158f,.992f,ShowFactionInfo);
            Shortcut(factions,"Chuyển đổi anh hùng","convert",.904f,.023f,.992f,ShowFactionInfo);

            var result = UIFactory.Panel(root,"Results",new Color(.055f,.07f,.14f,.94f),
                new Vector2(.644f,.365f),new Vector2(.98f,.876f));
            _resultPanel = result.gameObject;
            VoyageArt.Label(result,"Kết quả triệu hồi",23).At(.04f,.858f,.86f,.985f);
            UIFactory.Button(result,"×",() => _resultPanel.SetActive(false),UIAssets.NavyBar,20).At(.86f,.87f,.985f,.985f);
            _results = UIFactory.ScrollList(result,new Vector2(.022f,.026f),new Vector2(.978f,.86f),4f);
            _resultPanel.SetActive(false);

            _skipReveal = UIFactory.Button(root,"Bỏ qua",FinishReveal,UIAssets.NavyBar,19).At(.844f,.035f,.982f,.124f);
            _skipReveal.name = "SkipReveal";
            _skipReveal.gameObject.SetActive(false);
        }

        public override void Refresh()
        {
            if (_title == null) return;
            for (int i=0; i<Keys.Length; i++) _tabs[i].image.sprite = Sprite(Keys[i] + (i == _tabIndex ? "_active" : ""));
            _title.text = Titles[_tabIndex];
            _title.color = Accent[_tabIndex];
            _stripe.sprite = Sprite(Keys[_tabIndex] + "_mark");
            _stripe.color = new Color(Accent[_tabIndex].r,Accent[_tabIndex].g,Accent[_tabIndex].b,.65f);
            _faction.SetActive(_tabIndex == 3);
            _pityPanel.SetActive(_tabIndex != 3);
            _skipLabel.text = (_skipFilm ? "☑ " : "○ ") + "Bỏ qua cảnh phim";
            var gem = App.State.Player.Info?.Gem ?? 0;
            _balance.text = gem.ToString("N0");
            _pity.text = _banner == null ? "—" : $"{App.State.GachaPity}/{_banner.PityPulls}";
            _info.text = _banner == null ? "Chưa có banner" : $"Bảo hiểm anh hùng 5 sao\ntrong {_banner.PityPulls} lượt";
            UIFactory.SetButton(_x1, _banner == null ? "Triệu hồi x1" : $"Triệu hồi x1   {_banner.CostGem1}", !_pulling && _banner != null && gem >= _banner.CostGem1);
            UIFactory.SetButton(_x10, _banner == null ? "Triệu hồi x10" : $"Triệu hồi x10   {_banner.CostGem10}", !_pulling && _banner != null && gem >= _banner.CostGem10);
        }

        public override void OnHide()
        {
            if (_reveal != null) App.StopCoroutine(_reveal);
        }

        private void SelectTab(int tab)
        {
            if (_pulling || tab == _tabIndex) return;
            _tabIndex = tab;
            _showcase?.Select(tab);
            _resultPanel.SetActive(false);
            Refresh();
        }

        private void Pull(int count)
        {
            if (_banner == null || _pulling) return;
            _status.text = "";
            _pulling = true;
            Refresh();
            App.Api.GachaPull(_banner.Id,count,r =>
            {
                if (Root == null) return;
                if (!r.Ok)
                {
                    _pulling = false;
                    _status.text = r.Message;
                    Refresh();
                    return;
                }
                _pending = r.As<GachaPullResp>();
                float seconds = !_skipFilm && _showcase != null ? _showcase.Reveal(_tabIndex) : 0f;
                if (seconds <= 0f) FinishReveal();
                else
                {
                    _artwork.SetActive(false);
                    _resultPanel.SetActive(false);
                    _skipReveal.gameObject.SetActive(true);
                    _reveal = App.StartCoroutine(WaitForReveal(seconds));
                }
            });
        }

        private IEnumerator WaitForReveal(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            _reveal = null;
            FinishReveal();
        }

        private void FinishReveal()
        {
            if (_pending == null) return;
            if (_reveal != null) App.StopCoroutine(_reveal);
            _reveal = null;
            _artwork.SetActive(true);
            _skipReveal.gameObject.SetActive(false);
            _showcase?.Select(_tabIndex);
            UIFactory.ClearChildren(_results);
            foreach (var g in _pending.Rewards)
            {
                var row = UIFactory.Row(_results,46,g.Rarity >= 5 ? new Color(.48f,.29f,.08f) : UIAssets.NavyBar);
                string what = g.IsNew ? "<color=#7CFF8A>MỚI!</color>" : $"nhận {g.ShardCount} {App.ItemName(g.ShardItemId)}";
                UIFactory.Label(row,$"{g.Rarity}*  {App.HeroName(g.HeroId)}   {what}",17).At(.03f,0f,.97f,1f);
            }
            _pending = null;
            _pulling = false;
            _resultPanel.SetActive(true);
            Refresh();
        }

        private Button PullButton(Transform parent,int count,string key)
        {
            var button = UIFactory.Button(parent,"",()=>Pull(count),Color.white,20);
            button.image.sprite = Sprite(key);
            var label = button.GetComponentInChildren<Text>();
            label.color = new Color(.08f,.15f,.28f);
            label.fontStyle = FontStyle.Bold;
            label.At(.12f,0f,.99f,1f);
            return button;
        }

        private void ShowFactionInfo() => App.Toast("Máy chủ hiện dùng chung banner Triệu Hồi");

        private static void Shortcut(Transform root,string title,string art,float left,float bottom,float right,UnityEngine.Events.UnityAction click)
        {
            var button = UIFactory.Button(root,title,click,Color.clear,15).At(left,bottom,right,bottom+.118f);
            Art(button.transform,art,.19f,.21f,.81f,1f);
            var label = button.GetComponentInChildren<Text>();
            label.fontStyle = FontStyle.Bold;
            label.gameObject.AddComponent<Outline>().effectColor = UIAssets.NavyBar;
            label.At(0f,0f,1f,.37f);
            label.transform.SetAsLastSibling();
        }

        private static Sprite Sprite(string key) => UIAssets.LoadSprite("Summon/" + key);

        private static void Art(Transform root,string key,float l,float b,float r,float t,bool aspect=true)
        {
            var sprite=Sprite(key);
            if(sprite!=null) UIAssets.PlaceSprite(root,key,sprite,new Vector2(l,b),new Vector2(r,t),aspect);
        }
    }
}
