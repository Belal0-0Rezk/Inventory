using Microsoft.EntityFrameworkCore;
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
using System.Windows.Shapes;
using WpfApp1.Data;

namespace WpfApp1
{
    
    public partial class Stock__ClerkWindow : Window
    {
        MyDbcontext db = new MyDbcontext();

        public Stock__ClerkWindow()
        {
            InitializeComponent();
            LoadInStock();
            LoadOutStock();
        }

        private void LoadInStock()
        {
            var products = db.Product
                .Where(p => p.Quantity > 60)
                .ToList();
            dgProductsinstock.ItemsSource = products;
        }

        private void LoadOutStock()
        {
            var products = db.Product
                .Where(p => p.Quantity <= 60)
                .ToList();
            dgProductsoutstock.ItemsSource = products;
        }

        private void ShipOut_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var stack = (System.Windows.Controls.StackPanel)((FrameworkElement)sender).Parent;
                var txtId = (System.Windows.Controls.TextBox)stack.Children[0];
                var txtQty = (System.Windows.Controls.TextBox)stack.Children[1];

                if (!int.TryParse(txtId.Text, out int id) || !int.TryParse(txtQty.Text, out int qty))
                {
                    MessageBox.Show("Enter valid Product ID and Quantity!");
                    return;
                }

                var product = db.Product.FirstOrDefault(p => p.ProductID == id);
                if (product == null)
                {
                    MessageBox.Show("Product not found!");
                    return;
                }

                if (product.Quantity < qty)
                {
                    MessageBox.Show("Not enough stock to ship out!");
                    return;
                }

                product.Quantity -= qty;
                db.SaveChanges();

                MessageBox.Show("Stock shipped out successfully!");

                LoadInStock();
                LoadOutStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void Receive_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var stack = (System.Windows.Controls.StackPanel)((FrameworkElement)sender).Parent;
                var txtId = (System.Windows.Controls.TextBox)stack.Children[0];
                var txtQty = (System.Windows.Controls.TextBox)stack.Children[1];

                if (!int.TryParse(txtId.Text, out int id) || !int.TryParse(txtQty.Text, out int qty))
                {
                    MessageBox.Show("Enter valid Product ID and Quantity!");
                    return;
                }

                var product = db.Product.FirstOrDefault(p => p.ProductID == id);
                if (product == null)
                {
                    MessageBox.Show("Product not found!");
                    return;
                }

                product.Quantity += qty;
                db.SaveChanges();

                MessageBox.Show("Stock received successfully!");

                LoadInStock();
                LoadOutStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}

