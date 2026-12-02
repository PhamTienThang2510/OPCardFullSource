using System;
using System.Collections.Generic;
using Game.Client.Data;
using GameProto.Core.Protocol;
using UnityEngine;

namespace Game.Client.Network
{
    /// <summary>
    /// Typed calls for every msgId (docs/CONTRACT.md §2). On success the response is applied to
    /// <see cref="StateCache"/> before the callback runs. Also re-connects and re-logs in with the
    /// session token after an unexpected disconnect.
    /// </summary>
    public sealed class GameApi
    {
        private readonly NetworkClient _net;
        private readonly StateCache _state;
        private string _url;
        private float _reconnectIn = -1f;
        private float _backoff = 1f;
        private Action<Response> _onConnect;

        public const float MaxBackoff = 15f;

        public NetworkClient Net => _net;
        public bool Reconnecting => _reconnectIn >= 0f;

        public event Action<string> ConnectionLost;
        public event Action Reconnected;

        public GameApi(NetworkClient net, StateCache state)
        {
            _net = net;
            _state = state;
            _net.Connected += OnConnected;
            _net.Disconnected += OnDisconnected;
        }

        /// <summary>Connects; <paramref name="onConnect"/> gets an Ok response or a Disconnected failure.</summary>
        public void Connect(string url, Action<Response> onConnect)
        {
            _url = url;
            _reconnectIn = -1f;
            _onConnect = onConnect;
            _net.Connect(url);
        }

        public void Logout()
        {
            _reconnectIn = -1f;
            _onConnect = null;
            _net.Close();
            _state.Clear();
        }

        public void Tick(float deltaTime)
        {
            _net.Tick();
            if (_reconnectIn < 0f) return;
            _reconnectIn -= deltaTime;
            if (_reconnectIn < 0f && !_net.IsConnecting && !_net.IsConnected)
            {
                _onConnect = null;
                _net.Connect(_url);
            }
        }

        private void OnConnected()
        {
            var cb = _onConnect;
            _onConnect = null;
            if (cb != null)
            {
                cb(new Response { Code = 0 });
                return;
            }
            // Automatic reconnect: restore the session with the token.
            if (_state.Player.Token == null) return;
            Login(new LoginReq { Token = _state.Player.Token }, r =>
            {
                if (r.Ok)
                {
                    _backoff = 1f;
                    Reconnected?.Invoke();
                }
                else
                {
                    Debug.LogWarning($"[Net] Re-login failed: {r.Message}");
                }
            });
        }

        private void OnDisconnected(string reason)
        {
            var cb = _onConnect;
            _onConnect = null;
            if (cb != null)
            {
                cb(new Response { Code = Response.Disconnected, Payload = new Newtonsoft.Json.Linq.JObject { ["message"] = reason } });
                return;
            }
            if (!_state.Player.LoggedIn) return;
            ConnectionLost?.Invoke(reason);
            _reconnectIn = _backoff;
            _backoff = Mathf.Min(_backoff * 2f, MaxBackoff);
        }

        private void Call<TResp>(int msgId, object req, Action<TResp> apply, Action<Response> done)
        {
            _net.Request(msgId, req, r =>
            {
                if (r.Ok)
                {
                    try
                    {
                        apply(r.As<TResp>());
                    }
                    catch (Exception ex)
                    {
                        Debug.LogException(ex);
                    }
                }
                done?.Invoke(r);
            });
        }

        public void Login(LoginReq req, Action<Response> done) =>
            Call<LoginResp>(MsgIds.Login, req, _state.ApplyLogin, done);

        public void HeroList(Action<Response> done) =>
            Call<HeroListResp>(MsgIds.HeroList, new HeroListReq(), _state.ApplyHeroList, done);

        public void LevelUp(long heroUid, int times, Action<Response> done) =>
            Call<HeroLevelUpResp>(MsgIds.HeroLevelUp, new HeroLevelUpReq { HeroUid = heroUid, Times = times }, _state.ApplyLevelUp, done);

        public void StarUp(long heroUid, Action<Response> done) =>
            Call<HeroStarUpResp>(MsgIds.HeroStarUp, new HeroStarUpReq { HeroUid = heroUid }, _state.ApplyStarUp, done);

        public void Liberate(long heroUid, Action<Response> done) =>
            Call<HeroLiberateResp>(MsgIds.HeroLiberate, new HeroLiberateReq { HeroUid = heroUid }, _state.ApplyLiberate, done);

        public void Break(long heroUid, Action<Response> done) =>
            Call<HeroBreakResp>(MsgIds.HeroBreak, new HeroBreakReq { HeroUid = heroUid }, _state.ApplyBreak, done);

        public void EquipList(Action<Response> done) =>
            Call<EquipListResp>(MsgIds.EquipList, new EquipListReq(), _state.ApplyEquipList, done);

        public void EquipPutOn(long equipUid, long heroUid, Action<Response> done) =>
            Call<EquipChangeResp>(MsgIds.EquipPutOn, new EquipPutOnReq { EquipUid = equipUid, HeroUid = heroUid }, _state.ApplyEquipChange, done);

        public void EquipTakeOff(long equipUid, Action<Response> done) =>
            Call<EquipChangeResp>(MsgIds.EquipTakeOff, new EquipTakeOffReq { EquipUid = equipUid }, _state.ApplyEquipChange, done);

