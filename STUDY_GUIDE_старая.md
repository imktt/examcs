# STUDY_GUIDE_старая — как вручную написать экзаменационный проект (ADO-вариант подключения)

Это версия, по которой готовились ДО перехода на способ препода (EF + статический Context).
Актуальная под экзамен версия (EF) — файл STUDY_GUIDE.md без суффикса. Здесь сохранено то,
что читалось: порядок написания, файлы, «три куска», баллы — с доступом к БД через файл
SqlServerData (SqlConnection/SqlCommand). Для сдачи по способу препода используй STUDY_GUIDE.md.

Способ подключения препода (3 пункта — выучить дословно, это шаг 2 защиты):
1. пакет EntityFramework (NuGet);
2. Add → New Item → Data → ADO.NET Entity Data Model → Generate from database → namespace Entities;
3. App.xaml.cs: `public static Entities.sofronovadEntities Context { get; } = new Entities.sofronovadEntities();`
   + `public static User CurrentUser = null;`, вся работа через App.Context.

Ниже — сохранённый текст (SqlServerData везде означает старый способ; в актуальной версии
вместо него App.Context.Users/Products по EF).

---

## 0. Главное правило: что VS создаёт за тебя, а что пишешь руками

Solution и проект руками не пишут: File → New → Project → WPF App (.NET Framework) → 4.8 → имя
ExamApp. VS сам: App.xaml (+cs), MainWindow.xaml (+cs), AssemblyInfo, весь csproj со ссылками.
Руками: App.config, папки Models/Data/Converters/Resources\Images, SqlServerData.cs (в старой
версии), Product.cs (в старой версии), 2 конвертера, окно LoginWindow (файл даёт Add → Window,
содержимое — ты), правки App.xaml / App.xaml.cs / MainWindow.*.

x:Class склеивает .xaml и .xaml.cs в один partial-класс. InitializeComponent() в конструкторе
обязателен (без него контролов нет → NullReferenceException на первом клике).

## 1. Карта проекта

