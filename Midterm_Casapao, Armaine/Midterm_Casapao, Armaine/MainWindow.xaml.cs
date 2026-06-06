using System;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel; // Required for ObservableCollection
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Diagnostics;

namespace Midterm_Casapao__Armaine
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Product> Products { get; }
        public ObservableCollection<CartItem> AddedCart { get; }

        private ICollectionView productsView;

        public MainWindow()
        {
            InitializeComponent();

            Products = new ObservableCollection<Product>();
            AddedCart = new ObservableCollection<CartItem>();

            this.DataContext = this;

            // for sample lang
            Products.Add(new Product { Id = 1, Name = "Sharmaine", Description = "Orange", Price = 500 });
            Products.Add(new Product { Id = 2, Name = "Menudo", Description = "With rice", Price = 100 });
            Products.Add(new Product { Id = 3, Name = "Shanghai", Description = "4pcs", Price = 50 });
            Products.Add(new Product { Id = 4, Name = "Lugaw", Description = "with egg (for 5 people)", Price = 200 });

            // view for filtering and sorting and attach to DataGrid
            productsView = CollectionViewSource.GetDefaultView(Products);
            myDataGrid.ItemsSource = productsView;
        }

        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public decimal Price { get; set; }
        }

        public class CartItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public decimal Price { get; set; }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IdTextBox.Text) ||
                string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                string.IsNullOrWhiteSpace(TitleTextBox.Text) ||
                string.IsNullOrWhiteSpace(SalaryTextBox.Text))
            {
                MessageBox.Show("Please fill in all fields!");
                return;
            }

            if (!int.TryParse(IdTextBox.Text, out int id) || !decimal.TryParse(SalaryTextBox.Text, out decimal price))
            {
                MessageBox.Show("Please enter valid numeric values for ID and Price!");
                return;
            }

            Products.Add(new Product
            {
                Id = id,
                Name = NameTextBox.Text.Trim(),
                Description = TitleTextBox.Text.Trim(),
                Price = price
            });

            ClearInputFields();
            productsView.Refresh();
        }

        private void RemoveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (myDataGrid.SelectedItem is Product selectedProduct)
            {
                Products.Remove(selectedProduct);
                MessageBox.Show("Product removed successfully!");
            }
            else
            {
                MessageBox.Show("Please select a product to remove!");
            }
        }

        private void RemovefromCartBtn_Click(object sender, RoutedEventArgs e)
        {
            if (myDataGrid2.SelectedItem is CartItem selectedItem)
            {
                AddedCart.Remove(selectedItem);
                MessageBox.Show("Item removed from cart successfully!");
            }
            else
            {
                MessageBox.Show("Please select an item to remove from the cart!");
            }
        }

        private void UpdateBtn_Click(object sender, RoutedEventArgs e)
        {
            if (myDataGrid.SelectedItem is Product selectedProduct)
            {
                // Validate inputs before updating the instance data
                if (!int.TryParse(IdTextBox.Text, out int id) || !decimal.TryParse(SalaryTextBox.Text, out decimal price))
                {
                    MessageBox.Show("Please enter valid numeric values to update!");
                    return;
                }

                selectedProduct.Id = id;
                selectedProduct.Name = NameTextBox.Text;
                selectedProduct.Description = TitleTextBox.Text;
                selectedProduct.Price = price;

                myDataGrid.Items.Refresh();
                MessageBox.Show("Product updated successfully!");
            }
            else
            {
                MessageBox.Show("Please select a product to update!");
            }
        }

        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            ClearInputFields();
        }

        private void AddtoCartBtn_Click(object sender, RoutedEventArgs e)
        {
            if (myDataGrid.SelectedItem is Product selectedProduct)
            {
                CartItem newItem = new CartItem
                {
                    Id = selectedProduct.Id,
                    Name = selectedProduct.Name,
                    Description = selectedProduct.Description,
                    Price = selectedProduct.Price
                };

                AddedCart.Add(newItem);
                MessageBox.Show("Item added to the Cart successfully!");
            }
            else
            {
                MessageBox.Show("Please select a product to add to the cart!");
            }
        }

        // Search textbox changed: filter products by Name or Description
        private void SearchTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            Debug.WriteLine("SearchTextBox_TextChanged fired. Query: " + SearchTextBox.Text);

            string query = SearchTextBox.Text?.Trim() ?? string.Empty;
            if (productsView == null) return;

            if (string.IsNullOrEmpty(query))
            {
                productsView.Filter = null;
            }
            else
            {
                productsView.Filter = item =>
                {
                    if (item is Product p)
                    {
                        return (p.Name?.IndexOf(query, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0
                            || (p.Description?.IndexOf(query, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0;
                    }
                    return false;
                };
            }
            productsView.Refresh();
        }
        private void SortComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (productsView == null) return;

            productsView.SortDescriptions.Clear();

            var selected = (SortComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "None";

            switch (selected)
            {
                case "Name A → Z":
                    productsView.SortDescriptions.Add(new SortDescription(nameof(Product.Name), ListSortDirection.Ascending));
                    break;
                case "Name Z → A":
                    productsView.SortDescriptions.Add(new SortDescription(nameof(Product.Name), ListSortDirection.Descending));
                    break;
                case "Price Low → High":
                    productsView.SortDescriptions.Add(new SortDescription(nameof(Product.Price), ListSortDirection.Ascending));
                    break;
                case "Price High → Low":
                    productsView.SortDescriptions.Add(new SortDescription(nameof(Product.Price), ListSortDirection.Descending));
                    break;
                default:
                    
                    break;
            }

            productsView.Refresh();
        }
        private void ClearInputFields()
        {
            IdTextBox.Text = "";
            NameTextBox.Text = "";
            TitleTextBox.Text = "";
            SalaryTextBox.Text = "";
        }
    }
}