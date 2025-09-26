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

namespace Pizza_De_Papel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<string> PThciness = new List<string> { "Thin", "Normal", "Thick", "Extra Thick"};
        List<string> PSizes = new List<string> { "Small", "Medium", "Large", "Extra Large" };
        public MainWindow()
        {
            InitializeComponent();

            PThickness.ItemsSource = PThciness;
            PSize.ItemsSource = PSizes;

        }

        private void Submit_Button_Click(object sender, RoutedEventArgs e)
        {
            string pizza_oredered = "";
            string pasta_thickness = PThickness.SelectedItem == null ? "Unkown thick" : PThickness.SelectedItem.ToString();
            string pizza_size = PSize.SelectedItem == null ? "Unkown sized" : PSize.SelectedItem.ToString();
            List<string> toppings = new List<string>();

            if (CCheese.IsChecked == true)
            {
                toppings.Add("Cheese");
            }
            if (CHam.IsChecked == true)
            {
                toppings.Add("Ham");
            }
            if (CMushroom.IsChecked == true)
            {
                toppings.Add("Mushroom");
            }
            if (COlive.IsChecked == true)
            {
                toppings.Add("Olive");
            }
            if (CCorn.IsChecked == true)
            {
                toppings.Add("Corn");
            }
            if (CPepperoni.IsChecked == true)
            {
                toppings.Add("Pepperoni");
            }


            pizza_oredered = $"You ordered a {pasta_thickness} pasta {pizza_size} pizza with";

            /*toppings.ForEach(topping => pizza_oredered += $" {topping},");*/

            if (toppings.Count == 0 || toppings == null)
            {
                pizza_oredered += " no toppings.";
            }
            else
            {
                for (int i = 0; i < toppings.Count; i++)
                {
                    if (i == toppings.Count - 1 && i != 0)
                    {
                        pizza_oredered += $" and {toppings[i]}.";
                    }
                    else if (i == toppings.Count - 1 && i == 0)
                    {
                        pizza_oredered += $" {toppings[i]}";
                    }
                    else
                    {
                        pizza_oredered += $" {toppings[i]},";
                    }
                }
            }

            if (RHDelivery.IsChecked == true)
            {
                pizza_oredered += "\nAnd you ordered the pizza for delivery.";
            }
            else if(RHPickup.IsChecked == true)
            {
                pizza_oredered += "\nAnd you would come and pickup the pizza in person.";
            }
            else
            {
                pizza_oredered += "\nAnd you forgot to choose delivery method";
            }

            Output_Box.Text = pizza_oredered;
        }
    }
}