using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.Collections.ObjectModel;

namespace WpfApp2
{

    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Empleado>ListaEmpleados { get; set; }
        public Empleado emSeleccionado { get; set; }
        public MainWindow()
        {
            InitializeComponent();

            ListaEmpleados = new ObservableCollection<Empleado>
            {
                new Empleado("Roly Delgado", 600),
                new Empleado("Jhoselin Castaños", 500),
                new Empleado("Nestor Suarez", 700)
            };


            DataContext = this;
        }

        private void lstBEmpleados_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
