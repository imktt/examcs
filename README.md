# Каркас экзаменационного проекта (собирается СЕЙЧАС, без пакета EF и без .edmx)

Проект: WPF App (.NET Framework 4.8), страницы: LoginWindow (вход) → MainWindow (главное окно).
Формула препода в `App.xaml.cs` уже активна:

```csharp
public static Entities.sofronovadEntities Context { get; } = new Entities.sofronovadEntities();
public static User CurrentUser = null;
```

Пока пакета EF нет, её удовлетворяет заглушка `Entities\BuildStub.cs` (тот же namespace `Entities`,
тот же класс `sofronovadEntities`, те же `User`/`Product`, но простыми коллекциями — компилируется
без EntityFramework). **На экзамене, после шага «добавить элемент ADO.NET», она станет лишней —
удалить файл `Entities\BuildStub.cs` и пересобрать.** Править `App.xaml.cs` не нужно.

## Экзамен — что осталось сделать (ровно 3 пункта препода + правка строки)

1. `Install-Package EntityFramework` (References → Manage NuGet Packages → EntityFramework)
2. Add → New Item → вкладка **Data** → **ADO.NET Entity Data Model** → имя `sofronovadEntities.edmx`
   → Generate from database → свой instance (точка default = `.`), БД ExamDb → таблицы Users, Products
   → namespace модели `Entities` → Finish.
   *(скрипт развёртывания БД: `sqlcmd -S . -i sql\01_create_database.sql`; на этой машине БД уже есть — 2 Users, 5 Products)*
3. Файл `Entities\BuildStub.cs` **удалить** (правая кнопка → Delete). Всё. App.xaml.cs, окна, конвертеры
   уже на месте и работают через `App.Context` / `App.CurrentUser`.
4. Если в аудитории instance другой — App.config: в provider connection string правится ТОЛЬКО `Data Source`
   (мастер .edmx перепишет строку сам при генерации; потом поправить в той же строке).

## Файлы

- `App.xaml` — 8 ключей цветов/шрифтов документа + стили (пункт 6, балл), `StartupUri="LoginWindow.xaml"`
- `App.xaml.cs` — формула препода (Context + CurrentUser), регистрация конвертеров в ресурсах
- `App.config` — шаблон строки подключения (правится только Data Source)
- `LoginWindow.*` — логин/пароль/«Войти», проверка `App.Context.Users.FirstOrDefault`, Show → Close
- `MainWindow.*` — Grid-макет (строки/колонки + карта под свой билет), карточка,
  заглушка фото (if + NullImageConverter), поиск/фильтр/сортировка (ICollectionView), скидка красным
  (DiscountColorConverter + if), счётчик `_view.Count`
- `Converters\*` — NullImageConverter (нет фото в БД → placeholder), DiscountColorConverter (скидка > 0 → красный ресурс)
- `Entities\BuildStub.cs` — ЗАГУШКА ДЛЯ СБОРКИ (удалить после генерации .edmx, см. выше)
- `Resources\Images\placeholder.png` — NO PHOTO (сгенерён; также пакуется рядом с exe)
- `sql\01_create_database.sql` — развёртывание БД (sqlcmd -S . -i sql\...)
- `scripts\setup_images.ps1` — перегенерация placeholder (уже сгенерён)
- `STUDY_GUIDE.md` / `ЗАЩИТА.md` — как писать руками и как сдавать (порядок препода: стили → база → вход → главное окно)

## Собрать

```
"C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" ExamApp.sln /p:Configuration=Debug
bin\Debug\ExamApp.exe
```

Проверка после сборки: вход `admin / admin888` → главное окно «вошёл: admin»;
список 5 товаров; «кофе» → 1; «Продукты» → 2; снять фильтр → 5; Цена ↓ → 8990…64.5;
у товаров «NO PHOTO»; 15% красный, 0% чёрный; счётчик 5→1.

## Под свой билет (после того, как всё заработало)

1. `sql\01_create_database.sql` — имена/поля таблиц под абзац 1–2 документа.
2. Не переписывать сущности (сгенерированы .edmx); доп. свойство — отдельным partial-файлом, не трогая сгенерированный.
3. `MainWindow.xaml` — колонки GridView/поля карточки/имена в ApplyFilter (имена свойств модели).
4. App.config — Data Source своей БД/instance; App.xaml — 8 значений цветов/шрифтов из документа (балл).
Всё остальное не меняется.