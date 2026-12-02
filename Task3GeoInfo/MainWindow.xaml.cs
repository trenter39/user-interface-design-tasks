using System.Windows;

namespace GeoInfo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            List<Item> items = new List<Item>
            {
                new Item{Content = "Kyiv", Tip = "Capital of Ukraine"},
                new Item{Content = "London", Tip = "Famous Big Ben"},
                new Item{Content = "Paris", Tip = "Eiffel Tower"},
                new Item{Content = "New York", Tip = "Statue of Liberty"},
                new Item{Content = "Tokyo", Tip = "Mount Fuji"},
                new Item{Content = "Barcelona", Tip = "Sagrada Familia"},
                new Item{Content = "Sydney", Tip = "Opera House"},
                new Item{Content = "Rome", Tip = "Colosseum"},
                new Item{Content = "Cairo", Tip = "Pyramids of Giza"},
                new Item{Content = "Berlin", Tip = "Brandenburg Gate"},
                new Item{Content = "Amsterdam", Tip = "Canals and tulips"},
                new Item{Content = "Prague", Tip = "Charles Bridge"},
                new Item{Content = "Vienna", Tip = "Schönbrunn Palace"},
                new Item{Content = "Athens", Tip = "Acropolis"},
                new Item{Content = "Rio de Janeiro", Tip = "Christ the Redeemer statue"},
            };

            ToolTipsList.ItemsSource = items;

        }
        public class Item
        {
            public required string Content { get; set; }
            public required string Tip { get; set; }
        }
    }
}