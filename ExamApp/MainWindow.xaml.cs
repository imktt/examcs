using System;
using System.Collections.ObjectModel;   // ObservableCollection
using System.ComponentModel;            // SortDescription, ListSortDirection
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;      // SelectionChangedEventArgs
using System.Windows.Data;              // CollectionViewSource
using System.Windows.Media.Imaging;
using System.Windows.Media;           // Brush (карточка: скидка красным через ресурс)
using Entities;                         // Product — сущность модели (BuildStub сейчас, .edmx после)

namespace ExamApp
{
    public partial class MainWindow : Window
    {
        private ICollectionView _view;   // «взгляд» на список: фильтр/сортировка — тут

        public MainWindow() => InitializeComponent();

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // 1) ВСЕ данные — через App.Context (формула препода). Другого пути к БД в проекте нет.
            var products = new ObservableCollection<Product>(App.Context.Products.ToList());

            // 2) «Взгляд» на коллекцию, не копия: фильтруем/сортируем ЕГО — данные не теряются.
            _view = CollectionViewSource.GetDefaultView(products);
            listView.ItemsSource = _view;

            // 3) Категории фильтра — тоже через App.Context + пункт «Все».
            cmbCategory.Items.Add("Все");
            foreach (string c in App.Context.Products
                         .Select(p => p.Category).Distinct().OrderBy(x => x).ToList())
                cmbCategory.Items.Add(c);
            cmbCategory.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
            cmbDir.SelectedIndex = 0;

            // Приветствие: текущий пользователь из статического свойства (пункт 3).
            Title = "Товары — вошёл: " + (App.CurrentUser?.Login ?? "гость");
            UpdateStatus();
        }

        // Один обработчик: поиск (TextChanged), фильтр (SelectionChanged/Checked),
        // сортировка (SelectionChanged). Всё сводится сюда.
        private void ApplyFilter(object sender, System.EventArgs e)
        {
            if (_view == null) return;

            _view.SortDescriptions.Clear();
            string prop = cmbSort.SelectedIndex == 1 ? "Name"
                          : cmbSort.SelectedIndex == 2 ? "Price"
                          : cmbSort.SelectedIndex == 3 ? "DiscountPercent" : null;
            if (prop != null)
                _view.SortDescriptions.Add(new SortDescription(prop,
                    cmbDir.SelectedIndex == 1 ? ListSortDirection.Descending
                                              : ListSortDirection.Ascending));

            string search = (txtSearch.Text ?? "").Trim().ToLowerInvariant();
            string cat    = cmbCategory.SelectedItem as string ?? "Все";
            bool onlyDisc = chkDiscount.IsChecked == true;

            _view.Filter = o =>
            {
                var p = (Product)o;
                if (!string.IsNullOrEmpty(search) && !(p.Name ?? "").ToLowerInvariant().Contains(search))
                    return false;
                if (cat != "Все" && p.Category != cat) return false;
                if (onlyDisc && p.DiscountPercent <= 0) return false;
                return true;
            };
            _view.Refresh();   // пересчитать список И счётчик (забыть = пункт 7 «не работает»)
            UpdateStatus();
        }

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateCard();
        }

        // Заглушка «через if» (пункт 5) + скидка красным через if (пункт 8).
        private void UpdateCard()
        {
            var p = listView.SelectedItem as Product;   // null, если ничего не выбрано
            if (p == null)
            {
                cardName.Text = ""; cardPrice.Text = ""; cardDiscount.Text = "";
                cardPhoto.Source = null; cardEmpty.Visibility = Visibility.Visible; return;
            }
            cardEmpty.Visibility = Visibility.Collapsed;
            cardName.Text  = p.Name;
            cardPrice.Text = "Цена: " + p.Price.ToString("N2") + " ₽ (со скидкой: " +
                             (p.Price * (1 - p.DiscountPercent / 100m)).ToString("N2") + " ₽)";

            if (p.Photo == null || p.Photo.Length == 0)           // фото в БД нет → заглушка
            {
                cardPhoto.Source = new BitmapImage(new Uri(Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "placeholder.png")));
            }
            else
            {
                var img = new BitmapImage();
                img.BeginInit();
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.StreamSource = new MemoryStream(p.Photo);    // байты из БД (EF/стаб отдал byte[])
                img.EndInit();
                img.Freeze();
                cardPhoto.Source = img;
            }

            if (p.DiscountPercent > 0)                            // скидка красным (пункт 8)
                cardDiscount.Foreground = (Brush)Application.Current.TryFindResource("BrushDiscountRed");
            else
                cardDiscount.Foreground = (Brush)Application.Current.TryFindResource("BrushText");
            cardDiscount.Text = "Скидка: " + p.DiscountPercent.ToString("0") + "%";
        }

        private void UpdateStatus() => txtStatus.Text = "Товаров: " + (_view?.Cast<object>().Count() ?? 0);
    }
}