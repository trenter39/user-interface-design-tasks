using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;

namespace CardDeck
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<PlayingCard> Cards { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            string[] suits = { "Diamonds", "Clubs", "Hearts", "Spades" };
            string[] values = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K"};

            Cards = new ObservableCollection<PlayingCard>(
                suits.SelectMany(suit => values.Select(value => new PlayingCard {
                    Suit = suit,
                    Value = value
                }))
            );
        }

    }
    public class PlayingCard
    {
       public required string Value { get; set; }
       public required string Suit { get; set; }
       public string SuitSymbol => Suit switch
       {
           "Hearts" => "♥",
           "Diamonds" => "♦",
           "Clubs" => "♣",
           "Spades" => "♠",
           _ => "?"
       };
       public Brush SuitColor => Suit switch {
           "Hearts" or "Diamonds" => Brushes.Red,
           "Clubs" or "Spades" => Brushes.Black,
           _ => Brushes.Gray
       };
    }
}