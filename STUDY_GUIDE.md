# STUDY_GUIDE — как вручную написать экзаменационный проект (способ препода: EF + статический Context)

Способ подключения, как сказал препод (3 пункта — выучить дословно, это и есть шаг 2 защиты):
1. Подключить пакет **EntityFramework** (NuGet).
2. Добавить элемент данных **ADO.NET** (Add → New Item → Data → ADO.NET Entity Data Model) →
   «Generate from database» из уже развёрнутой БД → выбрать таблицы → namespace модели `Entities`.
3. В `App.xaml.cs` — статический контекст и текущий пользователь, **работать только через него**:

```csharp
public partial class App : Application
{
    public static Entities.practicEntities Context { get; } = new Entities.practicEntities();
    public static User CurrentUser = null;
    ...
}
```

У препода БД/контекст `practic`, namespace модели `Entities`, сущность `User` (таблица Users → User).
Свои имена подставь: имя .edmx = имя контекста, namespace = где сгенерились классы (посмотри в
сгенерированном `Product.cs`). У него `Entities.practicEntities` — у тебя может быть
`Entities.ExamEntities` и т.п. Формула не меняется.

Ниже — весь код руками, порядок написания, порядок сдачи и ответы. Порядок СДАЧИ — как сказал
препод (стили → база → авторизация → главное окно), порядок НАПИСАНИЯ — по зависимостям
(БД/пакет/модель раньше окон). Это разные списки, не путай.

---

## 0. Что VS создаёт за тебя, а что пишешь руками

File → New → Project → **WPF App (.NET Framework) 4.8** → ExamApp. VS сам: App.xaml (+cs),
MainWindow.xaml (+cs), AssemblyInfo, весь csproj со ссылками. Руками добавляешь:

1. **Пакет**: правый клик References (или проект) → Manage NuGet Packages → поиск
   `EntityFramework` → Install (EF 6.4.4 для 4.8; или консоль: `Install-Package EntityFramework`).
   Появятся ссылки EntityFramework, EntityFramework.SqlServer + в App.config секция
   `<entityFramework>` — **не трогать**.
2. **Элемент данных ADO.NET**: правый клик по проекту → Add → New Item → вкладка **Data** →
   **ADO.NET Entity Data Model** → имя `practicEntities.edmx` → мастер: «Generate from database»
   → New Connection: Data Source = свой instance (`.` = default, как на этой машине), база
   ExamDb → таблицы **Users, Products** → namespace модели `Entities` → Finish.
   VS сгенерит: .edmx (диаграмма), `practicEntities.Context.cs` (класс `practicEntities :
   DbContext`), `User.cs`, `Product.cs` (сущности), и **допишет в App.config** строку
   `metadata=res://*/...` с provider connection string. Сгенерированное не переписываешь —
   это «база готова, подключил» (пункт 2 билета).
3. Папки `Converters`, `Resources\Images` (для конвертеров и заглушки). Окно входа:
   Add → Window → `LoginWindow` (файл даёт VS, содержимое пишешь ты).
4. ПИШЕШЬ: `App.xaml` (ресурсы — пункт 6), `App.xaml.cs` (Context + CurrentUser + конвертеры),
   `LoginWindow.*` (пункт 3), `MainWindow.*` (пункты 4,5,7,8).

Связка, объясняющая весь XAML: `x:Class="ExamApp.App"` склеивает App.xaml и App.xaml.cs в один
partial-класс — поэтому `App.Context` и `App.CurrentUser` доступны из любого окна без передачи.

---

## 1. Порядок написания (по зависимостям, ~60 мин)

