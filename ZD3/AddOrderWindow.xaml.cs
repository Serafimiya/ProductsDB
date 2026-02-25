using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using ZD3.ModelsDB;

namespace ZD3.Views
{
    public partial class AddOrderWindow : Window
    {
        private DishesContext _context;
        private Order _order;
        private bool _isEditMode;

        public AddOrderWindow(DishesContext context, Order order = null)
        {
            InitializeComponent();
            _context = context;
            _order = order;
            _isEditMode = order != null;

            Title = _isEditMode ? "Редактирование заказа" : "Добавление заказа";
            txtTitle.Text = _isEditMode ? "Редактирование заказа" : "Добавление нового заказа";
            txtModeInfo.Text = _isEditMode ? "Режим: редактирование заказа" : "Режим: создание нового заказа";

            if (!_isEditMode)
                dpDate.SelectedDate = DateTime.Today;

            LoadComboBoxes();

            if (_isEditMode)
                LoadOrderData();

            cmbProduct.SelectionChanged += CmbProduct_SelectionChanged;
        }

        private void LoadComboBoxes()
        {
            try
            {
                // Загружаем товары
                _context.Products.Load();
                cmbProduct.ItemsSource = _context.Products.Local.ToObservableCollection();

                // Загружаем пункты выдачи и статусы
                cmbPV.ItemsSource = _context.Pvs.ToList();
                cmbStatus.ItemsSource = _context.Statuses.ToList();

                if (!_isEditMode && cmbStatus.Items.Count > 0)
                    cmbStatus.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadOrderData()
        {
            try
            {
                if (!string.IsNullOrEmpty(_order.Article))
                {
                    var product = _context.Products.FirstOrDefault(p => p.Article == _order.Article);
                    if (product != null)
                        cmbProduct.SelectedItem = product;
                }

                if (_order.Date.HasValue)
                    dpDate.SelectedDate = _order.Date.Value.ToDateTime(TimeOnly.MinValue);

                if (_order.DateCome.HasValue)
                    dpDateCome.SelectedDate = _order.DateCome.Value.ToDateTime(TimeOnly.MinValue);

                cmbPV.SelectedValue = _order.Idpv;
                txtFIO.Text = _order.Fio;
                txtCode.Text = _order.Code?.ToString();
                cmbStatus.SelectedValue = _order.Idstatus;

                cmbProduct.IsEnabled = false;

                if (cmbProduct.SelectedItem is Product selectedProduct)
                    UpdateProductInfo(selectedProduct);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CmbProduct_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbProduct.SelectedItem is Product selectedProduct)
                UpdateProductInfo(selectedProduct);
        }

        private void UpdateProductInfo(Product selectedProduct)
        {
            string availability = selectedProduct.Count > 0 ? "В наличии" : "Нет в наличии";
            string info = $"Наименование: {selectedProduct.Idname}\n" +
                          $"Производитель: {selectedProduct.IdmanufacturerNavigation?.Name}\n" +
                          $"Цена: {selectedProduct.Price} руб.\n" +
                          $"Скидка: {selectedProduct.Discount}%\n" +
                          $"Наличие: {selectedProduct.Count} шт. ({availability})";
            txtProductInfo.Text = info;
        }

        private int GetNextId()
        {
            return (_context.Orders.Max(o => (int?)o.Idorder) ?? 0) + 1;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!_isEditMode && cmbProduct.SelectedItem == null)
                {
                    MessageBox.Show("Выберите товар", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cmbPV.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пункт выдачи", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cmbStatus.SelectedItem == null)
                {
                    MessageBox.Show("Выберите статус заказа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFIO.Text))
                {
                    MessageBox.Show("Введите ФИО клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_isEditMode)
                {
                    _order.Date = dpDate.SelectedDate.HasValue ? DateOnly.FromDateTime(dpDate.SelectedDate.Value) : null;
                    _order.DateCome = dpDateCome.SelectedDate.HasValue ? DateOnly.FromDateTime(dpDateCome.SelectedDate.Value) : null;
                    _order.Idpv = (int?)cmbPV.SelectedValue;
                    _order.Fio = txtFIO.Text;
                    _order.Code = string.IsNullOrWhiteSpace(txtCode.Text) ? null : int.Parse(txtCode.Text);
                    _order.Idstatus = (int?)cmbStatus.SelectedValue;
                }
                else
                {
                    var selectedProduct = cmbProduct.SelectedItem as Product;
                    if (selectedProduct.Count <= 0)
                    {
                        MessageBox.Show("Товар отсутствует на складе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    Order newOrder = new Order
                    {
                        Idorder = GetNextId(),
                        Article = selectedProduct.Article,
                        Date = dpDate.SelectedDate.HasValue ? DateOnly.FromDateTime(dpDate.SelectedDate.Value) : null,
                        DateCome = dpDateCome.SelectedDate.HasValue ? DateOnly.FromDateTime(dpDateCome.SelectedDate.Value) : null,
                        Idpv = (int?)cmbPV.SelectedValue,
                        Fio = txtFIO.Text,
                        Code = string.IsNullOrWhiteSpace(txtCode.Text) ? null : int.Parse(txtCode.Text),
                        Idstatus = (int?)cmbStatus.SelectedValue
                    };

                    _context.Orders.Add(newOrder);

                    selectedProduct.Count--;
                }

                _context.SaveChanges();

                MessageBox.Show(_isEditMode ? "Заказ обновлен" : "Заказ добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Код заказа должен быть числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}