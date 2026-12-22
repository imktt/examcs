using System.Windows;
using Converters;
using Entities; // namespace сгенерированной .edmx-модели (BuildStub.cs даёт его же до генерации)

namespace ExamApp
{
    public partial class App : Application
    {
        // ============================================================
        //  ФОРМУЛА ПРЕПОДА (дословно, своё имя контекста/namespace — как сгенерит мастер .edmx;
        //  у него Entities.practicEntities, здесь — Entities.sofronovadEntities).
        //  Активна сразу: до генерации её удовлетворяет заглушка Entities\BuildStub.cs
        //  (тот же класс/namespace), ПОСЛЕ генерации .edmx — сгенерированный контекст.
        //  Единственное действие на экзамене после шага «элемент ADO.NET»: удалить BuildStub.cs.
        // ============================================================
        public static Entities.sofronovadEntities Context { get; } = new Entities.sofronovadEntities();

        // Текущий пользователь после входа (пункт 3). null = никто не вошёл.
        public static User CurrentUser = null;

        public App()
        {
            InitializeComponent();   // без этого App.xaml (ресурсы + StartupUri) не применится
            // Конвертеры доступны во всех окнах по ключу через StaticResource.
            Resources["NullImage"]     = new Converters.NullImageConverter();
            Resources["DiscountColor"] = new Converters.DiscountColorConverter();
        }
    }
}