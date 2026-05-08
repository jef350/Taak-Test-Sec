using TextAdventure.Models;

namespace TextAdventure.Engine
{
    public class GameWorld
    {
        public Room StartRoom { get; private set; }

        public GameWorld()
        {
            StartRoom = BuildWorld();
        }

        private Room BuildWorld()
        {
            var ingang = new Room("Ingang van het kasteel",
                "Je staat in de koude stenen ingang van een verlaten kasteel. Fakkels verlichten de muren.");

            var bibliotheek = new Room("Bibliotheek",
                "Hoge boekenkasten reiken tot aan het plafond. Stof dwarrelt in het licht.");

            var wapenkamer = new Room("Wapenkamer",
                "Rijen oude wapens hangen aan de muren. Hier ruik je ijzer en oud bloed.");

            var kerker = new Room("Kerker",
                "Vochtige stenen, roestige tralies. Iets beweegt in de hoek.");

            var troonzaal = new Room("Troonzaal",
                "Een enorme zaal met een versleten troon. Dit is waar het eindgevecht plaatsvindt.");

            var geheimekamer = new Room("Geheime Kamer",
                "Een verborgen kamer achter de bibliotheek. Hier ligt een magische sleutel.");

            bibliotheek.AddItem(new Item("sleutel", "Een roestige ijzeren sleutel. Waarvoor zou die dienen?"));
            wapenkamer.AddItem(new Item("zwaard", "Een scherp zwaard. Geeft 30 schade bij aanvallen."));
            wapenkamer.AddItem(new Item("schild", "Een houten schild. Misschien nuttig?"));
            geheimekamer.AddItem(new Item("magie-drankje", "Herstelt 40 HP als je het drinkt."));
            kerker.AddItem(new Item("fakkel", "Verlicht donkere plaatsen. Lijkt decoratief."));

            var draak = new Monster("Draak", 80, 20);
            troonzaal.SetMonster(draak);

            var rat = new Monster("Reuzerat", 20, 5);
            kerker.SetMonster(rat);

            ingang.SetExit("noord", bibliotheek);
            bibliotheek.SetExit("zuid", ingang);

            ingang.SetExit("oost", wapenkamer);
            wapenkamer.SetExit("west", ingang);

            ingang.SetExit("west", kerker);
            kerker.SetExit("oost", ingang);

            bibliotheek.SetExit("oost", geheimekamer);
            geheimekamer.SetExit("west", bibliotheek);

            bibliotheek.SetExit("noord", troonzaal);
            troonzaal.SetExit("zuid", bibliotheek);

            return ingang;
        }
    }
}
