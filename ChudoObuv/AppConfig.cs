using System.Drawing;

namespace ChudoObuv
{
    public static class AppConfig
    {
        public static string ConnectionString { get; set; } =
            @"Server=mssql;Database=ispp4106;User ID=ispp4106;Password=4106;TrustServerCertificate=True;";

        public static readonly Color MainBackground = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color SecondaryBackground = ColorTranslator.FromHtml("#D2F6E7");
        public static readonly Color AccentColor = ColorTranslator.FromHtml("#70B2AF");
        public static readonly Color LowStockColor = ColorTranslator.FromHtml("#FF8080");

        public static readonly Font MainFont = new Font("Calibri", 11F, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Calibri", 11F, FontStyle.Bold);
        public static readonly Font HeaderFont = new Font("Calibri", 14F, FontStyle.Bold);

        private static readonly Dictionary<string, Image> ImageCache = new Dictionary<string, Image>();

        public static string ResourcesPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");

        public static Icon? GetAppIcon()
        {
            string iconPath = Path.Combine(ResourcesPath, "Чудо Обувь.ico");
            if (File.Exists(iconPath))
            {
                return new Icon(iconPath);
            }

            return null;
        }

        public static Image? LoadImageOrPlaceholder(string? fileName)
        {
            string imagePath = string.IsNullOrWhiteSpace(fileName)
                ? string.Empty
                : Path.Combine(ResourcesPath, fileName);

            if (!File.Exists(imagePath))
            {
                imagePath = Path.Combine(ResourcesPath, "picture.png");
            }

            if (!File.Exists(imagePath))
            {
                return null;
            }

            // Кэшируем загруженные изображения, чтобы не создавать утечки GDI+ при живом поиске
            if (ImageCache.TryGetValue(imagePath, out Image? cached))
            {
                return cached;
            }

            using var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
            Image loaded = Image.FromStream(stream);
            ImageCache[imagePath] = loaded;
            return loaded;
        }
    }
}
