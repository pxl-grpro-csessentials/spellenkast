using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Spellenkast;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    /*
     * Maak eerst de map 'Models' aan met de klassen 'Category' en 'BoardGame',
     * voeg bovenaan 'using Spellenkast.Models;' toe en haal onderstaande methode
     * uit commentaar.
     *
    private List<Category> CreateCategories()
    {
        return new List<Category>
        {
            new Category
            {
                Name = "Strategie",
                Games = new List<BoardGame>
                {
                    new BoardGame
                    {
                        Title = "Catan",
                        MinPlayers = 3,
                        MaxPlayers = 4,
                        DurationMinutes = 75,
                        Description = "Verzamel grondstoffen, ruil slim met je medespelers en bouw dorpen, steden en lange handelswegen op het eiland Catan.",
                        IsPlayed = false,
                        ImagePath = "Images/catan.png"
                    },
                    new BoardGame
                    {
                        Title = "Wingspan",
                        MinPlayers = 1,
                        MaxPlayers = 5,
                        DurationMinutes = 70,
                        Description = "Lok bijzondere vogelsoorten naar je eigen natuurreservaat en bouw krachtige combinaties op in drie verschillende leefgebieden.",
                        IsPlayed = true,
                        ImagePath = "Images/wingspan.png"
                    }
                }
            },
            new Category
            {
                Name = "Familie",
                Games = new List<BoardGame>
                {
                    new BoardGame
                    {
                        Title = "Ticket to Ride",
                        MinPlayers = 2,
                        MaxPlayers = 5,
                        DurationMinutes = 60,
                        Description = "Verzamel gekleurde treinkaarten, verbind grote steden over het hele continent en voltooi je geheime bestemmingskaarten voor bonuspunten.",
                        IsPlayed = true,
                        ImagePath = "Images/ticket.png"
                    },
                    new BoardGame
                    {
                        Title = "Azul",
                        MinPlayers = 2,
                        MaxPlayers = 4,
                        DurationMinutes = 40,
                        Description = "Kies kleurrijke keramische tegels uit de werkplaatsen van de koning en leg een zo symmetrisch mogelijk mozaiek op je eigen bord.",
                        IsPlayed = false,
                        ImagePath = "Images/azul.png"
                    }
                }
            },
            new Category
            {
                Name = "Partyspel & Co-op",
                Games = new List<BoardGame>
                {
                    new BoardGame
                    {
                        Title = "Codenames",
                        MinPlayers = 4,
                        MaxPlayers = 8,
                        DurationMinutes = 20,
                        Description = "Geef als spymaster een slimme aanwijzing van precies een woord om jouw team alle juiste geheimagenten op tafel te laten raden.",
                        IsPlayed = false,
                        ImagePath = "Images/codenames.png"
                    },
                    new BoardGame
                    {
                        Title = "Pandemic",
                        MinPlayers = 2,
                        MaxPlayers = 4,
                        DurationMinutes = 45,
                        Description = "Werk als een internationaal team van specialisten samen om vier besmettelijke ziektes wereldwijd onder controle te houden en te genezen.",
                        IsPlayed = false,
                        ImagePath = "Images/pandemic.png"
                    }
                }
            }
        };
    }
    */
}
