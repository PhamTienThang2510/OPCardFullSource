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
        private static readonly Color[] TitleEdge = { new Color(.05f,.32f,.72f), new Color(.87f,.42f,.08f),
            new Color(.42f,.19f,.76f), new Color(.76f,.15f,.2f) };
        private const float SingleTilt = -5f;
        private readonly Button[] _tabs = new Button[4];
        private int _tabIndex = 1;
        private bool _pulling, _skipFilm;
        private Text _title, _info, _rarityLine, _status, _balance, _pity, _skipLabel, _x1Cost, _x10Cost;
        private Image _stripe;
        private RectTransform _results;
        private SummonFilm _film;
        private GameObject _world;
        private GameObject _resultPanel, _faction, _pityPanel, _artwork;
        private Button _x1, _x10, _skipReveal, _closeResults, _more;
        private Text _moreCost;
        private Image _wash;
        private int _lastCount = 1;
        private static Texture2D _glow;
        private Outline _titleEdge;
        private Image _flash;
        private GachaBannerConfig _banner;
        private SummonShowcase _showcase;
        private Coroutine _reveal;
        private GachaPullResp _pending;

        protected override Color Background => Color.clear;

        protected override void Build(RectTransform root)
        {
            var world = root.gameObject.AddComponent<HubWorldVisibility>().Bind(null, App.transform, "UI/SummonWorld");
            _showcase = world != null ? world.GetComponent<SummonShowcase>() : null;
            _world = world;
            if (_showcase == null)
            {
                UIAssets.PlaceBg(root, "summon_bg");
                UIAssets.PlaceTexture(root, "Luffy", UIAssets.DecorSplash(1001),
                    new Vector2(.26f, .17f), new Vector2(.71f, .89f));
            }
            else _showcase.Select(_tabIndex, instant: true);
            _banner = App.Config.BannerList.FirstOrDefault();
            var artwork = UIFactory.Rect(root, "Summon HUD", Vector2.zero, Vector2.one);
            _artwork = artwork.gameObject;
            // Colour wash along the bottom, one per banner; first child so the HUD draws over it.
            _wash = UIAssets.PlaceSprite(artwork, "Banner wash", Sprite("wash_" + Keys[_tabIndex]),
                Vector2.zero, Vector2.one, false);

            var help = UIFactory.Button(artwork, "!", () => App.Toast("Triệu hồi dùng kim cương. Xem bảo hiểm ở góc dưới."),
                Color.white, 24).At(.173f,.918f,.203f,.972f);
            help.image.sprite = Sprite("ring");
            help.image.preserveAspect = true;
            if (help.image.sprite == null) help.image.color = UIAssets.NavyBar;
            help.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;
            var cash = UIFactory.Panel(artwork, "Gem", new Color(.07f,.10f,.22f,.57f),
                new Vector2(.815f,.932f), new Vector2(.988f,.985f));
            UIAssets.PlaceSprite(cash, "Diamond", UIAssets.LoadSprite("Home/gem"), new Vector2(-.06f,-.06f),new Vector2(.22f,1.06f));
            _balance = BestFit(VoyageArt.Label(cash, "", 26), 12).At(.19f,0f,.81f,1f);
            var topUp = UIFactory.Button(cash, "+", () => App.UI.Push(new TopUpScreen()), Color.clear,19).At(.82f,0f,1f,1f);
            UIAssets.PlaceSprite(topUp.transform,"Plus",UIAssets.LoadSprite("Home/plus"),Vector2.zero,Vector2.one);
            topUp.GetComponentInChildren<Text>().enabled = false;

            Art(artwork,"rope",.067f,0f,.152f,.999f,false);
            VoyageArt.TitleBack(artwork, "Triệu Hồi", () => App.UI.Pop()); // after the rope: the title plate covers its top
            for (int i = 0; i < Keys.Length; i++)
            {
                int tab = i;
                float middle = .787f - i * .1775f;
                var button = _tabs[i] = UIFactory.Button(artwork, Keys[i], () => SelectTab(tab), Color.white)
                    .At(.001f, middle - .092f, .221f, middle + .092f);
                button.image.preserveAspect = true;
                button.GetComponentInChildren<Text>().enabled = false;
            }
            var ribbon = UIFactory.Panel(artwork,"BannerRibbon",Color.white,new Vector2(.385f,.211f),new Vector2(.915f,.358f));
            _stripe = ribbon.GetComponent<Image>();
            _stripe.raycastTarget = false;
            _title = VoyageArt.Label(artwork, "", 68).At(.262f,.19f,.478f,.40f);
            _title.lineSpacing = .8f;
            _title.horizontalOverflow = HorizontalWrapMode.Overflow;
            _titleEdge = _title.GetComponent<Outline>();
            _titleEdge.effectDistance = new Vector2(3.5f,-3.5f);
            var edge = _title.gameObject.AddComponent<Outline>();
            edge.effectColor = new Color(1f,1f,1f,.55f);
            edge.effectDistance = new Vector2(1.2f,1.2f);
            _info = BestFit(VoyageArt.Label(artwork,"",30), 16).At(.44f,.35f,.85f,.408f);
            var featured = BestFit(VoyageArt.Label(artwork,
                _banner == null || _banner.RarityRates.Count == 0 ? "" : $"Anh hùng {_banner.RarityRates.Max(r => r.Rarity)}-sao",
                31,color:new Color(.96f,.30f,.12f)), 16)
                .At(.44f,.294f,.85f,.352f);
            var featuredEdge = featured.GetComponent<Outline>();
            featuredEdge.effectColor = Color.white;
            featuredEdge.effectDistance = new Vector2(2f,-2f);
            _rarityLine = BestFit(VoyageArt.Label(artwork,"",22), 12).At(.43f,.246f,.82f,.296f);

            _x1 = PullButton(artwork,1,"blue",out _x1Cost).At(.278f,.039f,.475f,.136f);
            _x10 = PullButton(artwork,10,"gold",out _x10Cost).At(.596f,.039f,.793f,.136f);
            var skip = UIFactory.Button(artwork,"Bỏ qua cảnh phim",() => { _skipFilm = !_skipFilm; Refresh(); },Color.clear,23)
                .At(.614f,.132f,.80f,.186f);
            _skipLabel = skip.GetComponentInChildren<Text>();
            _skipLabel.horizontalOverflow = HorizontalWrapMode.Overflow;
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

            // The original shows the rewards against the open sky the camera has just flown up to.
            var result = UIFactory.Panel(root,"Results",
                _showcase != null ? new Color(.03f,.14f,.30f,.38f) : new Color(.10f,.29f,.48f),Vector2.zero,Vector2.one);
            _resultPanel = result.gameObject;
            _closeResults = VoyageArt.TitleBack(result, "Triệu Hồi", CloseResults);
            _results = UIFactory.Rect(result,"Reward cards",Vector2.zero,Vector2.one);

            // Pull the same amount again from the result screen (the original's anchor button).
            var cost = UIFactory.Panel(result,"More cost",new Color(.07f,.10f,.22f,.55f),
                new Vector2(.862f,.085f),new Vector2(.984f,.138f));
            _more = UIFactory.Button(result,"",() => Pull(_lastCount),Color.white,20).At(.862f,.128f,.978f,.322f);
            _more.image.sprite = Sprite("more");
            _more.image.preserveAspect = true;
            if (_more.image.sprite == null) _more.image.color = new Color(.98f,.54f,.22f);
            var moreLabel = _more.GetComponentInChildren<Text>();
            moreLabel.fontStyle = FontStyle.Bold;
            moreLabel.horizontalOverflow = HorizontalWrapMode.Overflow;
            moreLabel.At(0f,-.02f,1f,.26f);
            moreLabel.gameObject.AddComponent<Outline>().effectColor = new Color(.35f,.18f,.05f,.95f);
            UIAssets.PlaceSprite(cost,"Diamond",UIAssets.LoadSprite("Home/gem"),new Vector2(-.14f,-.12f),new Vector2(.18f,1.12f));
            _moreCost = BestFit(VoyageArt.Label(cost,"",22), 11).At(.18f,0f,1f,1f);
            _resultPanel.SetActive(false);
            var film = UIFactory.Rect(root,"Summon cutscene effects",Vector2.zero,Vector2.one);
            _film = film.gameObject.AddComponent<SummonFilm>();
            film.gameObject.SetActive(false);
            _flash = UIFactory.Panel(root,"Summon flash",Color.clear,Vector2.zero,Vector2.one).GetComponent<Image>();
            _skipReveal = UIFactory.Button(root,"▶▶ Bỏ qua",FinishReveal,new Color(.03f,.05f,.1f,.55f),21)
                .At(.858f,.045f,.978f,.108f);
            _skipReveal.name = "SkipReveal";
            _skipReveal.gameObject.SetActive(false);
        }

        public override void Refresh()
        {
            if (_title == null) return;
            _wash.sprite = Sprite("wash_" + Keys[_tabIndex]);
            _wash.enabled = _wash.sprite != null;
            for (int i=0; i<Keys.Length; i++) _tabs[i].image.sprite = Sprite(Keys[i] + (i == _tabIndex ? "_active" : ""));
            _title.text = Titles[_tabIndex];
            _title.color = Color.Lerp(Color.white, Accent[_tabIndex], .14f);
            _titleEdge.effectColor = TitleEdge[_tabIndex];
            _stripe.sprite = Sprite(Keys[_tabIndex] + "_mark");
            _faction.SetActive(_tabIndex == 3);
            _pityPanel.SetActive(_tabIndex != 3);
            _skipLabel.text = (_skipFilm ? "<color=#FFD84A>✔</color>" : "<color=#241A2E>●</color>") + "  Bỏ qua cảnh phim";
            var gem = App.State.Player.Info?.Gem ?? 0;
            _balance.text = gem.ToString("N0");
            _pity.text = _banner == null ? "—" : $"{App.State.GachaPity}/{_banner.PityPulls}";
            _info.text = _banner == null ? "Chưa có banner" : $"Đảm bảo trong {_banner.PityPulls} lượt Triệu Hồi";
            _rarityLine.text = _banner == null || _banner.RarityRates.Count == 0 ? ""
                : "Triệu Hồi ngẫu nhiên <color=#8DFF6A>1</color> hoặc <color=#8DFF6A>10</color> anh hùng <color=#8DFF6A>"
                  + $"{_banner.RarityRates.Min(r => r.Rarity)}–{_banner.RarityRates.Max(r => r.Rarity)}</color> sao";
            _x1Cost.text = _banner == null ? "—" : _banner.CostGem1.ToString();
            _x10Cost.text = _banner == null ? "—" : _banner.CostGem10.ToString();
            UIFactory.SetButton(_x1, _banner == null ? "Triệu hồi x1" : $"Triệu hồi x1   {_banner.CostGem1}", !_pulling && _banner != null && gem >= _banner.CostGem1);
            UIFactory.SetButton(_x10, _banner == null ? "Triệu hồi x10" : $"Triệu hồi x10   {_banner.CostGem10}", !_pulling && _banner != null && gem >= _banner.CostGem10);
            int moreCost = _banner == null ? 0 : _lastCount == 1 ? _banner.CostGem1 : _banner.CostGem10;
            UIFactory.SetButton(_more, $"{_lastCount} Xem thêm", !_pulling && _banner != null && gem >= moreCost);
            _moreCost.text = $"{gem:N0}/{moreCost:N0}";
        }

        public override void OnHide()
        {
            if (_reveal != null) App.StopCoroutine(_reveal);
            if (_film != null) _film.Stop();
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
                    if (_resultPanel.activeSelf) App.Toast(r.Message); // _status sits on the hidden banner HUD
                    Refresh();
                    return;
                }
                _pending = r.As<GachaPullResp>();
                _artwork.SetActive(false);
                if (_resultPanel.activeSelf)
                {
                    // Pulled again from the results: start over from the banner camera.
                    _resultPanel.SetActive(false);
                    _showcase?.Select(_tabIndex, instant: true);
                }
                if (_skipFilm) FinishReveal();
                else
                {
                    _skipReveal.gameObject.SetActive(true);
                    _reveal = App.StartCoroutine(PlayReveal());
                }
            });
        }

        private IEnumerator PlayReveal()
        {
            // Stepped inside this coroutine so that skipping (StopCoroutine) also stops the cutscene.
            int best = _pending.Rewards.Max(r => r.Rarity);
            for (var step = _film.Play(_tabIndex, best, RarityGlow(best), App.transform, _world); step.MoveNext();)
                yield return step.Current;
            _flash.color = Color.white;
            _showcase?.LookAtSky(instant: true);

            var cards = BuildResults();
            bool single = cards.Length == 1;
            float cardDuration = single ? 1.65f : .72f;
            for (float elapsed = 0f; elapsed < cardDuration + .10f * (cards.Length - 1); elapsed += Time.unscaledDeltaTime)
            {
                _flash.color = new Color(1f,1f,1f,Mathf.Clamp01(1f - elapsed / .42f));
                for (int i = 0; i < cards.Length; i++)
                {
                    float progress = Mathf.Clamp01((elapsed - .10f * i) / cardDuration);
                    var (card, face, back) = cards[i];
                    card.gameObject.SetActive(progress > 0f);
                    if (progress <= 0f) continue;
                    float flip = Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.43f,.68f,progress));
                    bool faceUp = flip >= .5f;
                    face.SetActive(faceUp);
                    back.SetActive(!faceUp);
                    float width = Mathf.Max(.035f,Mathf.Abs(Mathf.Cos(flip * Mathf.PI)));
                    float entry = Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(0f,.43f,progress));
                    float scale = single ? Mathf.Lerp(.28f,1.7f,entry) : Mathf.Lerp(.52f,1f,entry);
                    if (single) scale = Mathf.Lerp(scale,1f,Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.48f,.9f,progress)));
                    card.localScale = new Vector3(width * scale,scale,1f);
                    card.anchoredPosition = Vector2.down * Mathf.Lerp(150f,0f,entry);
                    card.localRotation = Quaternion.Euler(0f,0f,Mathf.Lerp(single ? 29f : 15f,single ? SingleTilt : 0f,entry));
                }
                yield return null;
            }
            foreach (var (card, face, back) in cards)
            {
                card.gameObject.SetActive(true);
                face.SetActive(true);
                back.SetActive(false);
                card.localScale = Vector3.one;
                card.anchoredPosition = Vector2.zero;
                card.localRotation = Quaternion.Euler(0f,0f,single ? SingleTilt : 0f);
            }
            _reveal = null;
            CompleteResults();
        }

        /// <summary>The original WANTED sheet; the texture's right 16.5% is empty.</summary>
        private static RectTransform Poster(Transform parent, string name, Vector2 aMin, Vector2 aMax)
        {
            var holder = UIFactory.Rect(parent, name, aMin, aMax);
            var sheet = UIAssets.PlaceTexture(holder, "Sheet", UIAssets.LoadTexture("Summon/wanted"),
                Vector2.zero, Vector2.one, false);
            sheet.uvRect = new Rect(0f, 0f, .835f, 1f);
            return holder;
        }

        private static Texture2D GlowTexture()
        {
            if (_glow != null) return _glow;
            const int size = 64;
            _glow = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float distance = new Vector2(x - (size - 1) * .5f, y - (size - 1) * .5f).magnitude / (size * .5f);
                    float alpha = Mathf.Clamp01(1f - distance);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255f * Mathf.Sqrt(alpha) * alpha));
                }
            _glow.SetPixels32(pixels);
            _glow.Apply();
            return _glow;
        }

        private void FinishReveal()
        {
            if (_pending == null) return;
            if (_reveal != null) App.StopCoroutine(_reveal);
            _reveal = null;
            _film.Stop();
            _showcase?.LookAtSky(instant: true);
            BuildResults();
            CompleteResults();
        }

        private (RectTransform Card, GameObject Face, GameObject Back)[] BuildResults()
        {
            UIFactory.ClearChildren(_results);
            var cards = new (RectTransform, GameObject, GameObject)[_pending.Rewards.Count];
            _lastCount = cards.Length;
            bool single = cards.Length == 1;
            for (int i = 0; i < cards.Length; i++)
            {
                var reward = _pending.Rewards[i];
                float left = single ? .40f : .139f + .147f * (i % 5);
                float bottom = single ? .33f : .155f + .39f * (1 - i / 5);
                var card = UIFactory.Rect(_results, "Hero reward", new Vector2(left, bottom),
                    new Vector2(left + (single ? .20f : .134f), bottom + (single ? .37f : .325f)));
                if (single) card.localRotation = Quaternion.Euler(0f, 0f, SingleTilt);

                var face = UIFactory.Rect(card, "Card face", Vector2.zero, Vector2.one);
                App.Config.Heroes.TryGetValue(reward.HeroId, out var spec);
                RewardCard(face, spec, reward, single);

                // Face-down side of the flip: the wanted poster.
                var back = UIFactory.Rect(card, "Card back", Vector2.zero, Vector2.one);
                Poster(back, "Poster", Vector2.zero, Vector2.one);
                back.gameObject.SetActive(false);
                cards[i] = (card, face.gameObject, back.gameObject);
            }
            _closeResults.interactable = false;
            _more.interactable = false;
            _resultPanel.SetActive(true);
            return cards;
        }

        private void CompleteResults()
        {
            _flash.color = Color.clear;
            _skipReveal.gameObject.SetActive(false);
            _pending = null;
            _pulling = false;
            _closeResults.interactable = true;
            Refresh();
        }

        private void CloseResults()
        {
            _resultPanel.SetActive(false);
            _artwork.SetActive(true);
            _showcase?.Select(_tabIndex, instant: true);
        }

        private Button PullButton(Transform parent,int count,string key,out Text cost)
        {
            var button = UIFactory.Button(parent,$"Triệu hồi x{count}",()=>Pull(count),Color.white,20);
            button.image.sprite = Sprite(key);
            button.GetComponentInChildren<Text>().enabled = false;
            // The button art already has the dark price plate on its left side.
            UIAssets.PlaceSprite(button.transform,"Diamond",UIAssets.LoadSprite("Home/gem"),
                new Vector2(.055f,.24f),new Vector2(.215f,.82f));
            cost = BestFit(VoyageArt.Label(button.transform,"",24), 12).At(.19f,.34f,.45f,.74f);
            var label = UIFactory.Label(button.transform,$"Triệu Hồi\nx{count}",29,TextAnchor.MiddleCenter,
                new Color(.08f,.15f,.28f)).At(.45f,-.1f,1f,1.1f);
            label.fontStyle = FontStyle.Bold;
            label.lineSpacing = .76f;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            return button;
        }

        private static Text BestFit(Text text, int min)
        {
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = min;
            text.resizeTextMaxSize = text.fontSize;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        /// <summary>Face of a summoned hero: the original summon frame for its stars, bust, stars and name plate.</summary>
        private void RewardCard(Transform face, HeroConfig spec, GachaReward reward, bool single)
        {
            var tint = RarityGlow(reward.Rarity);
            var hero = UIAssets.HeroCard(face, spec, reward.HeroId, reward.Rarity, Vector2.zero, Vector2.one);
            var frame = hero.Find("Frame").GetComponent<Image>();
            var summonFrame = Sprite("card_" + Mathf.Clamp(reward.Rarity - 1, 0, 6));
            if (summonFrame != null) frame.sprite = summonFrame;
            var halo = frame.gameObject.AddComponent<Outline>();
            halo.effectColor = new Color(tint.r,tint.g,tint.b,.7f);
            halo.effectDistance = new Vector2(5f,5f);
            var glow = UIAssets.PlaceTexture(hero,"Glow",GlowTexture(),new Vector2(-.34f,-.2f),new Vector2(1.34f,1.2f),false);
            glow.color = new Color(tint.r,tint.g,tint.b,.75f);
            glow.transform.SetAsFirstSibling();
            var bust = hero.Find("Bust") as RectTransform;
            if (bust != null)
            {
                // Fill the frame's picture window.
                bust.anchorMin = new Vector2(.055f,.246f);
                bust.anchorMax = new Vector2(.935f,.952f);
                bust.offsetMin = bust.offsetMax = Vector2.zero;
            }
            var stars = VoyageArt.Label(hero, new string('★', Mathf.Max(0, reward.Rarity)),
                single ? 34 : 24, color: new Color(1f,.93f,.45f)).At(0f, .235f, 1f, .37f);
            stars.horizontalOverflow = HorizontalWrapMode.Overflow;
            stars.GetComponent<Outline>().effectColor = new Color(.62f,.38f,.05f,.9f);
            var name = BestFit(VoyageArt.Label(hero, App.HeroName(reward.HeroId), single ? 29 : 20), 9)
                .At(.06f, .05f, .94f, .225f);
            name.GetComponent<Outline>().effectColor = Color.Lerp(tint, Color.black, .28f);
            var badge = UIFactory.Panel(hero, "Reward badge",
                reward.IsNew ? new Color(.91f, .16f, .17f) : new Color(.07f, .12f, .24f, .85f),
                reward.IsNew ? new Vector2(.58f, .93f) : new Vector2(.17f, -.115f),
                reward.IsNew ? new Vector2(1.1f, 1.045f) : new Vector2(.83f, -.012f));
            if (reward.IsNew) badge.localRotation = Quaternion.Euler(0f, 0f, -10f);
            BestFit(VoyageArt.Label(badge, reward.IsNew ? "MỚI!" : $"Mảnh +{reward.ShardCount}",
                single ? 20 : 15), 9);
        }

        private static Color RarityGlow(int rarity) =>
            rarity >= 5 ? new Color(1f, .76f, .18f) : rarity == 4 ? new Color(.76f, .28f, 1f) : new Color(.22f, .82f, 1f);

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
