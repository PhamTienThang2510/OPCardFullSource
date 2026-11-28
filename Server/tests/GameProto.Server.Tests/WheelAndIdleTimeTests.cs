using GameProto.Core.Protocol;

namespace GameProto.Server.Tests;

/// <summary>CONTRACT §2.3 — 2101–2103 lucky wheel and 1603 IDLE_TIME_CLAIM over a real WebSocket.</summary>
public class WheelAndIdleTimeTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    private static int FreeLeft(System.Text.Json.JsonElement wheel) => wheel.GetProperty("freeLeft").GetInt32();
    private static int Points(System.Text.Json.JsonElement wheel) => wheel.GetProperty("points").GetInt32();

    [Fact]
    public async Task Wheel_FreeSpinThenTickets_PointsAndBoxes()
    {
        f.Random.IntFn = n => n - 1; // always the last slot: place 8 = 3 shards of hero 1001
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        Assert.Equal(10, login.GetProperty("items").Item(1004));

        var info = await c.CallOkAsync(MsgIds.WheelInfo);
        var normal = info.GetProperty("wheels").EnumerateArray().Single(w => w.GetProperty("type").GetInt32() == 1);
        Assert.Equal((1, 0), (FreeLeft(normal), Points(normal)));

        var r = await c.CallOkAsync(MsgIds.WheelSpin, new { type = 1, multi = false });
        Assert.True(r.GetProperty("free").GetBoolean());
        Assert.Equal(8, r.GetProperty("results").EnumerateArray().Single().GetProperty("place").GetInt32());
        Assert.Equal(3, r.GetProperty("items").Item(2001));
        Assert.Equal((0, 10), (FreeLeft(r.GetProperty("wheel")), Points(r.GetProperty("wheel"))));

        r = await c.CallOkAsync(MsgIds.WheelSpin, new { type = 1, multi = false });
        Assert.False(r.GetProperty("free").GetBoolean());
        Assert.Equal(9, r.GetProperty("items").Item(1004));

        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.WheelSpin, new { type = 1, multi = true })); // 12 bait needed
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.WheelSpin, new { type = 9 }));
        Assert.Equal(ErrorCodes.PointsRequired, await c.CallErrAsync(MsgIds.WheelBoxClaim, new { type = 1, index = 0 }));

        await c.CallOkAsync(MsgIds.ShopBuy, new { shopId = 7, count = 3 }); // 3 bait for 60 gem
        r = await c.CallOkAsync(MsgIds.WheelSpin, new { type = 1, multi = true });
        Assert.Equal(15, r.GetProperty("results").GetArrayLength());
        Assert.Equal(0, r.GetProperty("items").Item(1004));
        Assert.Equal(3 + 3 + 45, r.GetProperty("items").Item(2001));
        Assert.Equal(170, Points(r.GetProperty("wheel")));

        long gem = r.Gem();
        r = await c.CallOkAsync(MsgIds.WheelBoxClaim, new { type = 1, index = 0 });
        Assert.Equal(gem + 50, r.Gem());
        Assert.Equal([0], r.GetProperty("wheel").GetProperty("boxesClaimed").EnumerateArray().Select(x => x.GetInt32()));
        Assert.Equal(ErrorCodes.AlreadyClaimed, await c.CallErrAsync(MsgIds.WheelBoxClaim, new { type = 1, index = 0 }));
        Assert.Equal(ErrorCodes.PointsRequired, await c.CallErrAsync(MsgIds.WheelBoxClaim, new { type = 1, index = 1 }));
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.WheelBoxClaim, new { type = 1, index = 5 }));

        f.Time.Advance(TimeSpan.FromDays(1));
        info = await c.CallOkAsync(MsgIds.WheelInfo);
        normal = info.GetProperty("wheels").EnumerateArray().Single(w => w.GetProperty("type").GetInt32() == 1);
        Assert.Equal((1, 170), (FreeLeft(normal), Points(normal)));
    }

    [Fact]
    public async Task Wheel_HeroReward_NewThenShards()
    {
        f.Random.IntFn = _ => 40000; // special wheel: weights 10000×2, 5000×2, 10000 → place 6 = hero 10630
        try
        {
            var (c, _) = await f.LoginAsync();
            using var _c = c;
            var r = await c.CallOkAsync(MsgIds.WheelSpin, new { type = 2, multi = false });
            Assert.False(r.GetProperty("free").GetBoolean());
            Assert.Equal(10630, r.GetProperty("newHeroes").EnumerateArray().Single().GetProperty("heroId").GetInt32());
            Assert.Equal(1, r.GetProperty("items").Item(1005));

            r = await c.CallOkAsync(MsgIds.WheelSpin, new { type = 2, multi = false });
            Assert.Equal(0, r.GetProperty("newHeroes").GetArrayLength());
            Assert.Equal(10, r.GetProperty("items").Item(1000 + 10630)); // heroDuplicateShards
            Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.WheelSpin, new { type = 2, multi = false }));
            var heroes = await c.CallOkAsync(MsgIds.HeroList);
            Assert.Single(heroes.GetProperty("heroes").EnumerateArray(), h => h.GetProperty("heroId").GetInt32() == 10630);
        }
        finally { f.Random.IntFn = n => n - 1; }
    }

    [Fact]
    public async Task IdleTime_MilestonesFollowTotalIdleTime()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        Assert.Equal(0, login.GetProperty("idle").L("totalSeconds"));
        Assert.Equal(ErrorCodes.AlreadyClaimed, await c.CallErrAsync(MsgIds.IdleTimeClaim));

        f.Time.Advance(TimeSpan.FromMinutes(30));
        var r = await c.CallOkAsync(MsgIds.IdleClaim);
        Assert.Equal(1800, r.GetProperty("idle").L("totalSeconds"));
        r = await c.CallOkAsync(MsgIds.IdleTimeClaim);
        Assert.Equal(login.Gem() + 50, r.Gem());
        Assert.Equal(1, r.GetProperty("idle").GetProperty("timeClaimed").GetInt32());
        Assert.Equal(ErrorCodes.AlreadyClaimed, await c.CallErrAsync(MsgIds.IdleTimeClaim));

        f.Time.Advance(TimeSpan.FromHours(20)); // capped at 12 h → 45 000 s = 750 min: Time 120 and 240 reached, 790 not yet
        await c.CallOkAsync(MsgIds.IdleClaim);
        r = await c.CallOkAsync(MsgIds.IdleTimeClaim);
        Assert.Equal(50000, r.GetProperty("rewards").Item(1));
        Assert.Equal(50000, r.GetProperty("rewards").Item(8001));
        Assert.Equal(3, r.GetProperty("idle").GetProperty("timeClaimed").GetInt32());

        f.Time.Advance(TimeSpan.FromHours(1));
        await c.CallOkAsync(MsgIds.IdleClaim);
        r = await c.CallOkAsync(MsgIds.IdleTimeClaim); // 810 min ≥ 790: hero Koby
        Assert.Equal(10150, r.GetProperty("newHeroes").EnumerateArray().Single().GetProperty("heroId").GetInt32());
    }
}
