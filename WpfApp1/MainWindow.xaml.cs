using System.Windows;
using System.Windows.Controls;
using WpfApp1.model;

namespace WpfApp1;

public partial class MainWindow : Window
{
     User _user;
     bool _ready;
     bool _productEditOpen;
     bool _orderEditOpen;

    public MainWindow(User? user)
    {
        InitializeComponent();
        _user = user;

        LogoImage.Source = ResourceImages.Load("/Resources/logo.png");

        using (var db = new AppDbContext())
        {
            var categories = db.Categories.OrderBy(c => c.Name).ToList();
            categories.Insert(0, new Category { Id = 0, Name = "Все категории" });
            CategoryBox.ItemsSource = categories;
            CategoryBox.SelectedIndex = 0;

            var statuses = db.Statuses.OrderBy(s => s.Name).ToList();
            statuses.Insert(0, new Status { Id = 0, Name = "Все статусы" });
            OrderStatusBox.ItemsSource = statuses;
            OrderStatusBox.SelectedIndex = 0;
        }

        SortBox.ItemsSource = new[]
        {
            "По названию",
            "Цена: по возрастанию",
            "Цена: по убыванию",
            "Остаток: по возрастанию",
            "Остаток: по убыванию"
        };
        SortBox.SelectedIndex = 0;

        DiscountBox.ItemsSource = new[] 
        { 
            "Все диапазоны", 
            "0-12,99%", 
            "13-16,99%", 
            "17%+" 
        };
        DiscountBox.SelectedIndex = 0;

        if (user == null)
        {
            UserNameText.Text = "Гость";
            RoleText.Text = "Гость";
        }
        else
        {
            UserNameText.Text = (user.Surname + " " + user.Name + " " + user.Patronymic).Trim();
            RoleText.Text = user.IdRole == 1 ? "Администратор" : user.IdRole == 2 ? "Менеджер" : "Авторизированный клиент";
        }

        bool isAdmin = user != null && user.IdRole == 1;
        bool isManager = user != null && user.IdRole == 2;

        if (isAdmin || isManager)
        {
            OrdersButton.Visibility = Visibility.Visible;
            FilterPanel.Visibility = Visibility.Visible;
        }

        if (isAdmin)
        {
            AdminPanel.Visibility = Visibility.Visible;
            OrdersAdminPanel.Visibility = Visibility.Visible;
        }

        _ready = true;
        LoadProducts();
        LoadOrders();
    }

    private void LoadProducts()
    {
        using var db = new AppDbContext();
        var query = db.ViewProducts.AsQueryable();

        string search = SearchBox.Text.Trim().ToLower();
        if (search.Length > 0)
        {
            query = query.Where(p =>
                p.Name.ToLower().Contains(search) ||
                p.Article.ToLower().Contains(search) ||
                (p.Description ?? "").ToLower().Contains(search) ||
                (p.Category ?? "").ToLower().Contains(search) ||
                (p.Producer ?? "").ToLower().Contains(search) ||
                (p.Supplier ?? "").ToLower().Contains(search));
        }

        if (CategoryBox.SelectedItem is Category category && category.Id != 0)
        {
            query = query.Where(p => p.Category == category.Name);
        }

        int discount = DiscountBox.SelectedIndex;
        if (discount == 1)
        {
            query = query.Where(p => p.Discount <= 12);
        }
        else if (discount == 2)
        {
            query = query.Where(p => p.Discount >= 13 && p.Discount <= 16);
        }
        else if (discount == 3)
        {
            query = query.Where(p => p.Discount >= 17);
        }

        switch (SortBox.SelectedIndex)
        {
            case 1:
                query = query.OrderBy(p => p.Price);
                break;
            case 2:
                query = query.OrderByDescending(p => p.Price);
                break;
            case 3:
                query = query.OrderBy(p => p.Stock);
                break;
            case 4:
                query = query.OrderByDescending(p => p.Stock);
                break;
            default:
                query = query.OrderBy(p => p.Name);
                break;
        }

        ProductList.ItemsSource = query.ToList();
    }

    private void LoadOrders()
    {
        using var db = new AppDbContext();
        var query = db.ViewOrders.AsQueryable();

        string search = OrderSearchBox.Text.Trim().ToLower();
        if (search.Length > 0)
        {
            if (int.TryParse(search, out int number))
            {
                query = query.Where(o => o.Id == number || (o.Client ?? "").ToLower().Contains(search));
            }
            else
            {
                query = query.Where(o => (o.Client ?? "").ToLower().Contains(search));
            }
        }

        if (OrderStatusBox.SelectedItem is Status status && status.Id != 0)
        {
            query = query.Where(o => o.Status == status.Name);
        }

        OrdersList.ItemsSource = query.OrderByDescending(o => o.DateOrder).ThenByDescending(o => o.Id).ToList();
    }

