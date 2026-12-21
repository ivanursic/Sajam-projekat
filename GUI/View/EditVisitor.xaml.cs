using System.Collections.Generic;
using System.Windows;
using GUI.DTO;
using SajamKnjiga.Controller;
using SajamKnjiga.Model;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for EditVisitor.xaml
    /// Po uzoru na AddVehicle sa vežbi 8 (ValidationExample)
    /// </summary>
    public partial class EditVisitor : Window
    {
        public VisitorDTO Visitor { get; set; }
        public List<string> Statuses { get; set; }

        private readonly VisitorsController visitorsController;

        public EditVisitor(VisitorsController visitorsController, Visitor visitor)
        {
            InitializeComponent();

            Visitor = new VisitorDTO(visitor, visitorsController.GetAddress(visitor));
            Statuses = new List<string> { "Redovan", "VIP" };
            this.visitorsController = visitorsController;

            DataContext = this;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (Visitor.IsValid)
            {
                visitorsController.Update(Visitor.ToVisitor(), Visitor.ToAddress());
                Close();
            }
            else
            {
                MessageBox.Show("Posetilac nije izmenjen. Nisu sva polja ispravno popunjena.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