        public void SetFormation(List<FormationSlot> slots, Action<Response> done) =>
            Call<FormationSetResp>(MsgIds.FormationSet, new FormationSetReq { Slots = slots }, _state.ApplyFormation, done);

        public void GachaPull(int bannerId, int count, Action<Response> done) =>
            Call<GachaPullResp>(MsgIds.GachaPull, new GachaPullReq { BannerId = bannerId, Count = count }, _state.ApplyGacha, done);

        public void StartBattle(int stageId, Action<Response> done) =>
            Call<BattleStartResp>(MsgIds.BattleStart, new BattleStartReq { StageId = stageId }, _state.ApplyBattle, done);

        // ---- daily activities, mail, shop, arena (CONTRACT §2: 1601–1902) ----

        public void SignInClaim(Action<Response> done) =>
            Call<SignInClaimResp>(MsgIds.SignInClaim, new SignInClaimReq(), _state.ApplySignIn, done);

        public void IdleClaim(Action<Response> done) =>
            Call<IdleClaimResp>(MsgIds.IdleClaim, new IdleClaimReq(), _state.ApplyIdle, done);

        public void MailList(Action<Response> done) =>
            Call<MailListResp>(MsgIds.MailList, new MailListReq(), _state.ApplyMailList, done);

        /// <param name="mailId">0 = every unclaimed mail.</param>
        public void MailClaim(long mailId, Action<Response> done) =>
            Call<MailClaimResp>(MsgIds.MailClaim, new MailClaimReq { MailId = mailId }, _state.ApplyMailClaim, done);

        public void ShopList(Action<Response> done) =>
            Call<ShopListResp>(MsgIds.ShopList, new ShopListReq(), _state.ApplyShopList, done);

        public void ShopBuy(int shopId, int count, Action<Response> done) =>
            Call<ShopBuyResp>(MsgIds.ShopBuy, new ShopBuyReq { ShopId = shopId, Count = count }, _state.ApplyShopBuy, done);

        public void GoldInfo(Action<Response> done) =>
            _net.Request(MsgIds.GoldInfo, new GoldInfoReq(), done);

        public void GoldBuy(int id, Action<Response> done) =>
            Call<GoldBuyResp>(MsgIds.GoldBuy, new GoldBuyReq { Id = id }, _state.ApplyGoldBuy, done);

        public void ArenaInfo(Action<Response> done) =>
            Call<ArenaInfoResp>(MsgIds.ArenaInfo, new ArenaInfoReq(), _state.ApplyArenaInfo, done);

        public void ArenaFight(long opponentId, Action<Response> done) =>
            Call<ArenaFightResp>(MsgIds.ArenaFight, new ArenaFightReq { OpponentId = opponentId }, _state.ApplyArenaFight, done);

        public void BaratieInfo(Action<Response> done) =>
            Call<BaratieInfoResp>(MsgIds.BaratieInfo, new BaratieInfoReq(), _state.ApplyBaratieInfo, done);

        public void BaratieFight(int type, Action<Response> done) =>
            Call<BaratieFightResp>(MsgIds.BaratieFight, new BaratieFightReq { Type = type }, _state.ApplyBaratieFight, done);

        public void BaratieSweep(int type, Action<Response> done) =>
            Call<BaratieSweepResp>(MsgIds.BaratieSweep, new BaratieSweepReq { Type = type }, _state.ApplyBaratieSweep, done);

        public void BaratieSweepFree(Action<Response> done) =>
            Call<BaratieSweepFreeResp>(MsgIds.BaratieSweepFree, new BaratieSweepFreeReq(), _state.ApplyBaratieSweepFree, done);

        public void TowerInfo(Action<Response> done) =>
            Call<TowerInfoResp>(MsgIds.TowerInfo, new TowerInfoReq(), _state.ApplyTowerInfo, done);

        public void TowerFight(Action<Response> done) =>
            Call<TowerFightResp>(MsgIds.TowerFight, new TowerFightReq(), _state.ApplyTowerFight, done);

        public void TowerRaid(Action<Response> done) =>
            Call<TowerRaidResp>(MsgIds.TowerRaid, new TowerRaidReq(), _state.ApplyTowerRaid, done);

        public void TowerRank(int floor, Action<Response> done) =>
            Call<TowerRankResp>(MsgIds.TowerRank, new TowerRankReq { Floor = floor }, _ => { }, done);

        public void IdleTimeClaim(Action<Response> done) =>
            Call<IdleTimeClaimResp>(MsgIds.IdleTimeClaim, new IdleTimeClaimReq(), _state.ApplyIdleTime, done);

        public void WheelInfo(Action<Response> done) =>
            Call<WheelInfoResp>(MsgIds.WheelInfo, new WheelInfoReq(), _state.ApplyWheelInfo, done);

        public void WheelSpin(int type, bool multi, Action<Response> done) =>
            Call<WheelSpinResp>(MsgIds.WheelSpin, new WheelSpinReq { Type = type, Multi = multi }, _state.ApplyWheelSpin, done);

        public void WheelBoxClaim(int type, int index, Action<Response> done) =>
            Call<WheelBoxClaimResp>(MsgIds.WheelBoxClaim, new WheelBoxClaimReq { Type = type, Index = index }, _state.ApplyWheelBox, done);
    }
}
