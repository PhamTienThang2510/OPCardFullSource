using System.Linq;
using Game.Client.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.Tests
{
    public class GoldExchangeUiTests
    {
        [Test]
        public void OpeningOfflineShowsThreeIllustratedCardsAndDisablesPurchases()
        {
            var owner = new GameObject("GoldExchangeUiTest");
            try
            {
                var app = owner.AddComponent<GameApp>();
                var screen = app.UI.Push(new GoldExchangeScreen());
                var board = screen.Root.Find("GoldBoard");
                Assert.That(board, Is.Not.Null);
                for (int id = 1; id <= 3; id++)
                {
                    var card = board.Find("GoldPack_" + id);
                    Assert.That(card, Is.Not.Null);
                    Assert.That(card.GetComponentsInChildren<Image>().Any(image => image.sprite != null &&
                        image.sprite.name == "ui_gold_" + id), Is.True, "Original portrait for pack " + id);
                    Assert.That(board.Find("GoldBuy_" + id).GetComponent<Button>().interactable, Is.False);
                }
            }
            finally
            {
                Object.Destroy(owner);
            }
        }
    }
}
