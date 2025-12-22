using Microsoft.Win32;
using System;
using System.Data.Entity.Migrations;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
namespace demoEx
{
    public partial class AddEditTovar : Page
    {
        Товар context = new Товар();
        ObuvMagazEntities1 db = new ObuvMagazEntities1();
        private ПросмотрТоваров _главноеОкно;

        public AddEditTovar(ПросмотрТоваров главное)
        {
            InitializeComponent();
            _главноеОкно = главное;
            DataContext = context;
        }

        public AddEditTovar(Товар tovar, ПросмотрТоваров главное)
        {
            InitializeComponent();
            _главноеОкно = главное;
            if (tovar != null)
            {
                context = db.Товар.
                    Where(w => w.Артикул == tovar.Артикул).
                    ToList().
                    LastOrDefault();
            }

            DataContext = context;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(context.НазваниеТовара))
            {
                MessageBox.Show("Введите название товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (context.Категория == null)
            {
                MessageBox.Show("Выберите категорию.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (context.Производитель1 == null)
            {
                MessageBox.Show("Выберите производителя.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (context.Поставщик1 == null)
            {
                MessageBox.Show("Выберите поставщика.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (context.ЕдИзм1 == null)
            {
                MessageBox.Show("Выберите единицу измерения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TbPriceTovar.Text, out int цена) || цена < 0)
            {
                MessageBox.Show("Цена должна быть целым неотрицательным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TbKolTovar.Text, out int колво) || колво < 0)
            {
                MessageBox.Show("Количество должно быть целым неотрицательным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TbDiscountTovar.Text, out int скидка) || скидка < 0 || скидка > 100)
            {
                MessageBox.Show("Скидка должна быть целым числом от 0 до 100.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            context.Цена = цена;
            context.КолвоНаСкладе = колво;
            context.ДействующаяСкидка = скидка;

            context.КатегорияТовара = context.Категория.НомерКатегории;
            context.Производитель = context.Производитель1.НомерПроизводитель;
            context.Поставщик = context.Поставщик1.НомерПоставщик;
            context.ЕдИзм = context.ЕдИзм1.НомерЕдИзм;

            if (string.IsNullOrEmpty(context.Артикул))
            {
                context.Артикул = Guid.NewGuid().ToString("N").Substring(0, 10);
            }

            if (string.IsNullOrEmpty(context.Фото))
            {
                context.Фото = "Images/picture.png";
            }

            try
            {
                db.Товар.Add(context);
                db.SaveChanges();
                MessageBox.Show("Товар сохранён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                _главноеОкно.ShowList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void SelectTovar_Loaded(object sender, RoutedEventArgs e)
        {
            CbKatTovar.ItemsSource = db.Категория.ToList();
            CbProizTovar.ItemsSource = db.Производитель.ToList();
            CbPostavTovar.ItemsSource = db.Поставщик.ToList();
            CbEDTovar.ItemsSource = db.ЕдИзм.ToList();
        }

        private void SelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.Filter = "Изображения|*.jpg;*.png;*.jpeg";
            if (OFD.ShowDialog() == true)
            {
                string imageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                Directory.CreateDirectory(imageDir);

                string fileName = Path.GetFileName(OFD.FileName);
                string destPath = Path.Combine(imageDir, fileName);

                File.Copy(OFD.FileName, destPath, true);
                context.Фото = $"Images/{fileName}";
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            _главноеОкно.ShowList();
        }
    }
}