| # | Мин | Что | Проверка |
|---|---|---|---|
| 0 | 3 | `sqlcmd -S . -i sql\01_create_database.sql` (БД нужна мастеру .edmx — иначе «Generate from database» нечего выбирать) | `SELECT COUNT(*) FROM Products` → 5 |
| 1 | 2 | Проект WPF 4.8 | Ctrl+Shift+B |
| 2 | 3 | NuGet → EntityFramework | References: EntityFramework, EntityFramework.SqlServer |
| 3 | 5 | Add → New Item → Data → **ADO.NET Entity Data Model** `practicEntities.edmx` → из БД → Users, Products, namespace `Entities` | в проекте появились `practicEntities.Context.cs`, `User.cs`, `Product.cs`; App.config дописан (не трогай) |
| 4 | 2 | `App.xaml.cs`: Context + CurrentUser (раздел 2.2 — формула препода дословно) + регистрация конвертеров | using Entities; собралось |
| 5 | 6 | `App.xaml`: 8 ключей + стили + `StartupUri="LoginWindow.xaml"`, `xmlns:sys` | собралось |
| 6 | 5 | 2 конвертера по шаблону | ConvertBack бросает исключение |
| 7 | 7 | `LoginWindow.*` | F5: окно входа открывается |
| 8 | 10 | `MainWindow.xaml` (Grid-макет) | |
| 9 | 12 | `MainWindow.xaml.cs` (данные через `App.Context`, заглушка, фильтр/сортировка, скидка) | F5: список, поиск, фильтр, сортировка, счётчик |
| 10 | 8 | Отладка + 4 комментария «что менять под билет» | admin/admin888 → главное окно |

Сначала всё до конца, потом F5. Первая ошибка в списке — настоящая.

---

## 2. Код (пиши так; комментарии читай вслух)

### 2.1 `App.config` — НЕ пишешь руками (кроме Data Source)

После шага 3 VS сам допишет в App.config секцию `<connectionStrings>` вида
`metadata=res://*/Models...csdl|ssdl|msl;provider=System.Data.SqlClient;provider connection string="Data Source=.;Initial Catalog=ExamDb;Integrated Security=True;..."`.
**Правило: начало строки (metadata…provider=…) не трогать — это модель. Менять только `Data Source`
внутри provider connection string на свой instance (`.` default, `.\ИМЯ` именованный).**
На защите это и есть «строка подключения — App.config, правлю только instance, модель не трогаю».
Секцию `<entityFramework>` (её допишет пакет) не трогать вообще.

### 2.2 `App.xaml.cs` — формула препода дословно (2 минуты)

```csharp
using System.Windows;
using Entities;                 // namespace сгенерированных классов; проверь в Product.cs

namespace ExamApp
{
    public partial class App : Application
    {
        // Преподаватель: один контекст на всё приложение, доступен из любого окна без передачи.
        // Имя контекста/namespace — свои (у него Entities.practicEntities), формула та же.
        public static Entities.practicEntities Context { get; } = new Entities.practicEntities();

        // Пользователь после входа (пункт 3). null = никто не вошёл.
        public static User CurrentUser = null;

        public App()
        {
            // Конвертеры доступны во всех окнах по ключу через StaticResource.
            Resources["NullImage"]     = new Converters.NullImageConverter();
            Resources["DiscountColor"] = new Converters.DiscountColorConverter();
        }
    }
}
```

Почему так (вопросы шага 2 защиты — выучить):
- «Что за .edmx / элемент данных ADO.NET?» → «Add → New Item → Data → ADO.NET Entity Data
  Model, сгенерировал из готовой БД (Database-First): таблицы Users/Products → классы User/Product
  + контекст practicEntities. Это и есть „подключил готовую базу"».
- «Зачем static Context, почему не `new` на каждый запрос?» → «Один контекст на всё приложение —
  как у препода: достаю из любого окна `App.Context`, не создаю на каждый запрос и не передаю
  в конструкторы. Для учебного проекта так и надо».
- «Почему не SqlCommand/строки SQL?» → «Пакет EntityFramework: запросы LINQ по объектам,
  параметры EF подставляет сам — инъекций нет, SQL-строк не пишем вообще».
