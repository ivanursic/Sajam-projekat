using System;
using System.Collections.ObjectModel;
using System.Windows;
using GUI.DTO;
using SajamKnjiga.Controller;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for PublishersWindow.xaml
    /// Po uzoru na MainWindow sa vežbi 8 (ValidationExample)
    /// </summary>
    public partial class PublishersWindow : Window, IObserver
    {
        public ObservableCollection<PublisherDTO> Publishers { get; set; }
        public PublisherDTO? SelectedPublisher { get; set; }

        private readonly PublishersController publishersController;

        public PublishersWindow(PublishersController publishersController)
        {
            InitializeComponent();

            Publishers = new ObservableCollection<PublisherDTO>();
            this.publishersController = publishersController;
            publishersController.Subscribe(this);

            DataContext = this;
            Update();
        }

        public void Update()
        {
            Publishers.Clear();
            foreach (Publisher publisher in publishersController.GetAllPublishers())
                Publishers.Add(new PublisherDTO(publisher, publishersController.GetHeadAuthor(publisher)));
        }

        // Kad se prozor zatvori, više ne treba da dobija obaveštenja
        protected override void OnClosed(EventArgs e)
        {
            publishersController.Unsubscribe(this);
            base.OnClosed(e);
        }
    }
}
