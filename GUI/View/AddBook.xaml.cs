using System.Collections.Generic;
using System.Windows;
using GUI.DTO;
using SajamKnjiga.Controller;
using SajamKnjiga.Model;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for AddBook.xaml
    /// Po uzoru na AddVehicle sa vežbi 8 (ValidationExample)
    /// </summary>
    public partial class AddBook : Window
    {
        public BookDTO Book { get; set; }
        public List<PublisherDTO> Publishers { get; set; }
        public List<AuthorDTO> Authors { get; set; }

        private readonly BooksController booksController;

        public AddBook(BooksController booksController)
        {
            InitializeComponent();

            Book = new BookDTO();
            this.booksController = booksController;

            // Liste za izbor u formi
            Publishers = new List<PublisherDTO>();
            foreach (Publisher publisher in booksController.GetAllPublishers())
                Publishers.Add(new PublisherDTO(publisher, null));

            Authors = new List<AuthorDTO>();
            foreach (Author author in booksController.GetAllAuthors())
                Authors.Add(new AuthorDTO(author));

            DataContext = this;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (Book.IsValid)
            {
                booksController.Add(Book.ToBook());
                Close();
            }
            else
            {
                MessageBox.Show("Knjiga nije dodata. Nisu sva polja ispravno popunjena.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