- «CurrentUser зачем?» → «После входа кладу сюда пользователя (тип User — сущность Users).
  Любое окно читает `App.CurrentUser` — на главном показываю „Вошёл: … Login"».
- «Где строка подключения?» → «App.config, дописана мастером .edmx; правлю только Data Source —
  instance аудитории. Код не трогаю».
- «namespace Entities откуда?» → «Задан в мастере .edmx (папка Entities в проекте даёт тот же
  namespace). Проверь: открой Product.cs — namespace сверху».

НЕ делать (не спрашивают, но ловушка): `using (var ctx = new ...)` нигде — это нарушает его
формулу «через эту переменную Context работать». Все обращения — `App.Context.Users…`,
`App.Context.Products…`. Ни одного `new …Entities()` кроме App.xaml.cs.

### 2.3 Конвертеры — один шаблон, два файла (5 минут) — БЕЗ ИЗМЕНЕНИЙ от ADO-версии

Копируй из STUDY_GUIDE (раздел 2.4 предыдущей версии / ниже по файлу — конвертеры не зависят от
способа подключения: байты из EF приходят так же `byte[]`, NULL → так же null):

`Converters/NullImageConverter.cs`: `IValueConverter` → `value is byte[] bytes && bytes.Length>0`
→ BitmapImage (BeginInit / CacheOption=OnLoad / MemoryStream(bytes) / EndInit / Freeze) иначе
`Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Resources","Images","placeholder.png")`;
ConvertBack → `throw new NotSupportedException()`.

`Converters/DiscountColorConverter.cs`: `value is decimal d && d > 0` →
`Application.Current.TryFindResource("BrushDiscountRed") as Brush ?? Brushes.Red`, иначе
`BrushText`-ресурс. Красный — из ресурса (пункт 6), не Brushes.Red.

`[ValueConversion(...)]` — атрибут «что во что переводим» (для обоих: byte[]→ImageSource,
decimal→Brush). `using System.Windows.Media`, `using System.Windows.Data`, `using System.IO`.

Вопросы: «почему ConvertBack бросает исключение» (односторонний показ), «почему as byte[] /
почему &(byte[]) падает на NULL в БД» (DBNull), «почему Freeze/OnLoad» (потоки/закрытие окна),
«почему красный из ресурса» (балл пункта 6: один ключ на весь интерфейс).

### 2.4 `App.xaml` — стили и шрифты (пункт 6 — балл, показываешь ПЕРВЫМ)

Полностью как в предыдущей версии (8 ключей: BrushBg, BrushSurface, BrushText, BrushAccent,
BrushMuted, BrushDiscountRed; FontMain/FontSizeBase/FontHeading/FontSizeHeading/FontTitle/
FontSizeTitle; стили BtnPrimary, TbInput; `StartupUri="LoginWindow.xaml"`; `xmlns:sys` для
`sys:Double`). **Единственное место, где живут цвета/шрифты документа.** Всё остальное — только
`{StaticResource ...}`. Если значения документа ещё не вписаны — на защите вписать при нём
(«правка на месте» = плюс). Сверь: ни одного хардкод-цвета/шрифта в XAML и в коде.

### 2.5 `LoginWindow.*` (пункт 3) — вход через App.Context

XAML — как раньше: Grid 3 строки (заголовок / поля / кнопка + ошибка), TextBox `txtLogin`,
PasswordBox `txtPassword`, Button «Войти» `Click="Login_Click"`, TextBlock `txtError`
(Foreground — ресурс `BrushDiscountRed`). `WindowStartupLocation="CenterScreen"`.

Code-behind (вход теперь через `App.Context`, не через файл данных):

