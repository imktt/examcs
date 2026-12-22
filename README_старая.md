# ExamApp — экзаменационный проект C# (WPF .NET Framework 4.8 + SQL Server)

Сдача в порядке препода: **стили → база → авторизация → главное окно**. Подключение к БД —
ровно как он сказал: пакет **EntityFramework** (NuGet), элемент данных **ADO.NET**
(Add → New Item → Data → ADO.NET Entity Data Model, Database-First), в `App.xaml.cs` статический
контекст и работа только через него (`public static Entities.sofronovadEntities Context { get; }`).

## Что внутри (структура)

```
ExamApp/
├── README.md                 — этот файл (развернуть и сдать по шагам)
├── STUDY_GUIDE.md            — ВЕСЬ код руками по файлам: порядок написания, 3 куска наизусть, баллы
├── ЗАЩИТА.md                 — сценарий сдачи в порядке препода (что открыть/сказать/вопросы/ремонты)
├── sql/01_create_database.sql — развёртывание БД (нужно ДО элемента ADO.NET: мастер выбирает из готовой БД)
├── scripts/setup_images.ps1  — генерация placeholder.png (заглушка «нет фото»)
└── ExamApp/                  — проект WPF (создать руками по STUDY_GUIDE §2; VS даёт каркас)
    ├── App.config             → строка подключения: правится ТОЛЬКО Data Source (instance)
    ├── App.xaml               → 8 ключей цветов/шрифтов документа + стили (пункт 6, балл)
    ├── App.xaml.cs            → статический Context + CurrentUser + регистрация конвертеров
    ├── LoginWindow.*          → страница 1: логин+пароль+«Войти», вход через App.Context.Users
    ├── MainWindow.*           → страница 2: Grid-макет, карточка, заглушка (if+конвертер), фильтр/поиск/сортировка, скидка
    ├── Converters/*           → NullImageConverter, DiscountColorConverter
    └── Resources/Images/placeholder.png → заглушка (генерится скриптом, пакуется рядом с exe)
```

## Шаг 0. Развернуть готовую БД (нужно и для .edmx, и для показа)

```
sqlcmd -S . -i sql\01_create_database.sql
sqlcmd -S . -d ExamDb -Q "SELECT COUNT(*) FROM dbo.Products"     → 5
```

`-S .` — default instance этой машины (служба Windows `MSSQLSERVER`). На этой машине именно он,
поэтому `.\SQLEXPRESS` не отвечал. В аудитории: `-S` + своё имя instance (служба `MSSQL$ИМЯ` →
`.\ИМЯ`, `MSSQLSERVER` → `.`). Скрипт создаёт ExamDb: Users (admin/admin888, user/123),
Products (5 товаров, у всех Photo NULL — случай заглушки), индекс по Name.

## Шаг 1. Проект (VS даёт, руками не пишется)

File → New → Project → **WPF App (.NET Framework) 4.8** → ExamApp. VS сам: App.xaml (+cs),
MainWindow.xaml (+cs), AssemblyInfo, csproj со ссылками. Не трогать.

## Шаг 2. База — ровно 3 пункта препода (именно это показывают на шаге 2 защиты)

**1) Пакет:** References → Manage NuGet Packages → `EntityFramework` → Install (EF 6.x для 4.8).
   Появятся EntityFramework + EntityFramework.SqlServer; App.config допишется секцией
   `<entityFramework>` — не трогать.

**2) Элемент данных ADO.NET:** правый клик проект → Add → New Item → вкладка **Data** →
   **ADO.NET Entity Data Model** → имя `sofronovadEntities.edmx` → **Generate from database** →
   New Connection: Data Source = свой instance (`.` = default), база `ExamDb` → таблицы
   **Users, Products** → namespace модели **Entities** → Finish. Сгенерится: .edmx (диаграмма),
   `sofronovadEntities.Context.cs` (контекст : DbContext), `Entities/User.cs`, `Product.cs`
   (не переписывать!), и в App.config допишется строка `metadata=res://*/...` с provider
   connection string. **Строку не трогать, кроме `Data Source` внутри provider connection string**
   — там меняется instance аудитории (это и есть «подключить к проекту»: правка одного файла).

**3) App.xaml.cs — код препода дословно** (имя контекста/namespace — свои, как сгенерил мастер):

```csharp
public partial class App : Application
{
    public static Entities.sofronovadEntities Context { get; } = new Entities.sofronovadEntities();
    public static User CurrentUser = null;

    public App()
    {
        Resources["NullImage"]     = new Converters.NullImageConverter();
        Resources["DiscountColor"] = new Converters.DiscountColorConverter();
    }
}
```

Проверка «работаем через Context»: в проекте нет ни одного `new …Entities()` вне App.xaml.cs
и ни одной строки SQL/SqlCommand (при нём: поиск по проекту «SqlCommand» → 0 совпадений).
На экзамене после генерации .edmx удалить `Entities\BuildStub.cs` (заглушка для сборки сейчас,
до пакета EF) — и App.xaml.cs править не надо.

## Шаг 3. Стили (показываешь первым, балл за пункт 6) — не меняется

App.xaml: 8 ключей (6 кистей: BrushBg/BrushSurface/BrushText/BrushAccent/BrushMuted/
BrushDiscountRed + шрифты/размеры) + стили BtnPrimary/TbInput + `StartupUri="LoginWindow.xaml"` +
`xmlns:sys`. ВСЁ остальное — только `{StaticResource ...}`. Нигде `#…`, `Brushes.Red`, `Arial`.
Красный скидки — ресурс, не Brushes.Red. Значения документа вписать (при нём — из документа,
это «правка на месте» = плюс).

