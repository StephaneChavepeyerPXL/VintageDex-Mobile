using VintageDex.Models;

namespace VintageDex.Data;

public static class DemoCards
{
    public static List<Card> All { get; } = GetCards();

    public static List<Card> Wishlist { get; } = All
        .Where(c => c.Name == "Dark Charizard" || c.Name == "Articuno" || c.Name == "Blastoise").ToList();

    public static List<Card> GetCards()
    {
        return new List<Card>
        {
            new Card { Name = "Alakazam", Number = 1, SetName = "Base Set", Image = "card_1_1.png", Count = 2 },
            new Card { Name = "Blastoise", Number = 2, SetName = "Base Set", Image = "card_1_2.png", Count = 0 },
            new Card { Name = "Chansey", Number = 3, SetName = "Base Set", Image = "card_1_3.png", Count = 1 },
            new Card { Name = "Charizard", Number = 4, SetName = "Base Set", Image = "card_1_4.png", Count = 0 },
            new Card { Name = "Clefairy", Number = 5, SetName = "Base Set", Image = "card_1_5.png", Count = 0 },
            new Card { Name = "Gyarados", Number = 6, SetName = "Base Set", Image = "card_1_6.png", Count = 1 },
            new Card { Name = "Hitmonchan", Number = 7, SetName = "Base Set", Image = "card_1_7.png", Count = 0 },
            new Card { Name = "Machamp", Number = 8, SetName = "Base Set", Image = "card_1_8.png", Count = 1 },
            new Card { Name = "Magneton", Number = 9, SetName = "Base Set", Image = "card_1_9.png", Count = 0 },
            new Card { Name = "Mewtwo", Number = 10, SetName = "Base Set", Image = "card_1_10.png", Count = 2 },
            new Card { Name = "Nidoking", Number = 11, SetName = "Base Set", Image = "card_1_11.png", Count = 0 },
            new Card { Name = "Ninetales", Number = 12, SetName = "Base Set", Image = "card_1_12.png", Count = 1 },
            new Card { Name = "Clefable", Number = 1, SetName = "Jungle", Image = "card_2_1.png", Count = 1 },
            new Card { Name = "Electrode", Number = 2, SetName = "Jungle", Image = "card_2_2.png", Count = 1 },
            new Card { Name = "Flareon", Number = 3, SetName = "Jungle", Image = "card_2_3.png", Count = 1 },
            new Card { Name = "Jolteon", Number = 4, SetName = "Jungle", Image = "card_2_4.png", Count = 1 },
            new Card { Name = "Kangaskhan", Number = 5, SetName = "Jungle", Image = "card_2_5.png", Count = 1 },
            new Card { Name = "Mr. Mime", Number = 6, SetName = "Jungle", Image = "card_2_6.png", Count = 1 },
            new Card { Name = "Nidoqueen", Number = 7, SetName = "Jungle", Image = "card_2_7.png", Count = 1 },
            new Card { Name = "Pidgeot", Number = 8, SetName = "Jungle", Image = "card_2_8.png", Count = 1 },
            new Card { Name = "Pinsir", Number = 9, SetName = "Jungle", Image = "card_2_9.png", Count = 1 },
            new Card { Name = "Scyther", Number = 10, SetName = "Jungle", Image = "card_2_10.png", Count = 1 },
            new Card { Name = "Snorlax", Number = 11, SetName = "Jungle", Image = "card_2_11.png", Count = 1 },
            new Card { Name = "Vaporeon", Number = 12, SetName = "Jungle", Image = "card_2_12.png", Count = 1 },
            new Card { Name = "Aerodactyl", Number = 1, SetName = "Fossil", Image = "card_3_1.png", Count = 2 },
            new Card { Name = "Articuno", Number = 2, SetName = "Fossil", Image = "card_3_2.png", Count = 0 },
            new Card { Name = "Ditto", Number = 3, SetName = "Fossil", Image = "card_3_3.png", Count = 2 },
            new Card { Name = "Dragonite", Number = 4, SetName = "Fossil", Image = "card_3_4.png", Count = 0 },
            new Card { Name = "Gengar", Number = 5, SetName = "Fossil", Image = "card_3_5.png", Count = 0 },
            new Card { Name = "Haunter", Number = 6, SetName = "Fossil", Image = "card_3_6.png", Count = 1 },
            new Card { Name = "Hitmonlee", Number = 7, SetName = "Fossil", Image = "card_3_7.png", Count = 0 },
            new Card { Name = "Hypno", Number = 8, SetName = "Fossil", Image = "card_3_8.png", Count = 1 },
            new Card { Name = "Kabutops", Number = 9, SetName = "Fossil", Image = "card_3_9.png", Count = 0 },
            new Card { Name = "Lapras", Number = 10, SetName = "Fossil", Image = "card_3_10.png", Count = 2 },
            new Card { Name = "Magneton", Number = 11, SetName = "Fossil", Image = "card_3_11.png", Count = 0 },
            new Card { Name = "Moltres", Number = 12, SetName = "Fossil", Image = "card_3_12.png", Count = 1 },
            new Card { Name = "Dark Alakazam", Number = 1, SetName = "Team Rocket", Image = "card_5_1.png", Count = 2 },
            new Card { Name = "Dark Arbok", Number = 2, SetName = "Team Rocket", Image = "card_5_2.png", Count = 0 },
            new Card { Name = "Dark Blastoise", Number = 3, SetName = "Team Rocket", Image = "card_5_3.png", Count = 1 },
            new Card { Name = "Dark Charizard", Number = 4, SetName = "Team Rocket", Image = "card_5_4.png", Count = 0 },
            new Card { Name = "Dark Dragonite", Number = 5, SetName = "Team Rocket", Image = "card_5_5.png", Count = 0 },
            new Card { Name = "Dark Dugtrio", Number = 6, SetName = "Team Rocket", Image = "card_5_6.png", Count = 1 },
            new Card { Name = "Dark Golbat", Number = 7, SetName = "Team Rocket", Image = "card_5_7.png", Count = 0 },
            new Card { Name = "Dark Gyarados", Number = 8, SetName = "Team Rocket", Image = "card_5_8.png", Count = 1 },
            new Card { Name = "Dark Hypno", Number = 9, SetName = "Team Rocket", Image = "card_5_9.png", Count = 0 },
            new Card { Name = "Dark Machamp", Number = 10, SetName = "Team Rocket", Image = "card_5_10.png", Count = 2 },
            new Card { Name = "Dark Magneton", Number = 11, SetName = "Team Rocket", Image = "card_5_11.png", Count = 0 },
            new Card { Name = "Dark Slowbro", Number = 12, SetName = "Team Rocket", Image = "card_5_12.png", Count = 1 },
        };
    }
}
