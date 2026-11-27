using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using WpfApp1.model;

namespace WpfApp1;

public partial class ProductEditWindow : Window
{
    private readonly AppDbContext db = new();
    private readonly string? _article;
    private Product? _product;
    private string? _currentImage;
    private string? _pickedImage;
    private bool _removeImage;

    public ProductEditWindow(string? article)
    {
        InitializeComponent();
        _article = article;

        LoadLookups();

        if (article == null)
        {
            HeaderText.Text = "Добавление товара";
            DiscountBox.Text = "0";
            StockBox.Text = "0";
            CategoryBox.SelectedIndex = 0;
            UnitBox.SelectedIndex = 0;
            ProducerBox.SelectedIndex = 0;
            SupplierBox.SelectedIndex = 0;
        }
        else
        {
            HeaderText.Text = "Редактирование товара";
            ArticleBox.IsReadOnly = true;
            LoadProduct();
        }

        UpdatePhotoPreview();
        Closed += (_, _) => db.Dispose();
    }

    private void LoadLookups()
    {
        CategoryBox.ItemsSource = db.Categories.OrderBy(c => c.Name).ToList();
        UnitBox.ItemsSource = db.UnitsMeasurements.OrderBy(u => u.Name).ToList();
        ProducerBox.ItemsSource = db.Producers.OrderBy(p => p.Name).ToList();

        var suppliers = new List<object>();
        foreach (var supplier in db.Suppliers.OrderBy(s => s.Surname).ToList())
        {
            string title = (supplier.Name + " " + supplier.Surname + " " + supplier.Patronymic).Trim();
            suppliers.Add(new { Id = supplier.Id, Title = title });
        }
        SupplierBox.ItemsSource = suppliers;
    }

    private void LoadProduct()
    {
        _product = db.Products.FirstOrDefault(p => p.Article == _article);
        if (_product == null)
        {
            MessageBox.Show("Товар не найден.");
            DialogResult = false;
            return;
        }

        var warehouse = db.Warehouses.FirstOrDefault(w => w.ArticleProduct == _article);
        var link = db.ProducersSuppliers.FirstOrDefault(ps => ps.ArticleProduct == _article);

        ArticleBox.Text = _product.Article;
        NameBox.Text = _product.Name;
        CategoryBox.SelectedValue = _product.IdCategory;
        UnitBox.SelectedValue = _product.IdUnit;
        ProducerBox.SelectedValue = _product.IdProducer;
        SupplierBox.SelectedValue = link == null ? null : link.IdSupplier;
        PriceBox.Text = _product.Price.ToString("0.00");
        DiscountBox.Text = _product.Discount.ToString();
        StockBox.Text = (warehouse == null ? 0 : warehouse.Quantity).ToString();
        DescriptionBox.Text = _product.Description ?? "";
        _currentImage = _product.Image;
    }

    private void ChoosePhoto_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog();
        dialog.Title = "Выберите изображение товара";
        dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp|Все файлы|*.*";

        if (dialog.ShowDialog(this) == true)
        {
            _pickedImage = dialog.FileName;
            _removeImage = false;
            UpdatePhotoPreview();
        }
    }

    private void ClearPhoto_Click(object sender, RoutedEventArgs e)
    {
        _pickedImage = null;
        _removeImage = true;
        UpdatePhotoPreview();
    }

    private void UpdatePhotoPreview()
    {
        try
        {
            if (_pickedImage != null)
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.UriSource = new Uri(_pickedImage, UriKind.Absolute);
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();
                PhotoPreview.Source = image;
            }
            else if (_removeImage)
            {
                PhotoPreview.Source = null;
            }
            else
            {
                PhotoPreview.Source = PhotoConverter.Load(_currentImage);
            }
        }
        catch
        {
            PhotoPreview.Source = null;
        }

        PhotoPlaceholder.Visibility = PhotoPreview.Source == null ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {

        string article = ArticleBox.Text.Trim();
        string name = NameBox.Text.Trim();

        if (article.Length == 0 || name.Length == 0)
        {
            MessageBox.Show("Заполните артикул и наименование");
            return;
        }

        if (CategoryBox.SelectedValue == null || UnitBox.SelectedValue == null ||
            ProducerBox.SelectedValue == null || SupplierBox.SelectedValue == null)
        {
            MessageBox.Show("Выберите категорию, единицу измерения, производителя и поставщика");
            return;
        }

        decimal price;
        string priceText = PriceBox.Text.Trim().Replace(',', '.');
        if (!decimal.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out price) || price < 0)
        {
            MessageBox.Show("Цена должна быть неотрицательным числом");
            return;
        }

        int discount;
        if (!int.TryParse(DiscountBox.Text.Trim(), out discount) || discount < 0 || discount > 100)
        {
            MessageBox.Show("Скидка должна быть целым числом от 0 до 100");
            return;
        }

        int stock;
        if (!int.TryParse(StockBox.Text.Trim(), out stock) || stock < 0)
        {
            MessageBox.Show("Количество на складе должно быть неотрицательным числом.");
            return;
        }

        if (_product == null && db.Products.Any(p => p.Article == article))
        {
            MessageBox.Show("Товар с таким артикулом уже есть в каталоге");
            return;
        }

        string? newImage = _currentImage;
        if (_pickedImage != null)
        {
            newImage = CopyPhoto(_pickedImage);
        }
        if (_removeImage)
        {
            newImage = null;
        }

        Product product = _product ?? new Product { Article = article };
        product.Name = name;
        product.IdCategory = (int)CategoryBox.SelectedValue;
        product.IdUnit = (int)UnitBox.SelectedValue;
        product.IdProducer = (int)ProducerBox.SelectedValue;
        product.Price = price;
        product.Discount = discount;
        product.Description = DescriptionBox.Text.Trim().Length == 0 ? null : DescriptionBox.Text.Trim();
        product.Image = newImage;

        if (_product == null)
        {
            db.Products.Add(product);
        }

        Warehouse warehouse = db.Warehouses.FirstOrDefault(w => w.ArticleProduct == article);
        if (warehouse == null)
        {
            warehouse = new Warehouse { ArticleProduct = article, ArticleProductNavigation = product };
            db.Warehouses.Add(warehouse);
        }
        warehouse.Quantity = stock;

        int supplierId = (int)SupplierBox.SelectedValue;
        bool hasLink = db.ProducersSuppliers.Any(ps => ps.ArticleProduct == article && ps.IdSupplier == supplierId);
        if (!hasLink)
        {
            db.ProducersSuppliers.Add(new ProducersSupplier
            {
                ArticleProduct = article,
                IdSupplier = supplierId,
                ArticleProductNavigation = product
            });
        }

        try
        {
            db.SaveChanges();
            if (newImage != _currentImage)
            {
                PhotoConverter.DeleteFile(_currentImage);
            }
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить товар");
        }
    }

    private static string CopyPhoto(string sourcePath)
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "Photos");
        Directory.CreateDirectory(folder);

        string fileName = "product_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + Path.GetExtension(sourcePath);
        File.Copy(sourcePath, Path.Combine(folder, fileName), true);
        return "Photos/" + fileName;
    }
}
