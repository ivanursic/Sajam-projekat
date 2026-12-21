using System.Collections.ObjectModel;
using System.Windows;
using GUI.DTO;
using SajamKnjiga.Controller;
using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// Po uzoru na MainWindow sa vežbi 8 (ValidationExample)
    /// </summary>
    public partial class MainWindow : Window, IObserver
    {
        public ObservableCollection<BookDTO> Books { get; set; }
        public BookDTO? SelectedBook { get; set; }

        private readonly BooksController booksController;

        public MainWindow()
        {
            InitializeComponent();
            SetWindowSize();

            Books = new ObservableCollection<BookDTO>();

            BooksDAO booksDAO = new BooksDAO();
            booksController = new BooksController(booksDAO);
            booksController.Subscribe(this);

            DataContext = this;
            Update();
        }

        public void Update()
        {
            Books.Clear();
            foreach (Book book in booksController.GetAllBooks()) Books.Add(new BookDTO(book));
        }

        // Prozor na početku zauzima 3/4 širine i visine ekrana.
        // Referenca: https://learn.microsoft.com/en-us/dotnet/api/system.windows.systemparameters
        private void SetWindowSize()
        {
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;
        }
    }
}
