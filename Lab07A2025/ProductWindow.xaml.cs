using System;
using System.Windows;
using Business;
using Entity;

namespace Lab07A2025
{
    public partial class ProductWindow : Window
    {
        private BProduct bProduct = new BProduct();
        private int selectedProductId = -1;

        public ProductWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            dgProducts.ItemsSource = bProduct.GetAll();
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var product = new Product
                {
                    Name = txtProductName.Text,
                    Price = decimal.TryParse(txtProductPrice.Text, out var price) ? price : 0,
                    Stock = int.TryParse(txtProductStock.Text, out var stock) ? stock : 0
                };
                bProduct.Create(product);
                MessageBox.Show("Producto agregado correctamente.");
                LoadProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar producto: " + ex.Message);
            }
        }

        private void BtnUpdateProduct_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProductId == -1)
            {
                MessageBox.Show("Seleccione un producto para actualizar.");
                return;
            }
            try
            {
                var product = new Product
                {
                    ProductID = selectedProductId,
                    Name = txtProductName.Text,
                    Price = decimal.TryParse(txtProductPrice.Text, out var price) ? price : 0,
                    Stock = int.TryParse(txtProductStock.Text, out var stock) ? stock : 0
                };
                bProduct.Update(product);
                MessageBox.Show("Producto actualizado correctamente.");
                LoadProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar producto: " + ex.Message);
            }
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProductId == -1)
            {
                MessageBox.Show("Seleccione un producto para eliminar.");
                return;
            }
            try
            {
                bProduct.Delete(selectedProductId);
                MessageBox.Show("Producto eliminado correctamente.");
                LoadProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar producto: " + ex.Message);
            }
        }

        private void DgProducts_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgProducts.SelectedItem is Product product)
            {
                selectedProductId = product.ProductID;
                txtProductName.Text = product.Name;
                txtProductPrice.Text = product.Price.ToString();
                txtProductStock.Text = product.Stock.ToString();
            }
            else
            {
                ClearFields();
            }
        }

        private void ClearFields()
        {
            txtProductName.Text = "";
            txtProductPrice.Text = "";
            txtProductStock.Text = "";
            selectedProductId = -1;
        }
    }
}