```csharp
using System.Windows;
using Entities;          // для типа User

namespace ExamApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow() => InitializeComponent();

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login    = txtLogin.Text.Trim();
            string password = txtPassword.Password;      // не dependency property → в коде

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            { txtError.Text = "Введите логин и пароль"; return; }

            // ВСЯ работа с БД — через App.Context (формула препода). LINQ сам параметризует.
            User found = App.Context.Users
                .FirstOrDefault(u => u.Login == login && u.Password == password);

            if (found != null)
            {
                App.CurrentUser = found;                 // пункт 3: «текущий пользователь»
                new MainWindow().Show();                 // СНАЧАЛА главное, ПОТОМ закрыть вход
                Close();
            }
            else
            {
                txtError.Text = "Неверный логин или пароль";
            }
        }
    }
}
```

Вопросы: «почему PasswordBox, а не TextBox» (в WPF у TextBox пароля нет; Password не dependency
property → биндинга нет → читаем .Password в коде), «почему Show потом Close» (сначала Close —
окно входа было последним, приложение завершится; OnLastWindowClose), «где проверка пароля»
(`App.Context.Users.FirstOrDefault(...)` — одна строка, параметры EF подставляет сам, инъекций
нет: `admin' --` станет просто значением, не кодом), «InitializeComponent?» (собирает окно из
XAML), «CurrentUser?» (статический — главное окно читает `App.CurrentUser.Login` в заголовке),
«тип User?» (сущность из Users, сгенерирована .edmx — открыть User.cs при нём).

### 2.6 `MainWindow.xaml` (пункт 4) — не меняется

Корневой Grid: RowDefinitions (Auto, *, Auto) × ColumnDefinitions (3*, 2*), дети по
Grid.Row/Column (комментарии-карта «что двигать под свой билет»), шапка с поиском TextBox
`txtSearch` (TextChanged=ApplyFilter), ComboBox `cmbCategory` (SelectionChanged), CheckBox
`chkDiscount` (Checked/Unchecked=ApplyFilter), ComboBox `cmbSort`/`cmbDir` (SelectionChanged),
ListView `listView` с GridView (колонки: Фото через `NullImage`-конвертер, Название, Категория,
Цена {}{0:N2} ₽, Скидка через `DiscountColor`-конвертер + StringFormat {}{0}%), карточка справа
(Image `cardPhoto`, TextBlock `cardName`/`cardPrice`/`cardDiscount` — цвет ставит if в коде,
`cardEmpty` «Выберите товар»), статус `txtStatus`. `Loaded="Window_Loaded"`.
`StringFormat={}{0:N2}` — ведущий `{}` «съедает» первую скобку (иначе парсер ругается).

### 2.7 `MainWindow.xaml.cs` — всё через App.Context (12 минут)

```csharp
using System.Collections.ObjectModel;   // ObservableCollection
using System.ComponentModel;            // SortDescription, ListSortDirection
using System.IO;
using System.Windows;
using System.Windows.Data;              // CollectionViewSource
using System.Windows.Media.Imaging;
using Entities;                         // Product — сущность из модели

namespace ExamApp
{
    public partial class MainWindow : Window
    {
        private ICollectionView _view;          // «взгляд» на список (фильтр/сортировка)

        public MainWindow() => InitializeComponent();

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // 1) ВСЕ данные — через App.Context (формула препода). Никаких других путей к БД нет.
            var products = new ObservableCollection<Product>(App.Context.Products.ToList());

            // 2) Взгляд на коллекцию, не копия: фильтруем/сортируем его, данные не теряем.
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
            _view.Refresh();      // пересчитать список и счётчик (забыть = пункт 7 «не работает»)
            UpdateStatus();

            // Демонстрация «через Context» и для сортировки LINQ тоже (покажи на защите, 1 строка):
            // var sorted = App.Context.Products.Where(...).OrderBy(...).ToList();
        }

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateCard();
        }

        // Заглушка «через if» (пункт 5, как просили) + скидка красным через if (пункт 8).
        private void UpdateCard()
        {
            var p = listView.SelectedItem as Product;      // null, если ничего не выбрано
            if (p == null) { cardName.Text = ""; cardPrice.Text = ""; cardDiscount.Text = "";
                cardPhoto.Source = null; cardEmpty.Visibility = Visibility.Visible; return; }
            cardEmpty.Visibility = Visibility.Collapsed;
            cardName.Text  = p.Name;
            cardPrice.Text = "Цена: " + p.Price.ToString("N2") + " ₽ (со скидкой: " +
                             (p.Price * (1 - p.DiscountPercent / 100m)).ToString("N2") + " ₽)";

            if (p.Photo == null || p.Photo.Length == 0)           // фото в БД нет → заглушка
                cardPhoto.Source = new BitmapImage(new Uri(Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "placeholder.png")));
            else
            { var img = new BitmapImage(); img.BeginInit();
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.StreamSource = new MemoryStream(p.Photo);      // байты из БД (EF отдал byte[])
                img.EndInit(); img.Freeze(); cardPhoto.Source = img; }

            if (p.DiscountPercent > 0)                            // скидка красным (пункт 8)
                cardDiscount.Foreground = (Brush)Application.Current.TryFindResource("BrushDiscountRed");
            else
                cardDiscount.Foreground = (Brush)Application.Current.TryFindResource("BrushText");
            cardDiscount.Text = "Скидка: " + p.DiscountPercent.ToString("0") + "%";
        }

        private void UpdateStatus() => txtStatus.Text = "Товаров: " + (_view?.Count ?? 0);
    }
}
```

