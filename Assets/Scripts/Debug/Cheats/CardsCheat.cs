using System.Linq;
using MobileConsole;
using StandaloneHumster;

namespace TopCore
{
    [ExecutableCommand(name = "Cheats/Cards Cheat")]
    public class CardsCheat : Command
    {
        [Dropdown(nameof(GetAllCards))]
        public string cardIdToUnlock;
        public int cardCount = 1;
        public int rank;
        public bool collectRankCards;
        public bool upgradeAllCards;
        public bool unlockAllCards;

        public override void Execute()
        {
            if (collectRankCards)
            {
                var cards = Settings.Get<CardLibrary>().cards.Where(c => c.rankToUnlock <= rank);
                foreach (var card in cards)
                {
                    card.AddCard(1);
                }
            }

            if (!string.IsNullOrEmpty(cardIdToUnlock))
            {
                Settings.Get<CardLibrary>().GetCard(cardIdToUnlock).AddCard(cardCount);
            }

            if (upgradeAllCards)
            {
                var cards = Settings.Get<CardLibrary>().cards;
                foreach (var card in cards)
                {
                    card.UpgradeMax();
                }
            }

            if (unlockAllCards)
            {
                var cards = Settings.Get<CardLibrary>().cards;
                foreach (var card in cards)
                {
                    if (!card.isCollected)
                    {
                        card.AddCard(1);
                    }
                }
            }
        }

        public string[] GetAllCards()
        {
            return Settings.Get<CardLibrary>().cards.Select(c => c.id).OrderBy(c => c).ToArray();
        }
    }
}