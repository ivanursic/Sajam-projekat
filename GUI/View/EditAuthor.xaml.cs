using System.Windows;
using GUI.DTO;
using SajamKnjiga.Controller;
using SajamKnjiga.Model;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for EditAuthor.xaml
    /// Po uzoru na AddVehicle sa vežbi 8 (ValidationExample)
    /// </summary>
    public partial class EditAuthor : Window
    {
        public AuthorDTO Author { get; set; }

        private readonly AuthorsController authorsController;

        public EditAuthor(AuthorsController authorsController, Author author)
        {
            InitializeComponent();

            Author = new AuthorDTO(author, authorsController.GetAddress(author));
            this.authorsController = authorsController;

            DataContext = this;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (Author.IsValid)
            {
                // Šef izdavača mora da ima najmanje 5 godina iskustva (isto pravilo kao u AuthorConsoleView)
                Author author = Author.ToAuthor();
                if (author.YearsOfExperience < 5 && authorsController.IsHeadAuthor(author.Id))
                {
                    MessageBox.Show("Ovaj autor je šef izdavača, pa mora da ima najmanje 5 godina iskustva.", "Izmena autora", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                authorsController.Update(author, Author.ToAddress());
                Close();
            }
            else
            {
                MessageBox.Show("Autor nije izmenjen. Nisu sva polja ispravno popunjena.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