Почему так (защита, пункты 4/5/7/8): «данные — через App.Context, другого пути к БД в проекте
нет» (это и есть пункт 3 препода — «вот через эту переменную Context с базой работать»);
фильтрую `_view.Filter`, а не удаляю из ObservableCollection — после снятия фильтра данные
вернулись (показал глазами); `Refresh()` после смены фильтра (вторая ошибка пункта 7);
`SortDescription("Price", …)` — имя точно как свойство `Product` (сгенерированное EF!), опечатка
молчит (рефлексия); `as Product` — когда ничего не выбрано SelectedItem null, приведение упало
бы на первом показе; `100m` — decimal для денег; `{}` в StringFormat — первая скобка литерал;
конвертер односторонний (ConvertBack бросает), в XAML список — конвертер, в карточке — if,
оба способа пункта 5/8; красный — ресурс `BrushDiscountRed` (балл пункта 6), не Brushes.Red;
EF отдал Photo как `byte[]`, NULL → null → тот же if, что с ADO (способ не важен для заглушки).

---

## 3. Три куска наизусть (3 раза вечером, 1 раз утром; полный текст — раздел 2)

**A. Конвертер** (шаблон на 2 файла): IValueConverter → Convert / ConvertBack (throw
NotSupportedException) → `value is byte[] bytes && bytes.Length > 0` → BitmapImage (BeginInit,
CacheOption=OnLoad, MemoryStream, EndInit, Freeze) иначе placeholder-путь; скидка: `value is
decimal d && d > 0 ? TryFindResource("BrushDiscountRed") : TryFindResource("BrushText")`.
Вслух: «переводит тип данных в тип представления, односторонний, красный — ключ ресурса».

**B. Формула препода (App.xaml.cs + вход)**: static Context дословно; CurrentUser = null;
вход: `User found = App.Context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);`
if found → `App.CurrentUser = found; new MainWindow().Show(); Close();`. Вслух: «один контекст на
всё приложение, из любого окна без передачи; LINQ параметризует сам — инъекций нет; после входа
кладу пользователя в CurrentUser».

**C. Фильтр без потери данных**: `_view = CollectionViewSource.GetDefaultView(products)`
→ ItemsSource = _view → SortDescriptions.Clear/Add(SortDescription(prop, dir)) →
_view.Filter = лямбда (поиск contains без регистра / категория «Все» / скидка>0) → _view.Refresh()
→ счётчик _view.Count. Вслух: «фильтрую взгляд, а не коллекцию — иначе данные стираются; Refresh
пересчитывает список и счётчик; имя свойства сверяю с Product.cs (сгенерирован EF)».

