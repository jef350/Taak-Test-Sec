# Mini Text Adventure - Testing Project

## Overzicht

Dit is een tekst-avonturenspel geschreven in **C# (.NET 8)**. De speler navigeert door 6 kamers, pakt items op, vecht tegen monsters en probeert de draak in de troonzaal te verslaan.

---

## Projectstructuur

```
TextAdventure/
├── TextAdventure/                  ← Het spel zelf
│   ├── Models/
│   │   ├── Item.cs                 ← Item klasse
│   │   ├── Inventory.cs            ← Inventaris klasse
│   │   ├── Monster.cs              ← Monster klasse
│   │   ├── Room.cs                 ← Kamer klasse
│   │   └── Player.cs               ← Speler klasse
│   ├── Engine/
│   │   ├── GameWorld.cs            ← Bouwt de 6 kamers en wereld
│   │   └── GameEngine.cs           ← Verwerkt commando's en spellogica
│   └── Program.cs                  ← Ingangspunt (console)
│
├── TextAdventure.Tests/            ← Alle testbestanden
│   ├── UnitTests.cs                ← Unit tests (Item, Inventory, Monster, Room, Player)
│   ├── IntegrationTests.cs         ← Integratietesten (GameEngine + klassen samen)
│   ├── BddTests.cs                 ← BDD acceptatietesten (scenario's)
│   └── Features/
│       └── TextAdventure.feature   ← Gherkin feature bestand
│
└── TextAdventure.sln               ← Solution bestand
```

---

## Het spel starten

### Via Visual Studio
1. Open `TextAdventure.sln`
2. Zet `TextAdventure` als startup project
3. Druk op **F5** of klik op **Run**

### Via de terminal
```bash
cd TextAdventure
dotnet run
```

---

## Commando's in het spel

| Commando           | Beschrijving                          |
|--------------------|---------------------------------------|
| `ga [richting]`    | Beweeg naar noord, zuid, oost of west |
| `pak [item]`       | Pak een item op uit de huidige kamer  |
| `inventaris`       | Bekijk je inventaris                  |
| `kijk`             | Bekijk de huidige kamer opnieuw       |
| `aanval`           | Val het monster in de kamer aan       |
| `drink [item]`     | Drink een item (bv. magie-drankje)    |
| `status`           | Bekijk je HP en inventaris            |
| `help`             | Toon alle commando's                  |
| `stop`             | Stop het spel                         |

---

## Kaart van het kasteel

```
         [Troonzaal]  ← EINDBAAS: Draak (80 HP)
              |
         [Bibliotheek] — [Geheime Kamer] (magie-drankje)
              |
[Kerker] — [Ingang] — [Wapenkamer] (zwaard, schild)
  (rat)      ↑
           START
```

---

## Winnen en Verliezen

- **Winnen**: Verslaan de **Draak** in de **Troonzaal**
- **Verliezen**: Je HP daalt tot 0

**Tip**: Pak eerst het **zwaard** in de Wapenkamer (30 schade) en het **magie-drankje** in de Geheime Kamer (herstelt 40 HP) voor je de Draak aanvalt!

---

## Testen uitvoeren

### Via Visual Studio
- Open **Test Explorer** → **Run All Tests**

### Via de terminal
```bash
cd TextAdventure.Tests
dotnet test
```

---

## Testaanpak

### Unit Tests (`UnitTests.cs`)
Testen afzonderlijke klassen in isolatie:
- **ItemTests** – aanmaak, toString
- **InventoryTests** – toevoegen, verwijderen, zoeken, case-insensitive
- **MonsterTests** – schade, dood, aanval
- **RoomTests** – items, uitgangen, monster
- **PlayerTests** – schade, genezing, bewegen, oppakken, aanvalskracht

### Integratietesten (`IntegrationTests.cs`)
Testen de samenwerking tussen klassen via de `GameEngine`:
- Item oppakken → verschijnt in inventaris
- Bewegen → kamer wisselt correct
- Monster verslaan → win-conditie
- Speler sterft → verlies-conditie
- Drankje drinken → HP herstelt

### BDD Acceptatietesten (`BddTests.cs` + `TextAdventure.feature`)
Testen volledige spelscenario's vanuit gebruikersperspectief:
- Scenario 1: Speler wint met zwaard
- Scenario 2: Speler verliest bij sterk monster
- Scenario 3: Item oppakken → in inventaris
- Scenario 4: Niet kunnen bewegen met monster
- Scenario 5: Drankje drinken herstelt HP
