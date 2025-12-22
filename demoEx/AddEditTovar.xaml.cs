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
    /// <summary>
    /// Логика взаимодействия для AddEditTovar.xaml
    /// </summary>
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
            if (context.Артикул == null)
                context.Артикул = (new Random().Next(0, 100000)).ToString();
            if (context.Фото == null)
                context.Фото = "\\Images\\picture.png";


            db.Товар.AddOrUpdate(context);
            db.SaveChanges();
            _главноеОкно.ShowList();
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
