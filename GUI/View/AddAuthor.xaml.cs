using System.Windows;
using GUI.DTO;
using SajamKnjiga.Controller;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for AddAuthor.xaml
    /// Po uzoru na AddVehicle sa vežbi 8 (ValidationExample)
    /// </summary>
    public partial class AddAuthor : Window
    {
        public AuthorDTO Author { get; set; }

        private readonly AuthorsController authorsController;

        public AddAuthor(AuthorsController authorsController)
        {
            InitializeComponent();

            Author = new AuthorDTO();
            this.authorsController = authorsController;

            DataContext = this;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (Author.IsValid)
            {
                authorsController.Add(Author.ToAuthor(), Author.ToAddress());
                Close();
            }
            else
            {
                MessageBox.Show("Autor nije dodat. Nisu sva polja ispravno popunjena.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