---

## 4. Баллы: что показать и что снимает балл (EF-версия)

| Пункт | Показать | Снимает балл |
|---|---|---|
| 2 БД | пакет EntityFramework в References; `practicEntities.edmx` в проекте; App.config: metadata-строка от мастера, правлю ТОЛЬКО Data Source; код: **ни одного `new …Entities()` вне App.xaml.cs** — вся БД через `App.Context` | пакет не подключён; «свой» SQL-слой вместо .edmx (не то, что он сказал); строка в коде; metadata сломана |
| 3 Вход | PasswordBox (не TextBox), `Password` в коде (не dependency property), проверка `App.Context.Users.FirstOrDefault`, `App.CurrentUser = found`, Show→Close, ошибка красным ресурсом | пароль в TextBox; вход не через App.Context; сначала Close() |
| 4 Макет | корневой Grid Row/Column Definitions + Grid.Row/Column у детей, комментарии-карта под свой билет | всё в StackPanel |
| 5 Заглушка | if в UpdateCard (`Photo == null || Length == 0` → placeholder) И конвертер NullImage в колонке Фото; NULL из БД → null (EF: byte[]) | фото «пусто» без заглушки |
| 6 Стили | 8 ключей App.xaml, ВЕСЬ интерфейс через StaticResource (включая красный скидки), документ рядом | хоть один хардкод `#…`/`Brushes.Red`/`Arial` = минус балл |
| 7 Фильтр/поиск/сортировка | ICollectionView (Filter/SortDescription/Refresh), поиск без регистра, категории из `App.Context.Products…Distinct()`, счётчик `_view.Count` | удаление из коллекции; забыт Refresh; имя свойства не сверено |
| 8 Скидка | конвертер в списке + if в карточке; цвет — ресурс BrushDiscountRed | Brushes.Red хардкодом |
| + | «через Context работать»: показать 3 места — Loaded (Products.ToList), категории (Distinct), вход (Users.FirstOrDefault); «User/Product сгенерил .edmx (открыть User.cs)» | «а где у тебя SQL?» — его нет, EF (плюс, не минус: так и надо по его способу) |

Фраза, закрывающая половину вопросов: «Цвета и шрифты — только 8 ключей App.xaml, в разметке и
коде их нет; вся работа с базой — через статический App.Context из его формулы (пакет EF +
элемент данных ADO.NET + App.xaml.cs), SQL-строк в проекте нет вообще; после входа пользователь
лежит в App.CurrentUser и главное окно его показывает».

---

## 5. Порядок сдачи — файл ЗАЩИТА.md (то же ядро, шаги: 1 стили, 2 база=пакет+ADO.NET элемент+
App.xaml.cs формула, 3 вход через App.Context, 4 главное окно через App.Context). Прогнать вслух 2 раза.

## 6. Вечер / утро

Вечер: прочитать этот файл (30 мин, не писать) → набрать проект руками по разделу 2 (90 мин,
сверяться только когда застрял) → 3 куска на листочке ×3 (30 мин).
Утро: куски ×1; таблица раздела 4 вслух по одному предложению; руками `sqlcmd -S . -i sql\01…`
(пальцы помнят); 4 строки: Show→Close / FirstOrDefault через Context / Refresh после фильтра /
`as Product`.
Экзамен: забыл строку → дальше, компилятор подскажет (первая ошибка настоящая), запас — шаг 10.

«Своё под билет» (4 места, 30 сек): 1) sql-скрипт (имена/поля таблиц, абзац 1–2 документа);
2) User.cs/Product.cs — НЕ переписывать, они сгенерированы .edmx (доп. свойства если очень надо —
отдельным partial-файлом, не трогая сгенерированный); 3) колонки GridView + поля карточки +
имена в ApplyFilter (свойства модели); 4) App.xaml.cs — имя контекста/namespace (свои) —
формула не меняется. Вход/стили/заглушка/скидка/сборка — не меняются.