using System.Data;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.model;

namespace WpfApp1;

public partial class OrderEditWindow : Window
{
    private readonly int? _orderId;
    private readonly DataTable _items = new();
    private readonly DataTable _products = new();
    private bool _filling;

    public OrderEditWindow(int? orderId)
    {
        InitializeComponent();
        _orderId = orderId;

        LoadLookups();

        _items.Columns.Add("Article", typeof(string));
        _items.Columns.Add("Name", typeof(string));
        _items.Columns.Add("Quantity", typeof(int));
        _items.Columns.Add("Price", typeof(decimal));
        _items.Columns.Add("Amount", typeof(decimal));
        _items.ColumnChanged += Items_ColumnChanged;
        ItemsGrid.ItemsSource = _items.DefaultView;

        if (orderId == null)
        {
            HeaderText.Text = "Новый заказ";
            Title = "ЧитайГород — добавление заказа";
            OrderDatePicker.SelectedDate = DateTime.Today;
            if (ClientBox.Items.Count > 0) ClientBox.SelectedIndex = 0;
            if (StatusBox.Items.Count > 0) StatusBox.SelectedIndex = 0;
            if (PickupBox.Items.Count > 0) PickupBox.SelectedIndex = 0;
        }
        else
        {
            HeaderText.Text = "Заказ № " + orderId;
            Title = "ЧитайГород — редактирование заказа";
            LoadOrder(orderId.Value);
        }

        UpdateTotal();
    }

    private void LoadLookups()
    {
        AppDbContext db = new AppDbContext();

        var clients = new List<object>();
        foreach (var user in db.Users.OrderBy(u => u.Surname).ToList())
        {
            string title = (user.Surname + " " + user.Name + " " + user.Patronymic).Trim();
            clients.Add(new { Id = user.Id, Title = title });
        }
        ClientBox.ItemsSource = clients;

        StatusBox.ItemsSource = db.Statuses.OrderBy(s => s.Name).ToList();

        var pickupList = db.PickupPoints
            .Select(p => new
            {
                p.Id,
                Title = p.IdStreetNavigation.IdCityNavigation.Name + ", " +
                        p.IdStreetNavigation.Name + ", д. " + p.NumberHome
            })
            .OrderBy(p => p.Title)
            .ToList();
        PickupBox.ItemsSource = pickupList;

        _products.Columns.Add("Article", typeof(string));
        _products.Columns.Add("Name", typeof(string));
        _products.Columns.Add("Price", typeof(decimal));
        foreach (var product in db.Products.OrderBy(p => p.Name).ToList())
        {
            _products.Rows.Add(product.Article, product.Name, product.Price);
        }
        _products.PrimaryKey = new DataColumn[] { _products.Columns["Article"] };
        ProductColumn.ItemsSource = _products.DefaultView;
        ProductPicker.ItemsSource = _products.DefaultView;
    }

    private void LoadOrder(int orderId)
    {
        using var db = new AppDbContext();
        var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null)
        {
            MessageBox.Show("Заказ не найден.");
            DialogResult = false;
            return;
        }

        ClientBox.SelectedValue = order.IdUser;
        StatusBox.SelectedValue = order.IdStatus;
        PickupBox.SelectedValue = order.IdPickupPoint;
        OrderDatePicker.SelectedDate = order.DateOrder.ToDateTime(TimeOnly.MinValue);
        DeliveryDatePicker.SelectedDate = order.DateDelivery == null
            ? null
            : order.DateDelivery.Value.ToDateTime(TimeOnly.MinValue);

