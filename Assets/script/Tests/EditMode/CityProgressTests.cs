using Morgen.Core;
using NUnit.Framework;

namespace Morgen.Tests
{
    public sealed class CityProgressTests
    {
        [Test]
        public void ExistingSaveResumesAtNextCity()
        {
            var progress = new CityProgress(CityCatalog.All, 60, 2);
            Assert.AreEqual("Пермь", progress.Next.Name);
            Assert.IsTrue(progress.TryBuyNext());
            Assert.AreEqual("Тольятти", progress.Next.Name);
            Assert.AreEqual(0, progress.Balance);
        }

        [Test]
        public void RejectedPurchaseCannotChangeSave()
        {
            var progress = new CityProgress(CityCatalog.All, 49, 0);
            progress.Changed += () => Assert.Fail("Unexpected save");
            Assert.IsFalse(progress.TryBuyNext());
            Assert.AreEqual(49, progress.Balance);
            Assert.AreEqual(0, progress.Purchased);
        }

        [Test]
        public void OriginalCitiesKeepTheirPricesAndOrder()
        {
            var progress = new CityProgress(CityCatalog.All, 710, 0);
            int saves = 0;
            progress.Changed += () => saves++;
            int[] prices = { 50, 50, 60, 60, 70, 70, 80, 80, 90, 100 };
            foreach (int price in prices)
            {
                Assert.AreEqual(price, progress.Next.Price);
                Assert.IsTrue(progress.TryBuyNext());
            }
            Assert.AreEqual(0, progress.Balance);
            Assert.IsTrue(progress.IsComplete);
            Assert.IsFalse(progress.TryBuyNext());
            Assert.AreEqual(10, saves);
        }
    }
}
