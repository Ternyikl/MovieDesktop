using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MovieDesktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// Console-os futatáshoz: MovieDesktop Debug Properties Debugging Command line arguments: --cli
    public partial class MainWindow : Window
    {
        private Statisztika statisztika = new Statisztika(false);
        private List<Movie> movies = new List<Movie>();
        private Movie? selectedMovie;
        public MainWindow()
        {
            InitializeComponent();
            movies = statisztika.ImportData();
            LoadData();
        }

        private void LoadData()
        {
            dg_movies.ItemsSource = movies;
        }

        private void btn_row_select_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.DataContext is not Movie movie)
                return;

            selectedMovie = movie;
            dg_movies.SelectedItem = movie;

            tb_Title.Text = movie.Title;
            tb_Genre.Text = movie.Genre;
            tb_Year.Text = movie.Year.ToString();
            tb_Rating.Text = movie.Rating.ToString(CultureInfo.CurrentCulture);
        }

        private void btn_update_Click(object sender, RoutedEventArgs e)
        {
            if (selectedMovie == null)
            {
                MessageBox.Show("Először válasszon ki egy filmet a táblázatból a Módosítás gombbal!",
                                "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string title = tb_Title.Text.Trim();
            string genre = tb_Genre.Text.Trim();
            string yearText = tb_Year.Text.Trim();
            string ratingText = tb_Rating.Text.Trim();

            if (title == "" || genre == "" || yearText == "" || ratingText == "")
            {
                MessageBox.Show("Minden mezőt ki kell tölteni!",
                                "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(yearText, out int year))
            {
                MessageBox.Show("A megjelenés évének számnak kell lennie!",
                                "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(ratingText.Replace(',', '.'), NumberStyles.Float,
                                 CultureInfo.InvariantCulture, out double rating))
            {
                MessageBox.Show("Az értékelésnek számnak kell lennie!",
                                "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            statisztika.UpdateMovie(new Movie(selectedMovie.Id, title, genre, year, rating));

            movies = statisztika.ImportData();
            LoadData();

            tb_Title.Clear();
            tb_Genre.Clear();
            tb_Year.Clear();
            tb_Rating.Clear();
            selectedMovie = null;

            MessageBox.Show("A film módosítása sikeres volt!",
                            "Siker", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}