    private void Filter_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_ready)
        {
            LoadProducts();
        }
    }    private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_ready)
        {
            LoadProducts();
        }
    }

    private void OrderFilter_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_ready)
        {
            LoadOrders();
        }
    }

    private void OrderFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_ready)
        {
            LoadOrders();
        }
    }

    private void ProductList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_user == null || _user.IdRole != 1)
        {
            return;
        }

        if (ProductList.SelectedItem != null)
        {
            Edit_Click(sender, e);
        }
    }

    private void OrdersList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_user == null || _user.IdRole != 1)
        {
            return;
        }

        if (OrdersList.SelectedItem != null)
        {
            EditOrder_Click(sender, e);
        }
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        _ready = false;
        SearchBox.Text = "";
        CategoryBox.SelectedIndex = 0;
        DiscountBox.SelectedIndex = 0;
        SortBox.SelectedIndex = 0;
        _ready = true;
        LoadProducts();
    }

    private void Products_Click(object sender, RoutedEventArgs e)
    {
        ProductsView.Visibility = Visibility.Visible;
        OrdersView.Visibility = Visibility.Hidden;
    }

    private void Orders_Click(object sender, RoutedEventArgs e)
    {
        ProductsView.Visibility = Visibility.Hidden;
        OrdersView.Visibility = Visibility.Visible;
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        var login = new LoginWindow();
        login.Show();
        Close();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (_productEditOpen)
        {
            MessageBox.Show("Окно редактирования товара открыто");
            return;
        }

        _productEditOpen = true;
        try
        {
            ProductEditWindow window = new ProductEditWindow(null);
            if (window.ShowDialog() == true)
            {
                LoadProducts();
            }
        }
        finally
        {
            _productEditOpen = false;
        }
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (ProductList.SelectedItem is not ViewProduct product || product.Article == null)
        {
            MessageBox.Show("Выберите товар в каталоге.");
            return;
        }

        if (_productEditOpen)
        {
            MessageBox.Show("Окно редактирования товара уже открыто.");
            return;
        }

        _productEditOpen = true;
        try
        {
            var window = new ProductEditWindow(product.Article);
            if (window.ShowDialog() == true)
            {
                LoadProducts();
            }
        }
        finally
        {
            _productEditOpen = false;
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (ProductList.SelectedItem is not ViewProduct product || product.Article == null)
        {
            MessageBox.Show("Выберите товар в каталоге.");
            return;
        }

        if (MessageBox.Show("Удалить товар «" + product.Name + "»?", "Удаление товара",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
        {
            return;
        }

        using var db = new AppDbContext();

        if (db.OrdersProducts.Any(x => x.ArticleProduct == product.Article))
        {
            MessageBox.Show("Товар входит в заказ, поэтому удалить его нельзя.");
            return;
        }

        var entity = db.Products.FirstOrDefault(x => x.Article == product.Article);
        if (entity != null)
        {
            db.Products.Remove(entity);
            db.SaveChanges();
            PhotoConverter.DeleteFile(product.Image);
        }

        LoadProducts();
    }

    private void AddOrder_Click(object sender, RoutedEventArgs e)
    {
        if (_orderEditOpen)
        {
            MessageBox.Show("Окно редактирования заказа уже открыто.");
            return;
        }

        _orderEditOpen = true;
        try
        {
            var window = new OrderEditWindow(null) { Owner = this };
            if (window.ShowDialog() == true)
            {
                LoadOrders();
                LoadProducts();
            }
        }
        finally
        {
            _orderEditOpen = false;
        }
    }

    private void EditOrder_Click(object sender, RoutedEventArgs e)
    {
        if (OrdersList.SelectedItem is not ViewOrder order || order.Id == null)
        {
            MessageBox.Show("Выберите заказ в списке.");
            return;
        }

        if (_orderEditOpen)
        {
            MessageBox.Show("Окно редактирования заказа уже открыто.");
            return;
        }

        _orderEditOpen = true;
        try
        {
            var window = new OrderEditWindow(order.Id.Value) { Owner = this };
            if (window.ShowDialog() == true)
            {
                LoadOrders();
                LoadProducts();
            }
        }
        finally
        {
            _orderEditOpen = false;
        }
    }

    private void DeleteOrder_Click(object sender, RoutedEventArgs e)
    {
        if (OrdersList.SelectedItem is not ViewOrder order || order.Id == null)
        {
            MessageBox.Show("Выберите заказ в списке.");
            return;
        }

        if (MessageBox.Show("Удалить заказ № " + order.Id + "?", "Удаление заказа",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
        {
            return;
        }

        AppDbContext db = new AppDbContext();
        var entity = db.Orders.FirstOrDefault(x => x.Id == order.Id.Value);
        if (entity != null)
        {
            var items = db.OrdersProducts.Where(x => x.IdOrder == entity.Id).ToList();
            foreach (var item in items)
            {
                var warehouse = db.Warehouses.FirstOrDefault(w => w.ArticleProduct == item.ArticleProduct);
                if (warehouse != null)
                {
                    warehouse.Quantity += item.Quantity;
                }
            }

            db.Orders.Remove(entity);
            db.SaveChanges();
        }

        LoadOrders();
        LoadProducts();
    }
}
