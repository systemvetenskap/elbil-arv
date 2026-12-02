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

namespace Arv
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private List<Car> _cars = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void button_Click(object sender, RoutedEventArgs e)
        {
            string brand = txtBrand.Text;
            string model = txtModel.Text;

            //Kolla om det ska vara el eller vanlig?
            if ((bool)checkBox.IsChecked)
            {
                ElectricCar electricCar = new ElectricCar();

                electricCar.KWH = double.Parse(txtKWH.Text);
                electricCar.Brand = brand;
                electricCar.Model = model;
                _cars.Add(electricCar);
            }
            else
            {
                //Skapa bil
                Car car = new Car();
                car.Brand = brand;
                car.Model = model;
                _cars.Add(car);
            }

            listBox.ItemsSource = null;
            listBox.ItemsSource = _cars;
        }
    }
}