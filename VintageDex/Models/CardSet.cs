using System;
using System.Collections.Generic;
using System.Text;

namespace VintageDex.Models
{
    public class CardSet
    {
        public string Name { get; set; }
        public int ReleaseYear { get; set; }
        public string Image { get; set; }
        public int OwnedCards { get; set; }
        public int TotalCards { get; set; }

        public double Progress => TotalCards > 0 ? (double)OwnedCards / TotalCards : 0;
        public string CardCount => $"{OwnedCards} / {TotalCards}";
        public string ProgressPercentage => $"{Progress:P0}";

        public bool IsComplete => TotalCards > 0 && OwnedCards == TotalCards;
    }
}
