using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private Obyvlaba2Context _context;
        private List<ProductDisplayWithImage> _allProducts;
        private ICollectionView _productsView;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new Obyvlaba2Context();
                await LoadProductsFromDatabase();
                InitializeFilters();
                SearchTextBox.TextChanged += SearchTextBox_TextChanged;
                SupplierComboBox.SelectionChanged += SupplierComboBox_SelectionChanged;
                SortComboBox.SelectionChanged += SortComboBox_SelectionChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadProductsFromDatabase()
        {
            var dbProducts = await _context.ProductDisplays.ToListAsync();
            _allProducts = dbProducts.Select(p => new ProductDisplayWithImage(p)).ToList();
            _productsView = CollectionViewSource.GetDefaultView(_allProducts);
            ProductsDataGrid.ItemsSource = _productsView;
        }

        private void InitializeFilters()
        {
            SortComboBox.Items.Add("Без сортировки");
            SortComboBox.Items.Add("Количество по возрастанию");
            SortComboBox.Items.Add("Количество по убыванию");
            SortComboBox.SelectedIndex = 0;

            SupplierComboBox.Items.Add("Все поставщики");

            var suppliers = _allProducts
                .Where(p => !string.IsNullOrEmpty(p.Supplier))
                .Select(p => p.Supplier)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            foreach (var supplier in suppliers)
            {
                SupplierComboBox.Items.Add(supplier);
            }

            SupplierComboBox.SelectedIndex = 0;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SupplierComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplySorting();
        }

        private void ApplyFilters()
        {
            if (_productsView == null) return;

            _productsView.Filter = obj =>
            {
                if (obj is ProductDisplayWithImage product)
                {
                    bool searchFilter = ApplySearchFilter(product);
                    bool supplierFilter = ApplySupplierFilter(product);
                    return searchFilter && supplierFilter;
                }
                return false;
            };

            UpdateStatus();
        }

        private bool ApplySearchFilter(ProductDisplayWithImage product)
        {
            string searchText = SearchTextBox.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
                return true;

            return product.Name.ToLower().Contains(searchText) ||
                   (product.Manufacturer?.ToLower().Contains(searchText) == true) ||
                   (product.Category?.ToLower().Contains(searchText) == true);
        }

        private bool ApplySupplierFilter(ProductDisplayWithImage product)
        {
            if (SupplierComboBox.SelectedItem == null ||
                SupplierComboBox.SelectedItem.ToString() == "Все поставщики")
                return true;

            string selectedSupplier = SupplierComboBox.SelectedItem.ToString();
            return product.Supplier == selectedSupplier;
        }

        private void ApplySorting()
        {
            if (_productsView == null || SortComboBox.SelectedItem == null) return;

            _productsView.SortDescriptions.Clear();

            switch (SortComboBox.SelectedIndex)
            {
                case 1:
                    _productsView.SortDescriptions.Add(
                        new SortDescription("StockQuantity", ListSortDirection.Ascending));
                    break;
                case 2:
                    _productsView.SortDescriptions.Add(
                        new SortDescription("StockQuantity", ListSortDirection.Descending));
                    break;
            }
        }

        private void UpdateStatus()
        {
            if (_productsView != null)
            {
                int count = _productsView.Cast<object>().Count();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }

    public class ProductDisplayWithImage : ProductDisplay
    {
        public BitmapImage Image { get; set; }

        public ProductDisplayWithImage(ProductDisplay product)
        {
            Id = product.Id;
            ArticleNumber = product.ArticleNumber;
            Name = product.Name;
            Unit = product.Unit;
            Price = product.Price;
            Supplier = product.Supplier;
            Manufacturer = product.Manufacturer;
            Category = product.Category;
            Discount = product.Discount;
            StockQuantity = product.StockQuantity;
            Description = product.Description;
            ImagePath = product.ImagePath;
            DiscountedPrice = product.DiscountedPrice;
            HasHighDiscount = product.HasHighDiscount;
            HasAnyDiscount = product.HasAnyDiscount;
            IsOutOfStock = product.IsOutOfStock;

            Image = LoadImage(product.ImagePath);
        }

        private BitmapImage LoadImage(string imagePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(imagePath))
                {
                    string[] possiblePaths = {
                        imagePath,
                        $@"\\iscsi\profstud\zolotarevavv\Desktop\ggg\{imagePath}",
                        $@"\\iscsi\profstud\zolotarevavv\Desktop\ggg\{System.IO.Path.GetFileName(imagePath)}"
                    };

                    foreach (string path in possiblePaths)
                    {
                        if (System.IO.File.Exists(path))
                        {
                            BitmapImage bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.UriSource = new Uri(path);
                            bitmap.DecodePixelWidth = 60;
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.EndInit();
                            return bitmap;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки изображения: {ex.Message}");
            }

            return CreateDefaultImage();
        }

        private BitmapImage CreateDefaultImage()
        {
            try
            {
                int width = 60;
                int height = 40;

                var drawingVisual = new DrawingVisual();
                using (var drawingContext = drawingVisual.RenderOpen())
                {
                    drawingContext.DrawRectangle(
                        Brushes.LightGray,
                        new Pen(Brushes.Gray, 1),
                        new System.Windows.Rect(0, 0, width, height));
                }

                var renderTarget = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
                renderTarget.Render(drawingVisual);

                var bitmapImage = new BitmapImage();
                var memoryStream = new System.IO.MemoryStream();

                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(renderTarget));
                encoder.Save(memoryStream);

                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memoryStream;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();

                return bitmapImage;
            }
            catch
            {
                return null;
            }
        }
    }
}