        _filling = true;
        foreach (var item in db.OrdersProducts.Where(x => x.IdOrder == orderId).OrderBy(x => x.Id).ToList())
        {
            DataRow product = _products.Rows.Find(item.ArticleProduct);
            DataRow row = _items.NewRow();
            row["Article"] = item.ArticleProduct;
            row["Name"] = product == null ? item.ArticleProduct : product["Name"];
            row["Quantity"] = item.Quantity;
            row["Price"] = item.Price;
            row["Amount"] = item.Amount;
            _items.Rows.Add(row);
        }
        _filling = false;
    }

    private void Items_ColumnChanged(object sender, DataColumnChangeEventArgs e)
    {
        if (_filling)
        {
            return;
        }

        if (e.Column.ColumnName != "Article" && e.Column.ColumnName != "Quantity")
        {
            return;
        }

        string article = e.Row["Article"] == DBNull.Value ? "" : e.Row["Article"].ToString();
        DataRow product = _products.Rows.Find(article);

        if (product == null)
        {
            e.Row["Name"] = "";
            e.Row["Price"] = 0m;
            e.Row["Amount"] = 0m;
        }
        else
        {
            int quantity;
            int.TryParse(Convert.ToString(e.Row["Quantity"]), out quantity);
            decimal price = Convert.ToDecimal(product["Price"]);
            e.Row["Name"] = product["Name"];
            e.Row["Price"] = price;
            e.Row["Amount"] = price * quantity;
        }

        UpdateTotal();
    }

    private void AddItemRow()
    {
        if (ProductPicker.SelectedValue == null)
        {
            ErrorText.Text = "Выберите товар из списка.";
            return;
        }

        string article = ProductPicker.SelectedValue.ToString()!;
        DataRow product = _products.Rows.Find(article);
        if (product == null)
        {
            ErrorText.Text = "Товар не найден.";
            return;
        }

        foreach (DataRow row in _items.Rows)
        {
            if (row["Article"].ToString() == article)
            {
                ErrorText.Text = "Этот товар уже добавлен в заказ.";
                return;
            }
        }

        ErrorText.Text = "";
        DataRow item = _items.NewRow();
        item["Article"] = product["Article"];
        item["Name"] = product["Name"];
        item["Quantity"] = 1;
        item["Price"] = product["Price"];
        item["Amount"] = product["Price"];
        _items.Rows.Add(item);
        UpdateTotal();
    }

    private void Quantity_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is not TextBox box || box.DataContext is not DataRowView view)
        {
            return;
        }

        if (!int.TryParse(box.Text, out int quantity) || quantity <= 0)
        {
            return;
        }

        DataRow row = view.Row;
        string article = row["Article"] == DBNull.Value ? "" : row["Article"].ToString()!;
        DataRow product = _products.Rows.Find(article);
        if (product == null)
        {
            return;
        }

        decimal price = Convert.ToDecimal(product["Price"]);
        view["Price"] = price;
        view["Amount"] = price * quantity;
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        decimal total = 0;
        foreach (var item in ItemsGrid.Items)
        {
            if (item is DataRowView view && view.Row.RowState != DataRowState.Deleted)
            {
                object amount = view["Amount"];
                if (amount != DBNull.Value)
                {
                    total += Convert.ToDecimal(amount);
                }
            }
        }

        TotalText.Text = "Итого: " + total.ToString("N2") + " ₽";
    }

    private void AddItem_Click(object sender, RoutedEventArgs e)
    {
        AddItemRow();
    }

    private void RemoveItem_Click(object sender, RoutedEventArgs e)
    {
        if (ItemsGrid.SelectedItem is DataRowView view)
        {
            _items.Rows.Remove(view.Row);
            UpdateTotal();
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";

        
        ItemsGrid.CommitEdit(DataGridEditingUnit.Cell, true);
        ItemsGrid.CommitEdit(DataGridEditingUnit.Row, true);
        foreach (var item in ItemsGrid.Items)
        {
            if (item is DataRowView view && view.IsEdit)
            {
                view.EndEdit();
            }
        }

        if (ClientBox.SelectedValue == null || StatusBox.SelectedValue == null || PickupBox.SelectedValue == null)
        {
            ErrorText.Text = "Выберите клиента, статус и пункт выдачи.";
            return;
        }

        if (OrderDatePicker.SelectedDate == null)
        {
            ErrorText.Text = "Укажите дату заказа.";
            return;
        }

        DateTime orderDate = OrderDatePicker.SelectedDate.Value;
        DateTime? deliveryDate = DeliveryDatePicker.SelectedDate;
        if (deliveryDate != null && deliveryDate.Value.Date < orderDate.Date)
        {
            ErrorText.Text = "Дата доставки не может быть раньше даты заказа.";
            return;
        }

        if (_items.Rows.Count == 0)
        {
            ErrorText.Text = "Добавьте хотя бы одну позицию в заказ.";
            return;
        }

        var used = new List<string>();
        foreach (DataRow row in _items.Rows)
        {
            string article = row["Article"] == DBNull.Value ? "" : row["Article"].ToString();
            if (article.Length == 0)
            {
                ErrorText.Text = "Выберите товар в каждой позиции.";
                return;
            }

            int quantity;
            if (!int.TryParse(Convert.ToString(row["Quantity"]), out quantity) || quantity <= 0)
            {
                ErrorText.Text = "Количество должно быть больше нуля.";
                return;
            }

            if (used.Contains(article))
            {
                ErrorText.Text = "В заказе не должно быть повторяющихся товаров.";
                return;
            }
            used.Add(article);
        }

        using var db = new AppDbContext();

        Order order;
        if (_orderId == null)
        {
            order = new Order();
            db.Orders.Add(order);
        }
        else
        {
            order = db.Orders.FirstOrDefault(o => o.Id == _orderId.Value);
            if (order == null)
            {
                ErrorText.Text = "Заказ не найден.";
                return;
            }
        }

        var oldItems = _orderId == null
            ? new List<OrdersProduct>()
            : db.OrdersProducts.Where(x => x.IdOrder == order.Id).ToList();

        foreach (DataRow row in _items.Rows)
        {
            string article = row["Article"].ToString()!;
            int quantity = Convert.ToInt32(row["Quantity"]);

            int available = 0;
            var warehouse = db.Warehouses.FirstOrDefault(w => w.ArticleProduct == article);
            if (warehouse != null)
            {
                available = warehouse.Quantity;
            }

            foreach (var old in oldItems)
            {
                if (old.ArticleProduct == article)
                {
                    available += old.Quantity;
                }
            }

            if (quantity > available)
            {
                ErrorText.Text = "Недостаточно товара на складе: " + article + " (доступно " + available + ").";
                return;
            }
        }

        order.IdUser = (int)ClientBox.SelectedValue;
        order.IdStatus = (int)StatusBox.SelectedValue;
        order.IdPickupPoint = (int)PickupBox.SelectedValue;
        order.DateOrder = DateOnly.FromDateTime(orderDate);
        order.DateDelivery = deliveryDate == null ? null : DateOnly.FromDateTime(deliveryDate.Value);

        var changes = new Dictionary<string, int>();
        foreach (var old in oldItems)
        {
            changes[old.ArticleProduct] = changes.GetValueOrDefault(old.ArticleProduct) - old.Quantity;
        }

        foreach (DataRow row in _items.Rows)
        {
            string article = row["Article"].ToString()!;
            int quantity = Convert.ToInt32(row["Quantity"]);
            changes[article] = changes.GetValueOrDefault(article) + quantity;
        }

        foreach (var pair in changes)
        {
            var warehouse = db.Warehouses.FirstOrDefault(w => w.ArticleProduct == pair.Key);
            if (warehouse == null)
            {
                warehouse = new Warehouse { ArticleProduct = pair.Key };
                db.Warehouses.Add(warehouse);
            }

            warehouse.Quantity -= pair.Value;
        }

        try
        {
            db.OrdersProducts.RemoveRange(oldItems);

            foreach (DataRow row in _items.Rows)
            {
                string article = row["Article"].ToString()!;
                int quantity = Convert.ToInt32(row["Quantity"]);
                decimal price = Convert.ToDecimal(row["Price"]);

                db.OrdersProducts.Add(new OrdersProduct
                {
                    IdOrderNavigation = order,
                    ArticleProduct = article,
                    Quantity = quantity,
                    Price = price,
                    Amount = price * quantity
                });
            }

            db.SaveChanges();
            DialogResult = true;
        }
        catch (Exception ex)
        {
            ErrorText.Text = "Не удалось сохранить заказ: " + ex.Message;
        }
    }
}
