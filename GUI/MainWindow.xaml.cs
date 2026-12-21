using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using GUI.DTO;
using GUI.View;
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
        public ObservableCollection<VisitorDTO> Visitors { get; set; }
        public VisitorDTO? SelectedVisitor { get; set; }

        public ObservableCollection<AuthorDTO> Authors { get; set; }
        public AuthorDTO? SelectedAuthor { get; set; }

        public ObservableCollection<BookDTO> Books { get; set; }
        public BookDTO? SelectedBook { get; set; }

        private readonly VisitorsController visitorsController;
        private readonly AuthorsController authorsController;
        private readonly BooksController booksController;
        private readonly PublishersController publishersController;

        public MainWindow()
        {
            InitializeComponent();
            SetWindowSize();
            StartClock();

            Visitors = new ObservableCollection<VisitorDTO>();
            Authors = new ObservableCollection<AuthorDTO>();
            Books = new ObservableCollection<BookDTO>();

            VisitorsDAO visitorsDAO = new VisitorsDAO();
            AddressesDAO addressesDAO = new AddressesDAO();
            BooksDAO booksDAO = new BooksDAO();
            AuthorsDAO authorsDAO = new AuthorsDAO();
            PublishersDAO publishersDAO = new PublishersDAO();
            PurchasesDAO purchasesDAO = new PurchasesDAO();

            visitorsController = new VisitorsController(visitorsDAO, addressesDAO, booksDAO, purchasesDAO);
            authorsController = new AuthorsController(authorsDAO, addressesDAO, publishersDAO, booksDAO);
            booksController = new BooksController(booksDAO, authorsDAO, publishersDAO, visitorsDAO, purchasesDAO);
            publishersController = new PublishersController(publishersDAO, authorsDAO);

            visitorsController.Subscribe(this);
            authorsController.Subscribe(this);
            booksController.Subscribe(this);

            DataContext = this;
            Update();
        }

        public void Update()
        {
            Visitors.Clear();
            foreach (Visitor visitor in visitorsController.GetAllVisitors())
                Visitors.Add(new VisitorDTO(visitor, visitorsController.GetAddress(visitor)));

            Authors.Clear();
            foreach (Author author in authorsController.GetAllAuthors()) Authors.Add(new AuthorDTO(author));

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

        // #status_bar
        // Tajmer svake sekunde osvežava datum i vreme u statusnoj traci.
        // Referenca: https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatchertimer
        private void StartClock()
        {
            ShowCurrentTime();

            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            ShowCurrentTime();
        }

        private void ShowCurrentTime()
        {
            StatusBarTime.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
        }

        // Kad se promeni tab, u statusnoj traci se ispisuje njegov naziv
        private void Tab_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Tab.SelectedItem is TabItem selectedTab)
                StatusBarTab.Text = "Sajam knjiga - " + selectedTab.Header;
        }

        // #menu_bar
        // Metode menija i prečice u Window_KeyDown su po uzoru na vežbe 8 (LocalizationExample)
        private void New_Click(object sender, RoutedEventArgs e)
        {
            // Tabovi: 0 - Posetioci, 1 - Autori, 2 - Knjige
            if (Tab.SelectedIndex == 0)
                OpenAddVisitor();
            else if (Tab.SelectedIndex == 1)
                OpenAddAuthor();
            else if (Tab.SelectedIndex == 2)
                OpenAddBook();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            visitorsController.Save();
            authorsController.Save();
            booksController.Save();
            publishersController.Save();
            MessageBox.Show("Stanje aplikacije je sačuvano.", "Save", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenVisitors_Click(object sender, RoutedEventArgs e)
        {
            Tab.SelectedIndex = 0;
        }

        private void OpenAuthors_Click(object sender, RoutedEventArgs e)
        {
            Tab.SelectedIndex = 1;
        }

        private void OpenBooks_Click(object sender, RoutedEventArgs e)
        {
            Tab.SelectedIndex = 2;
        }

        // Modalan prozor, centriran u odnosu na glavni.
        // Referenca: https://learn.microsoft.com/en-us/dotnet/api/system.windows.window.showdialog
        private void OpenPublishers_Click(object sender, RoutedEventArgs e)
        {
            PublishersWindow publishersWindow = new PublishersWindow(publishersController);
            publishersWindow.Owner = this;
            publishersWindow.ShowDialog();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            // Tabovi: 0 - Posetioci, 1 - Autori, 2 - Knjige
            if (Tab.SelectedIndex == 0)
                OpenEditVisitor();
            else if (Tab.SelectedIndex == 1)
                OpenEditAuthor();
            else if (Tab.SelectedIndex == 2)
                OpenEditBook();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            // Tabovi: 0 - Posetioci, 1 - Autori, 2 - Knjige
            if (Tab.SelectedIndex == 0)
                DeleteVisitor();
            else if (Tab.SelectedIndex == 1)
                DeleteAuthor();
            else if (Tab.SelectedIndex == 2)
                DeleteBook();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            string text =
                "Sajam knjiga, verzija 1.0\n\n" +
                "Informacioni sistem uprave sajma knjiga. Aplikacija je namenjena referentu sajma " +
                "i služi za vođenje evidencije o posetiocima, autorima, knjigama i izdavačima.\n\n" +
                "Autori aplikacije:\n\n" +
                "Ivan Ursic, RA151/2023\n" +
                "Ima 22 godine i dolazi iz Petrovaradina. Student je Fakulteta tehničkih nauka u Novom Sadu.\n\n" +
                "Srdjan Kocis, RA153/2023\n" +
                "Ima 22 godine i dolazi iz Kikinde. Student je Fakulteta tehničkih nauka u Novom Sadu.";

            MessageBox.Show(text, "About", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // #dodavanje_posetioca
        private void OpenAddVisitor()
        {
            AddVisitor addVisitor = new AddVisitor(visitorsController);
            addVisitor.Owner = this;
            addVisitor.ShowDialog();
        }

        // #izmena_posetioca
        private void OpenEditVisitor()
        {
            if (SelectedVisitor == null)
            {
                MessageBox.Show("Izaberite posetioca kog želite da izmenite.", "Izmena posetioca", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Visitor? visitor = visitorsController.GetVisitorById(SelectedVisitor.Id);
            if (visitor == null) return;

            EditVisitor editVisitor = new EditVisitor(visitorsController, visitor);
            editVisitor.Owner = this;
            editVisitor.ShowDialog();
        }

        // #brisanje_posetioca
        // Dijalog za potvrdu po uzoru na vežbe 8 (Dijalozi)
        private void DeleteVisitor()
        {
            if (SelectedVisitor == null)
            {
                MessageBox.Show("Izaberite posetioca kog želite da obrišete.", "Brisanje posetioca", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Da li ste sigurni da želite da obrišete posetioca?", "Brisanje posetioca", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            if (visitorsController.IsInUse(SelectedVisitor.Id))
            {
                MessageBox.Show("Posetilac ne može da se obriše jer ima kupljene knjige ili knjige na listi želja.", "Brisanje posetioca", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            visitorsController.Delete(SelectedVisitor.Id);
        }

        // #dodavanje_autora
        private void OpenAddAuthor()
        {
            AddAuthor addAuthor = new AddAuthor(authorsController);
            addAuthor.Owner = this;
            addAuthor.ShowDialog();
        }

        // #dodavanje_knjige
        private void OpenAddBook()
        {
            if (booksController.GetAllAuthors().Count == 0 || booksController.GetAllPublishers().Count == 0)
            {
                MessageBox.Show("Pre dodavanja knjige mora da postoji bar jedan autor i jedan izdavač.", "Dodavanje knjige", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AddBook addBook = new AddBook(booksController);
            addBook.Owner = this;
            addBook.ShowDialog();
        }

        // #izmena_autora
        private void OpenEditAuthor()
        {
            if (SelectedAuthor == null)
            {
                MessageBox.Show("Izaberite autora kog želite da izmenite.", "Izmena autora", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Author? author = authorsController.GetAuthorById(SelectedAuthor.Id);
            if (author == null) return;

            EditAuthor editAuthor = new EditAuthor(authorsController, author);
            editAuthor.Owner = this;
            editAuthor.ShowDialog();
        }

        // #izmena_knjige
        private void OpenEditBook()
        {
            if (SelectedBook == null)
            {
                MessageBox.Show("Izaberite knjigu koju želite da izmenite.", "Izmena knjige", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Book? book = booksController.GetBookById(SelectedBook.Id);
            if (book == null) return;

            EditBook editBook = new EditBook(booksController, book);
            editBook.Owner = this;
            editBook.ShowDialog();
        }

        // #brisanje_autora
        // Dijalog za potvrdu po uzoru na vežbe 8 (Dijalozi)
        private void DeleteAuthor()
        {
            if (SelectedAuthor == null)
            {
                MessageBox.Show("Izaberite autora kog želite da obrišete.", "Brisanje autora", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Da li ste sigurni da želite da obrišete autora?", "Brisanje autora", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            if (authorsController.IsInUse(SelectedAuthor.Id))
            {
                MessageBox.Show("Autor ne može da se obriše jer ga koristi neka knjiga ili izdavač.", "Brisanje autora", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            authorsController.Delete(SelectedAuthor.Id);
        }

        // #brisanje_knjige
        // Dijalog za potvrdu po uzoru na vežbe 8 (Dijalozi)
        private void DeleteBook()
        {
            if (SelectedBook == null)
            {
                MessageBox.Show("Izaberite knjigu koju želite da obrišete.", "Brisanje knjige", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Da li ste sigurni da želite da obrišete knjigu?", "Brisanje knjige", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            if (booksController.IsInUse(SelectedBook.Id))
            {
                MessageBox.Show("Knjiga ne može da se obriše jer ju je neki posetilac kupio ili je ima na listi želja.", "Brisanje knjige", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            booksController.Delete(SelectedBook.Id);
        }

        // #toolbar
        // Pretraga se dodaje uz #pretraga_posetilaca, #pretraga_autora i #pretraga_knjiga
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            ShowNotImplemented();
        }

        // Privremena poruka za stavke koje se dodaju u narednim koracima
        private void ShowNotImplemented()
        {
            MessageBox.Show("Ova funkcionalnost još nije dodata.", "Sajam knjiga", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.N))
                New_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.S))
                Save_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.D1))
                OpenVisitors_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.D2))
                OpenBooks_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.D3))
                OpenAuthors_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.D4))
                OpenPublishers_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.Q))
                Close_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.E))
                Edit_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.D))
                Delete_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.H))
                About_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.F))
                Search_Click(sender, e);
        }
    }
}
