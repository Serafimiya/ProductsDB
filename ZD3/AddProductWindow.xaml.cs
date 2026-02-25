using Microsoft.Win32;
using ZD3.ModelsDB;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ZD3.Views
{
    public partial class AddProductWindow : Window
    {
        private DishesContext _context;
        private Product _product;
        private string _selectedImagePath;
        private bool _isEditMode;
        private static bool _isWindowOpen = false;

        public AddProductWindow(DishesContext context, Product product = null)
        {
            if (_isWindowOpen)
            {
                MessageBox.Show("Окно редактирования уже открыто", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                Close();
                return;
            }

            InitializeComponent();
            _context = context;
            _product = product;
            _isEditMode = product != null;
            _isWindowOpen = true;
            this.Closed += (s, e) => _isWindowOpen = false;

            Title = _isEditMode ? "Редактирование товара" : "Добавление товара";
            txtId.Text = _isEditMode ? _product.Idproduct.ToString() : "Новый";
            txtId.IsReadOnly = true;

            LoadComboBoxes();
            if (_isEditMode) LoadProductData();
        }

        private void LoadComboBoxes()
        {
            cmbName.ItemsSource = _context.Names.ToList();
            cmbType.ItemsSource = _context.Types.ToList();
            cmbProvider.ItemsSource = _context.Providers.ToList();
            cmbManufacturer.ItemsSource = _context.Manufacturers.ToList();
        }

        private void LoadProductData()
        {
            txtArticle.Text = _product.Article;
            cmbName.SelectedValue = _product.Idname;
            cmbType.SelectedValue = _product.Idtype;
            cmbProvider.SelectedValue = _product.Idprovider;
            cmbManufacturer.SelectedValue = _product.Idmanufacturer;

            txtCount.Text = _product.Count?.ToString();
            txtPrice.Text = _product.Price?.ToString();
            txtDescription.Text = _product.Description;
            txtImage.Text = _product.Image;

            LoadImagePreview(_product.Image);
        }

        private void LoadImagePreview(string imageName)
        {
            if (string.IsNullOrWhiteSpace(imageName))
            {
                imgPreview.Source = null;
                return;
            }

            try
            {
                // Формируем путь к папке img рядом с exe
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string imagePath = Path.Combine(baseDir, "img", imageName);

                // Проверяем, существует ли файл
                if (!File.Exists(imagePath))
                {
                    MessageBox.Show($"Файл изображения не найден:\n{imagePath}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    imgPreview.Source = null;
                    return;
                }

                // Загружаем изображение
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                bitmap.DecodePixelWidth = 300;  // ширина
                bitmap.DecodePixelHeight = 200; // высота
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze(); // для безопасности потоков

                imgPreview.Source = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке изображения:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                imgPreview.Source = null;
            }
        }

        private void btnBrowseImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|All files (*.*)|*.*",
                Title = "Выберите изображение товара"
            };

            string imgFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "img");
            if (!Directory.Exists(imgFolder)) Directory.CreateDirectory(imgFolder);

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedImagePath = openFileDialog.FileName;
                string fileName = Path.GetFileName(_selectedImagePath);
                string destPath = Path.Combine(imgFolder, fileName);

                try
                {
                    // Копирование изображения
                    if (!_selectedImagePath.Equals(destPath, StringComparison.OrdinalIgnoreCase))
                    {
                        if (File.Exists(destPath))
                        {
                            string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                            string ext = Path.GetExtension(fileName);
                            int counter = 1;

                            while (File.Exists(destPath))
                            {
                                fileName = $"{nameWithoutExt}_{counter}{ext}";
                                destPath = Path.Combine(imgFolder, fileName);
                                counter++;
                            }
                        }
                        File.Copy(_selectedImagePath, destPath);
                    }

                    // Удаляем старое изображение, если есть и оно отличается
                    if (_isEditMode && !string.IsNullOrWhiteSpace(_product.Image) && _product.Image != fileName)
                    {
                        string oldPath = Path.Combine(imgFolder, _product.Image);
                        if (File.Exists(oldPath))
                        {
                            File.Delete(oldPath);
                        }
                    }

                    txtImage.Text = fileName;
                    LoadImagePreview(fileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при копировании изображения: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private int GetNextId()
        {
            return (_context.Products.Max(p => (int?)p.Idproduct) ?? 0) + 1;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtArticle.Text))
                {
                    MessageBox.Show("Введите артикул товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (cmbType.SelectedItem == null)
                {
                    MessageBox.Show("Выберите тип товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!int.TryParse(txtCount.Text, out int count) || count < 0)
                {
                    MessageBox.Show("Количество должно быть неотрицательным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!decimal.TryParse(txtPrice.Text.Replace('.', ','), out decimal price) || price < 0)
                {
                    MessageBox.Show("Цена должна быть неотрицательным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_isEditMode)
                {
                    _product.Article = txtArticle.Text;
                    _product.Idtype = (int)cmbType.SelectedValue;
                    _product.Idmanufacturer = cmbManufacturer.SelectedValue != null ? (int?)cmbManufacturer.SelectedValue : null;
                    _product.Count = count;
                    _product.Price = (int)price;
                    _product.Description = txtDescription.Text;
                    _product.Image = string.IsNullOrWhiteSpace(txtImage.Text) ? null : txtImage.Text;
                }
                else
                {
                    Product newProduct = new Product
                    {
                        Idproduct = GetNextId(),
                        Article = txtArticle.Text,
                        Idtype = (int)cmbType.SelectedValue,
                        Idmanufacturer = cmbManufacturer.SelectedValue != null ? (int?)cmbManufacturer.SelectedValue : null,
                        Count = count,
                        Price = (int)price,
                        Description = txtDescription.Text,
                        Image = string.IsNullOrWhiteSpace(txtImage.Text) ? null : txtImage.Text
                    };
                    _context.Products.Add(newProduct);
                }

                _context.SaveChanges();
                MessageBox.Show(_isEditMode ? "Товар обновлен" : "Товар добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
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