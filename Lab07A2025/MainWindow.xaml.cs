using System.Windows;
using Data;
using Entity;
using System.Linq;

namespace Lab07A2025
{
    public partial class MainWindow : Window
    {
        private DCustomer dCustomer = new DCustomer();
        private DProduct dProduct = new DProduct();

        public MainWindow()
        {
            InitializeComponent();
        }

        // ---------- CUSTOMERS ----------
        private void BtnListCustomers_Click(object sender, RoutedEventArgs e)
        {
            dgCustomers.ItemsSource = dCustomer.Read();
        }

        private void BtnAddCustomer_Click(object sender, RoutedEventArgs e)
        {
            Customer c = new Customer
            {
                Name = Microsoft.VisualBasic.Interaction.InputBox("Nombre:", "Nuevo Cliente"),
                Address = Microsoft.VisualBasic.Interaction.InputBox("Dirección:", "Nuevo Cliente"),
                Phone = Microsoft.VisualBasic.Interaction.InputBox("Teléfono:", "Nuevo Cliente")
            };

            dCustomer.Create(c);
            BtnListCustomers_Click(null, null);
        }

        private void BtnEditCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (dgCustomers.SelectedItem is Customer c)
            {
                c.Name = Microsoft.VisualBasic.Interaction.InputBox("Nuevo nombre:", "Editar Cliente", c.Name);
                c.Address = Microsoft.VisualBasic.Interaction.InputBox("Nueva dirección:", "Editar Cliente", c.Address);
                c.Phone = Microsoft.VisualBasic.Interaction.InputBox("Nuevo teléfono:", "Editar Cliente", c.Phone);

                dCustomer.Update(c);
                BtnListCustomers_Click(null, null);
            }
            else
            {
                MessageBox.Show("Seleccione un cliente para editar.");
            }
        }

        private void BtnDeleteCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (dgCustomers.SelectedItem is Customer c)
            {
                if (MessageBox.Show("¿Eliminar cliente?", "Confirmación", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    dCustomer.Delete(c.CustomerID);
                    BtnListCustomers_Click(null, null);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un cliente para eliminar.");
            }
        }

        // ---------- PRODUCTS ----------
        private void BtnListProducts_Click(object sender, RoutedEventArgs e)
        {
            dgProducts.ItemsSource = dProduct.Read();
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            Product p = new Product
            {
                Name = Microsoft.VisualBasic.Interaction.InputBox("Nombre:", "Nuevo Producto"),
                Price = decimal.Parse(Microsoft.VisualBasic.Interaction.InputBox("Precio:", "Nuevo Producto", "0")),
                Stock = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Stock:", "Nuevo Producto", "0"))
            };

            dProduct.Create(p);
            BtnListProducts_Click(null, null);
        }

        private void BtnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Product p)
            {
                p.Name = Microsoft.VisualBasic.Interaction.InputBox("Nuevo nombre:", "Editar Producto", p.Name);
                p.Price = decimal.Parse(Microsoft.VisualBasic.Interaction.InputBox("Nuevo precio:", "Editar Producto", p.Price.ToString()));
                p.Stock = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Nuevo stock:", "Editar Producto", p.Stock.ToString()));

                dProduct.Update(p);
                BtnListProducts_Click(null, null);
            }
            else
            {
                MessageBox.Show("Seleccione un producto para editar.");
            }
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Product p)
            {
                if (MessageBox.Show("¿Eliminar producto?", "Confirmación", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    dProduct.Delete(p.ProductID);
                    BtnListProducts_Click(null, null);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto para eliminar.");
            }
        }
    }
}
