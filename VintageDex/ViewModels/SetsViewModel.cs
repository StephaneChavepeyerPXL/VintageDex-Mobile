using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using VintageDex.Models;

namespace VintageDex.ViewModels
{
    public class SetsViewModel
    {
        public ObservableCollection<CardSet> CardSets { get; set; }

        public SetsViewModel()
        {
            CardSets = new ObservableCollection<CardSet>
        {
            new CardSet
            {
                Name = "Base Set",
                ReleaseYear = 1999,
                Image = "set_base.png",
                OwnedCards = 36,
                TotalCards = 102
            },
            new CardSet
            {
                Name = "Jungle",
                ReleaseYear = 1999,
                Image = "set_jungle.png",
                OwnedCards = 64,
                TotalCards = 64
            },
            new CardSet
            {
                Name = "Fossil",
                ReleaseYear = 1999,
                Image = "set_fossil.png",
                OwnedCards = 51,
                TotalCards = 62
            },
            new CardSet
            {
                Name = "Team Rocket",
                ReleaseYear = 2000,
                Image = "set_rocket.png",
                OwnedCards = 37,
                TotalCards = 83
            }
        };
        }
    }
}