App.config (строка подключения, правится только Data Source) · Models/Product.cs (свойства, не
поля — биндинг к полям не работает) · Data/SqlServerData.cs (единственное место с SQL:
using-цепочка, connection.Open() до ExecuteReader, параметры AddWithValue вместо склейки,
reader["Photo"] as byte[] — DBNull → null, ExecuteScalar для COUNT(*)) · Converters/* (заглушка,
скидка красным) · App.xaml (8 ключей цветов/шрифтов — балл, StartupUri LoginWindow) ·
App.xaml.cs (регистрация конвертеров в коде) · LoginWindow.* (вход) · MainWindow.* (Grid-макет,
карточка, фильтр/поиск/сортировка, скидка, счётчик).

## 2. Файлы и код (пиши так; комментарии читай вслух)

### 2.1 App.config
```xml
<add name="ExamDb" connectionString="Data Source=.;Initial Catalog=ExamDb;Integrated Security=True;Connect Timeout=15;" providerName="System.Data.SqlClient"/>
```
`Data Source=.` = default instance этой машины (MSSQLSERVER). В аудитории — свой instance.
`Integrated Security=True` — Windows-вход; если логин/пароль SQL: `User ID=...;Password=...;`.

### 2.2 Models/Product.cs — свойства { get; set; } (не поля!), byte[] Photo (NULL→null→заглушка),
decimal для денег (Price, DiscountPercent).

### 2.3 Data/SqlServerData.cs — единственное место с SQL
GetConnection() (ConfigurationManager.ConnectionStrings["ExamDb"]) · GetProducts() (SELECT Id,
Name, Category, Price, DiscountPercent, Photo FROM dbo.Products ORDER BY Name; using-цепочка;
Open(); reader["Photo"] as byte[]) · GetCategories() (SELECT DISTINCT Category) · CheckUser()
(SELECT COUNT(*) FROM dbo.Users WHERE Login=@login AND Password=@password; AddWithValue;
ExecuteScalar > 0). Reference System.Configuration добавить.

«Три защиты»: using закрывает соединение даже при исключении; параметры не дают инъекцию
(`admin' --` становится значением, не кодом); as byte[] не падает на DBNull (приведение (byte[])
бросает InvalidCastException).

### 2.4 Конвертеры — один шаблон, два файла (5 минут)
NullImageConverter: value is byte[] bytes && bytes.Length>0 → BitmapImage (BeginInit,
CacheOption=OnLoad, MemoryStream, EndInit, Freeze), иначе placeholder-путь; ConvertBack → throw
NotSupportedException. DiscountColorConverter: value is decimal d && d>0 →
TryFindResource("BrushDiscountRed") as Brush ?? Brushes.Red, иначе BrushText-ресурс. Красный —
из ресурса (балл пункта 6), не Brushes.Red. [ValueConversion(...)] — что во что переводим.

### 2.5 App.xaml — 8 ключей (6 кистей + шрифты/размеры), стили BtnPrimary/TbInput,
StartupUri="LoginWindow.xaml", xmlns:sys для sys:Double. Единственное место цветов/шрифтов;
весь интерфейс — {StaticResource ...}; нигде хардкода.

### 2.6 App.xaml.cs — регистрация конвертеров: Resources["NullImage"]/["DiscountColor"] =
new ...Converter(); (одна строка на конвертер; доступен во всех окнах через StaticResource).

### 2.7 LoginWindow.* — вход (в актуальной версии — App.Context.Users.FirstOrDefault + App.
CurrentUser; в этой старой — new SqlServerData().CheckUser, порядок Show → Close).

### 2.8 MainWindow.xaml — Grid-макет: RowDefinitions (Auto,*,Auto)×ColumnDefinitions (3*,2*),
дети Grid.Row/Column, комментарии-карта под свой билет (пункт 4). Шапка: поиск TextBox
(TextChanged=ApplyFilter), cmbCategory (SelectionChanged), chkDiscount (Checked/Unchecked),
cmbSort/cmbDir (SelectionChanged). ListView GridView: Фото (NullImage-конвертер), Название,
Категория, Цена {}{0:N2} ₽, Скидка {}{0}% (DiscountColor-конвертер). Карточка: cardPhoto,
cardName/cardPrice/cardDiscount (цвет ставит if в коде через ресурс), cardEmpty. Статус txtStatus.
Loaded="Window_Loaded". StringFormat {}{0:N2} — ведущий {} съедает первую скобку.

### 2.9 MainWindow.xaml.cs (в актуальной версии — данные App.Context.Products.ToList() и т.д.)
_view = CollectionViewSource.GetDefaultView(products); listView.ItemsSource = _view; категории —
из БД + «Все»; ApplyFilter: SortDescriptions.Clear/Add(SortDescription(prop, dir)); _view.Filter =
лямбда (поиск Name.ToLowerInvariant().Contains, категория «Все», onlyDisc && DiscountPercent<=0);
_view.Refresh(); счётчик _view.Count. UpdateCard: as Product (null → «Выберите товар»); заглушка
if (Photo==null||Length==0) → placeholder else BitmapImage из MemoryStream(byte[]); скидка if
(DiscountPercent>0) → TryFindResource("BrushDiscountRed") else BrushText; цена со скидкой
Price*(1-DiscountPercent/100m); Visibility Visible/Collapsed руками.

Почему: фильтрую взгляд, не коллекцию (удаление стирает данные); Refresh пересчитывает список
и счётчик (вторая ошибка п.7); имя свойства в SortDescription точно как Product.cs (опечатка
молчит — рефлексия); as Product (SelectedItem null — приведение упало бы на первом показе);
100m decimal; конвертер односторонний; красный — ресурс (балл); EF/ADO отдал Photo как byte[],
NULL→null → тот же if.

## 3. Три куска наизусть (3 раза вечером, 1 утром)
A. Конвертер (шаблон на 2 файла). B. SQL без дыр (using→Open→параметры→as byte[]→ExecuteScalar)
— заменено на форму препода: App.xaml.cs Context + вход App.Context.Users.FirstOrDefault. C.
Фильтр (GetDefaultView → ItemsSource=_view → SortDescriptions → Filter → Refresh → Count).

## 4. Баллы (актуальная формулировка — STUDY_GUIDE.md §4; здесь суть)
2: пакет EF, .edmx из БД, App.config только Data Source, ни одного new …Entities вне App.xaml.cs,
ни одной SqlCommand-строки. 3: PasswordBox/Password в коде, вход через App.Context.Users,
App.CurrentUser, Show→Close. 4: корневой Grid + карта. 5: if в UpdateCard + NullImage-конвертер,
NULL→null. 6: 8 ключей, весь интерфейс StaticResource, красный — ресурс (хардкод = минус балл).
7: ICollectionView (Filter/SortDescription/Refresh), поиск без регистра, категории из
App.Context.Products.Distinct, счётчик _view.Count. 8: конвертер в списке + if в карточке,
цвет из ресурса, двумя способами.

## 5. Порядок сдачи — ЗАЩИТА.md (стили → база(3 пункта) → авторизация → главное окно).

## 6. Вечер/утро: прочитать (30 мин) → набрать руками по §2 (90 мин) → три куска на листочке ×3
(30 мин); утром куски ×1, таблица §4 вслух, sqlcmd руками, 4 строки: Show→Close / FirstOrDefault
через Context / Refresh после фильтра / as Product. Экзамен: забыл строку → дальше, первая
ошибка настоящая, запас — шаг 10.

Своё под билет (4 места): sql-скрипт (имена/поля); сущности не переписывать (сгенерированы
.edmx, доп. свойство — отдельным partial); колонки GridView/поля карточки/имена в ApplyFilter;
App.xaml.cs имя контекста/namespace (свои) — формула не меняется. Вход/стили/заглушка/скидка/
сборка не меняются.

---
Сохранено намеренно: это текст подготовки до смены способа подключения. Актуальный код — STUDY_GUIDE.md.