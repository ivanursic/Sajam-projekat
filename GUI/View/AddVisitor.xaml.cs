using System.Collections.Generic;
using System.Windows;
using GUI.DTO;
using SajamKnjiga.Controller;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for AddVisitor.xaml
    /// Po uzoru na AddVehicle sa vežbi 8 (ValidationExample)
    /// </summary>
    public partial class AddVisitor : Window
    {
        public VisitorDTO Visitor { get; set; }
        public List<string> Statuses { get; set; }

        private readonly VisitorsController visitorsController;

        public AddVisitor(VisitorsController visitorsController)
        {
            InitializeComponent();

            Visitor = new VisitorDTO();
            Statuses = new List<string> { "Redovan", "VIP" };
            this.visitorsController = visitorsController;

            DataContext = this;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (Visitor.IsValid)
            {
                visitorsController.Add(Visitor.ToVisitor(), Visitor.ToAddress());
                Close();
            }
            else
            {
                MessageBox.Show("Posetilac nije dodat. Nisu sva polja ispravno popunjena.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
