using Microsoft.EntityFrameworkCore;
using ZD3.ModelsDB;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ZD3.Views
{
    public partial class MainWindow : Window
    {
        private DishesContext _context;
        private User _currentUser;
        private bool _isGuest;
        private Product _selectedProduct;
        private Order _selectedOrder;
        private List<ProductViewModel> _allProducts;

        public MainWindow(User user, string role, bool isGuest = false)
        {
            InitializeComponent();

            _currentUser = Data.CurrentUser;
            _isGuest = Data.IsGuest;
            _context = new DishesContext();

            txtUserInfo.Text = $"Пользователь: {Data.CurrentUser?.Fio ?? "Гость"} ({role})";

            if (_isGuest) DisableEditingFeatures();

            LoadAllData();
            UpdateButtonStates();

            // Фильтры в реальном времени
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            cbSort.SelectionChanged += (s, e) => ApplyFilters();
            cbManufacturerFilter.SelectionChanged += (s, e) => ApplyFilters();
        }

        private void DisableEditingFeatures()
        {
            btnProductAction.Visibility = Visibility.Collapsed;
            btnDeleteProduct.Visibility = Visibility.Collapsed;
            btnOrderAction.Visibility = Visibility.Collapsed;
            btnDeleteOrder.Visibility = Visibility.Collapsed;
        }

        private void LoadAllData()
        {
            try
            {
                // Загружаем товары с навигацией только по существующим свойствам
                var products = _context.Products
                    .Include(p => p.IdmanufacturerNavigation) // производитель
                    .Include(p => p.IdtypeNavigation)         // тип
                    .ToList();

                _allProducts = products.Select(p => new ProductViewModel(p)).ToList();

                // Производители для фильтра
                var manufacturers = _context.Manufacturers.ToList();
                manufacturers.Insert(0, new Manufacturer { IdManufacturer = 0, Name = "Все производители" });
                cbManufacturerFilter.ItemsSource = manufacturers;
                cbManufacturerFilter.SelectedIndex = 0;

                ApplyFilters();

                // Заказы
                _context.Orders
                    .Include(o => o.IdpvNavigation)
                    .Include(o => o.IdstatusNavigation)
                    .Load();
                lvOrders.ItemsSource = _context.Orders.Local.ToObservableCollection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            if (_allProducts == null) return;

            var filtered = _allProducts.AsEnumerable();

            // Поиск
            string search = txtSearch.Text?.ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(search))
            {
                filtered = filtered.Where(p =>
                    (p.Article?.ToLower().Contains(search) ?? false) ||
                    (p.NameProduct?.ToLower().Contains(search) ?? false) ||
                    (p.ManufacturerName?.ToLower().Contains(search) ?? false) ||
                    (p.TypeName?.ToLower().Contains(search) ?? false) ||
                    (p.Description?.ToLower().Contains(search) ?? false));
            }

            // Фильтр по производителю
            if (cbManufacturerFilter.SelectedItem is Manufacturer selMan && selMan.IdManufacturer != 0)
                filtered = filtered.Where(p => p.IdManufacturer == selMan.IdManufacturer);

            // Сортировка
            if (cbSort.SelectedItem is ComboBoxItem sortItem)
            {
                string option = sortItem.Content.ToString();
                filtered = option switch
                {
                    "По возрастанию цены" => filtered.OrderBy(p => p.Price ?? 0),
                    "По убыванию цены" => filtered.OrderByDescending(p => p.Price ?? 0),
                    _ => filtered
                };
            }

            var result = filtered.ToList();
            lvProducts.ItemsSource = result;
            txtCountInfo.Text = $"Показано: {result.Count} из {_allProducts.Count}";
        }

        private void UpdateButtonStates()
        {
            if (_isGuest) return;

            btnProductAction.Content = _selectedProduct != null ? "Редактировать товар" : "Добавить товар";
            btnProductAction.Background = _selectedProduct != null ? Brushes.Orange : Brushes.Green;
            btnDeleteProduct.IsEnabled = _selectedProduct != null;

            btnOrderAction.Content = _selectedOrder != null ? "Редактировать заказ" : "Добавить заказ";
            btnOrderAction.Background = _selectedOrder != null ? Brushes.Orange : Brushes.Green;
            btnDeleteOrder.IsEnabled = _selectedOrder != null;
        }

        private void lvProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isGuest) return;
            _selectedProduct = lvProducts.SelectedItem is ProductViewModel vm ? _context.Products.Find(vm.Id) : null;
            UpdateButtonStates();
        }

        private void lvOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isGuest) return;
            _selectedOrder = lvOrders.SelectedItem as Order;
            UpdateButtonStates();
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl)
            {
                _selectedProduct = null;
                _selectedOrder = null;
                lvProducts.SelectedItem = null;
                lvOrders.SelectedItem = null;
                UpdateButtonStates();
            }
        }

        private void btnProductAction_Click(object sender, RoutedEventArgs e)
        {
            if (_isGuest)
            {
                MessageBox.Show("Гости не могут редактировать товары");
                return;
            }

            Data.CurrentProduct = _selectedProduct; // устанавливаем выбранный продукт
            var window = new AddProductWindow(_context, _selectedProduct);
            if (window.ShowDialog() == true) LoadAllData();
        }

        private void btnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (_isGuest || _selectedProduct == null) return;
            if (_context.Orders.Any(o => o.Article == _selectedProduct.Article))
            {
                MessageBox.Show("Нельзя удалить товар, который есть в заказе");
                return;
            }

            if (MessageBox.Show($"Удалить {_selectedProduct.Article}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Products.Remove(_selectedProduct);
                _context.SaveChanges();
                LoadAllData();
            }
        }

        private void btnRefreshProducts_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Обновляем только товары
                _context.ChangeTracker.Clear(); // сброс контекста
                var products = _context.Products
                    .Include(p => p.IdmanufacturerNavigation)
                    .Include(p => p.IdtypeNavigation)
                    .ToList();

                _allProducts = products.Select(p => new MainWindow.ProductViewModel(p)).ToList();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении товаров: {ex.Message}");
            }
        }

        private void btnOrderAction_Click(object sender, RoutedEventArgs e)
        {
            if (_isGuest)
            {
                MessageBox.Show("Гости не могут редактировать заказы");
                return;
            }

            Data.CurrentOrder = _selectedOrder; // устанавливаем выбранный заказ
            var window = new AddOrderWindow(_context, _selectedOrder);
            if (window.ShowDialog() == true) LoadAllData();
        }

        private void btnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_isGuest || _selectedOrder == null) return;
            if (MessageBox.Show($"Удалить заказ {_selectedOrder.Code}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Orders.Remove(_selectedOrder);
                _context.SaveChanges();
                LoadAllData();
            }
        }

        private void btnRefreshOrders_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Обновляем только заказы
                _context.ChangeTracker.Clear();
                _context.Orders
                    .Include(o => o.IdpvNavigation)
                    .Include(o => o.IdstatusNavigation)
                    .Load();

                lvOrders.ItemsSource = _context.Orders.Local.ToObservableCollection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении заказов: {ex.Message}");
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            Data.CurrentUser = null;
            Data.IsGuest = false;

            new LoginWindow().Show();
            Close();
        }

        // Модель для отображения
        public class ProductViewModel
        {
            public int Id { get; set; }
            public string Article { get; set; }
            public string NameProduct { get; set; }
            public int? Price { get; set; }
            public int? Discount { get; set; }
            public int? Count { get; set; }
            public string ManufacturerName { get; set; }
            public string TypeName { get; set; }
            public string Description { get; set; }
            public BitmapImage ProductImage { get; set; }
            public int? IdManufacturer { get; set; }
            public string Image { get; set; }
            public Brush BackgroundColor => (Count ?? 0) <= 0 ? Brushes.LightGray : Brushes.Transparent;

            // Добавляем статус для биндинга
            public string ProductStatus => (Count ?? 0) > 0 ? "В наличии" : "Нет в наличии";

            public ProductViewModel(Product product)
            {
                Id = product.Idproduct;
                Article = product.Article;
                NameProduct = product.IdnameNavigation?.Name1 ?? "";
                Price = product.Price;
                Discount = product.Discount;
                Count = product.Count;
                ManufacturerName = product.IdmanufacturerNavigation?.Name;
                TypeName = product.IdtypeNavigation?.NameType;
                Description = product.Description;
                IdManufacturer = product.Idmanufacturer;
                Image = product.Image;

                LoadImage();
            }

            private void LoadImage()
            {
                try
                {
                    if (!string.IsNullOrEmpty(Image))
                    {
                        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "img", Path.GetFileName(Image));
                        if (File.Exists(path))
                        {
                            var bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.UriSource = new Uri(path);
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.EndInit();
                            ProductImage = bitmap;
                        }
                    }
                }
                catch { }
            }
        }
    }
}