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
using WpfApp1.Models;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for AdministratorWindow.xaml
    /// </summary>
    public partial class AdministratorWindow : Window
    {
        MyDbcontext db = new MyDbcontext();
        public AdministratorWindow()
        {
            InitializeComponent();
            Loaddateproduct();
            Loaddatesupplier();
        }

        public void Loaddateproduct()
        {
            var Loaddatee = db.Product.ToList();
            dgProducts.ItemsSource = Loaddatee;
        }
        public void Loaddatesupplier()
        {
            var Loaddate = db.Supplier.ToList();
            dgSuppliers.ItemsSource = Loaddate;
        }

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(supid.Text , out int id))
            {
                MessageBox.Show("Invalid Supplier ID. Please enter a valid integer.");
                return;
            }

            Supplier supplier = new Supplier
            {
                SupplierID = id,
                Name = supname.Text,
                Phone = supphone.Text,
                Email = supemail.Text
            };
            db.Supplier.Add(supplier);
            db.SaveChanges();
            MessageBox.Show("Supplier added successfully.");
            Loaddatesupplier();
        }

        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(supid.Text, out int id))
            {
                MessageBox.Show("Invalid Supplier ID. Please enter a valid integer.");
                return;
            }

            var ss = db.Supplier.FirstOrDefault(s => s.SupplierID == id);
            ss.Name = supname.Text;
            ss.Phone = supphone.Text;
            ss.Email = supemail.Text;

            db.SaveChanges();
            MessageBox.Show("Supplier Updated successfully.");
            Loaddatesupplier();
        }

        private void Button3_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(supid.Text, out int id))
            {
                MessageBox.Show("Invalid Supplier ID. Please enter a valid integer.");
                return;
            }

            var ss2 = db.Supplier.FirstOrDefault(s => s.SupplierID == id);
            db.Supplier.Remove(ss2);
            db.SaveChanges();
            MessageBox.Show("Supplier Removed successfully.");
            Loaddatesupplier();
        }

        private void Button4_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(proid.Text, out int id))
            {
                MessageBox.Show("Invalid Product ID. Please enter a valid integer.");
                return;
            }

            if (!int.TryParse(suppid.Text, out int supplierId)) 
            {
                MessageBox.Show("Invalid Supplier ID. Please enter a valid integer.");
                return;
            }

            Product PP = new Product
            {
                ProductID = id,
                Name = proname.Text,
                Price = decimal.Parse(proprice.Text),
                Quantity = int.Parse(proquantity.Text) ,
                Description = prodesc.Text,
                SupplierID = supplierId
            };
            db.Product.Add(PP);
            db.SaveChanges();
            MessageBox.Show("Product added successfully.");
            Loaddateproduct();
        }

        private void Button5_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(proid.Text, out int id))
            {
                MessageBox.Show("Invalid Supplier ID. Please enter a valid integer.");
                return;
            }

            var ss = db.Product.FirstOrDefault(s => s.SupplierID == id);
            ss.Name = proname.Text;
            ss.Quantity = int.Parse(proquantity.Text);
            ss.Price = int.Parse(proprice.Text);
            ss.Description = prodesc.Text;
            ss.SupplierID = id;

            db.SaveChanges();
            MessageBox.Show("Product Updated successfully.");
            Loaddateproduct();
        }

        private void Button6_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(proid.Text, out int id))
            {
                MessageBox.Show("Invalid Supplier ID. Please enter a valid integer.");
                return;
            }

            var ss2 = db.Product.FirstOrDefault(s => s.SupplierID == id);
            db.Product.Remove(ss2);
            db.SaveChanges();
            MessageBox.Show("Product Removed successfully.");
            Loaddateproduct();
        }
    }
}
