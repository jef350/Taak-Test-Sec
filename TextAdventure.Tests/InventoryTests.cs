using Microsoft.VisualStudio.TestTools.UnitTesting;
using TextAdventure.Models;

namespace TextAdventure.Tests
{
    [TestClass]
    public class ItemTests
    {
        [TestMethod]
        public void Item_KanAangemaakt_Worden()
        {
            var item = new Item("zwaard", "Een scherp zwaard.");
            Assert.IsNotNull(item);
        }

        [TestMethod]
        public void Item_Naam_IsCorrect_NaAanmaak()
        {
            var verwachteNaam = "zwaard";
            var item = new Item(verwachteNaam, "Een scherp zwaard.");
            Assert.AreEqual(verwachteNaam, item.Name);
        }

        [TestMethod]
        public void Item_Beschrijving_IsCorrect_NaAanmaak()
        {
            var verwachteBeschrijving = "Een scherp zwaard.";
            var item = new Item("zwaard", verwachteBeschrijving);
            Assert.AreEqual(verwachteBeschrijving, item.Description);
        }

        [TestMethod]
        public void Item_ToString_BevattNaamEnBeschrijving()
        {
            var item = new Item("sleutel", "Een roestige sleutel.");
            var result = item.ToString();
            StringAssert.Contains(result, "sleutel");
            StringAssert.Contains(result, "Een roestige sleutel.");
        }
    }

    [TestClass]
    public class InventoryTests
    {
        [TestMethod]
        public void Inventory_KanAangemaakt_Worden()
        {
            var inventaris = new Inventory();
            Assert.IsNotNull(inventaris);
        }

        [TestMethod]
        public void Inventory_IsLeeg_NaAanmaak()
        {
            var inventaris = new Inventory();
            Assert.AreEqual(0, inventaris.Count);
        }

        [TestMethod]
        public void Inventory_ToString_MeldsLeeg_AlsGeenItems()
        {
            var inventaris = new Inventory();
            var result = inventaris.ToString();
            StringAssert.Contains(result, "leeg");
        }

        [TestMethod]
        public void Inventory_Count_IsEen_NaEenAddItem()
        {
            var inventaris = new Inventory();
            inventaris.AddItem(new Item("zwaard", "Een scherp zwaard."));
            Assert.AreEqual(1, inventaris.Count);
        }

        [TestMethod]
        public void Inventory_HasItem_ReturnsTrue_NaToevoegen()
        {
            var inventaris = new Inventory();
            inventaris.AddItem(new Item("zwaard", "Een scherp zwaard."));
            Assert.IsTrue(inventaris.HasItem("zwaard"));
        }

        [TestMethod]
        public void Inventory_HasItem_ReturnsFalse_VoorNietBestaandItem()
        {
            var inventaris = new Inventory();
            Assert.IsFalse(inventaris.HasItem("draakmunt"));
        }

        [TestMethod]
        public void Inventory_HasItem_IsCaseInsensitive()
        {
            var inventaris = new Inventory();
            inventaris.AddItem(new Item("Zwaard", "Een scherp zwaard."));
            Assert.IsTrue(inventaris.HasItem("zwaard"));
            Assert.IsTrue(inventaris.HasItem("ZWAARD"));
        }

        [TestMethod]
        public void Inventory_RemoveItem_ReturnsTrue_EnVerwijdertItem()
        {
            var inventaris = new Inventory();
            inventaris.AddItem(new Item("zwaard", "Een scherp zwaard."));
            var verwijderd = inventaris.RemoveItem("zwaard");
            Assert.IsTrue(verwijderd);
            Assert.AreEqual(0, inventaris.Count);
            Assert.IsFalse(inventaris.HasItem("zwaard"));
        }

        [TestMethod]
        public void Inventory_RemoveItem_ReturnsFalse_AlsItemNietBestaat()
        {
            var inventaris = new Inventory();
            Assert.IsFalse(inventaris.RemoveItem("onbestaanditem"));
        }

        [TestMethod]
        public void Inventory_Count_IsJuist_BijMeerdereItems()
        {
            var inventaris = new Inventory();
            inventaris.AddItem(new Item("zwaard", "Een scherp zwaard."));
            inventaris.AddItem(new Item("schild", "Een houten schild."));
            inventaris.AddItem(new Item("sleutel", "Een roestige sleutel."));
            Assert.AreEqual(3, inventaris.Count);
        }

        [TestMethod]
        public void Inventory_GetItem_ReturnsJuistItem()
        {
            var inventaris = new Inventory();
            inventaris.AddItem(new Item("magie-drankje", "Herstelt 40 HP."));
            var gevonden = inventaris.GetItem("magie-drankje");
            Assert.IsNotNull(gevonden);
            Assert.AreEqual("magie-drankje", gevonden.Name);
        }

        [TestMethod]
        public void Inventory_GetItem_ReturnsNull_AlsItemNietBestaat()
        {
            var inventaris = new Inventory();
            Assert.IsNull(inventaris.GetItem("onbestaanditem"));
        }

        [TestMethod]
        public void Inventory_ToString_BevattAlleItems()
        {
            var inventaris = new Inventory();
            inventaris.AddItem(new Item("zwaard", "Een scherp zwaard."));
            inventaris.AddItem(new Item("schild", "Een houten schild."));
            var result = inventaris.ToString();
            StringAssert.Contains(result, "zwaard");
            StringAssert.Contains(result, "schild");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Inventory_AddItem_GooitException_BijNull()
        {
            var inventaris = new Inventory();
            inventaris.AddItem(null!);
        }
    }
}