## Шаг 4. Авторизация (пункт 3)

LoginWindow: TextBox txtLogin, PasswordBox txtPassword (не TextBox — в WPF у TextBox пароля нет;
Password не dependency property → читаем `.Password` в коде), Button «Войти» `Click`,
TextBlock ошибки (красный — ресурс). Вход — одна строка с БД:
`User found = App.Context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);`
→ `App.CurrentUser = found; new MainWindow().Show(); Close();` (Show ПОТОМ Close — иначе
приложение завершится: окно входа было последним). Пустые поля → сообщение. EF параметры
подставляет сам — инъекций нет, SQL-строк нет.

## Шаг 5. Главное окно (пункты 4,5,7,8) — всё через App.Context

- Макет: корневой Grid (Auto,*,Auto)×(3*,2*), Grid.Row/Column у детей, комментарии-карта
  «что двигать под свой билет» (пункт 4).
- Данные в Loaded: `new ObservableCollection<Product>(App.Context.Products.ToList())` →
  `CollectionViewSource.GetDefaultView` → ItemsSource = взгляд (фильтруем взгляд, не коллекцию);
  категории фильтра — `App.Context.Products.Select(p=>p.Category).Distinct().OrderBy(…)` + «Все»;
  заголовок: `App.CurrentUser?.Login` (пункт 3 — текущий пользователь виден).
- Заглушка двумя способами (5): `if (Photo == null || Length == 0) → placeholder.png` в
  UpdateCard; конвертер NullImage в колонке «Фото» (байты → BitmapImage из MemoryStream, нет →
  placeholder). NULL из БД → null (EF: byte[]).
- Поиск: txtSearch TextChanged → ApplyFilter; Name.ToLowerInvariant().Contains.
- Фильтр: cmbCategory + chkDiscount «только со скидкой» → _view.Filter; снять → вернулись все.
- Сортировка: cmbSort/cmbDir → SortDescriptions.Clear/Add(SortDescription("Имя из Product.cs", dir));
  имя точно (опечатка молчит — рефлексия), using System.ComponentModel.
- Скидка красным (8): конвертер в колонке + if в карточке через TryFindResource("BrushDiscountRed").
- Счётчик: «Товаров: » + _view.Count после Refresh() (забыл Refresh — пункт 7 «не работает»).

Полный код всех файлов — STUDY_GUIDE.md §2; порядок показа, фразы, вопросы и ремонты — ЗАЩИТА.md.

## Собрать и запустить

VS: открыть ExamApp.sln → Ctrl+Shift+B → F5 (окно входа → admin/admin888 → главное окно).
Командой (MSBuild есть на машине):
`"C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" ExamApp.sln /p:Configuration=Debug`

Проверка перед сдачей: собралось без ошибок (первая ошибка настоящая); F5 на окне входа;
терминал `SELECT COUNT(*)` → 5; References: EntityFramework; в проекте sofronovadEntities.edmx
и Entities/*.cs; App.xaml.cs — формула + при нём открыть 3 места `App.Context`; placeholder.png
в bin\Debug\Resources\Images\.

## Своё под билет (4 места, 30 сек на защите)
1) sql-скрипт — имена/поля (абзац 1–2 документа); 2) сущности НЕ переписывать (сгенерированы
.edmx; доп. свойство — отдельным partial-файлом); 3) колонки GridView + поля карточки + имена
свойств в ApplyFilter (свойства модели); 4) App.config — Data Source своей БД/instance;
App.xaml — 8 значений цветов/шрифтов из документа (балл).
Вход, стили, заглушка, конвертер скидки, сборка — не меняются.

## Чек-лист по абзацам билета
- [x] 1. Предметная область — демо «Товары», переложить = 4 места
- [x] 2. База готова → развернуть sqlcmd + подключить: пакет EF (1), элемент ADO.NET .edmx из БД (2),
      App.xaml.cs статический Context, правка только Data Source (3). Вся работа — через App.Context
- [x] 3. Вход: логин/пароль/кнопка, PasswordBox, App.Context.Users.FirstOrDefault, App.CurrentUser, Show→Close
- [x] 4. Макет через Grid (строки/колонки + Grid.Row/Column, карта под свой билет)
- [x] 5. Заглушка двумя способами (if в UpdateCard + NullImageConverter; NULL → null → placeholder)
- [x] 6. Цвета/шрифты документа — 8 ключей App.xaml, везде StaticResource, красный — ресурс (балл)
- [x] 7. Фильтр/поиск/сортировка — ICollectionView (Filter/SortDescription/Refresh), счётчик _view.Count
- [x] 8. Скидка красным — конвертер (список) + if (карточка), цвет из ресурса, двумя способами
- [x] Итого: 2 страницы (LoginWindow → MainWindow), работа с готовой БД через App.Context

---
СТАРЫЕ ВЕРСИИ (то, по чему готовился до перехода на способ препода): развёртывание/шаги —
README_старая.md; полный учебник «написать руками» (ADO-вариант покдключения, раздел про
SqlServerData теперь заменён на App.Context) — STUDY_GUIDE_старая.md; сценарий защиты «порядок
препода» с шагом 2 в старой формулировке — ЗАЩИТА_старая.md. Актуальная под экзамен (EF) —
файлы без суффикса.