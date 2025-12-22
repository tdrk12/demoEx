using Microsoft.Win32;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using System.Data.Entity;
using System.Windows.Media.Imaging;

namespace demoEx
{
    /// <summary>
    /// Логика взаимодействия для РедактТовар.xaml
    /// </summary>
    public partial class РедактТовар : Window
    {
        Товар товар1;
        private ObuvMagazEntities1 db;

        public РедактТовар(Товар товар, ObuvMagazEntities1 контекст)
        {
            InitializeComponent();
            товар1 = товар;
            db = контекст;

            ЗаполнитьПоля();
        }
        private void ЗаполнитьПоля()
        {
            CbKatTovar.ItemsSource = db.Категория.ToList();
            CbKatTovar.DisplayMemberPath = "КатегорияТовара";
            CbKatTovar.SelectedItem = CbKatTovar.Items
            .OfType<Категория>()
            .FirstOrDefault(k => k.НомерКатегории == товар1.КатегорияТовара);

            // Поля
            TbNameTovar.Text = товар1.НазваниеТовара ?? "";
            TbPriceTovar.Text = товар1.Цена?.ToString() ?? "";
            TbKolTovar.Text = товар1.КолвоНаСкладе?.ToString() ?? "";
            TbDiscountTovar.Text = товар1.ДействующаяСкидка?.ToString() ?? "";

            // Фото
            if (!string.IsNullOrEmpty(товар1.Фото))
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, товар1.Фото);
                ImgTovar.Source = LoadBitmapImage(fullPath);
            }

            _pathOldPhoto = товар1.Фото; 
        }

        private BitmapImage LoadBitmapImage(string fullPath)
        {
            try
            {
                if (!File.Exists(fullPath)) return null;

                var bitmap = new BitmapImage();
                using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad; // ← ключевая строка
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                    bitmap.Freeze();
                }
                return bitmap;
            }
            catch
            {
                return null;
            }
        }


        private string _pathNewPhoto;
        private string _pathOldPhoto;



        private void SelectTovar_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog()
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg;*.gif;*.bmp)|*.png;*.jpeg;*.jpg;*.gif;*.bmp"
            };
            if (OFD.ShowDialog() == true)
            {
                _pathNewPhoto = OFD.FileName;
                ImgTovar.Source = new BitmapImage(new Uri(_pathNewPhoto));
                _pathOldPhoto = товар1?.Фото;
            }
        }

        private string SavePhoto(string originalPath)
        {
            if (string.IsNullOrEmpty(_pathNewPhoto)) return null;
            try
            {
                string папкаФото = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                Directory.CreateDirectory(папкаФото);

                string расширение = Path.GetExtension(originalPath);
                string имяФайла = $"{товар1.Артикул}{расширение}";
                string путьНовый = Path.Combine(папкаФото, имяФайла);

                File.Copy(originalPath, путьНовый, overwrite: true);
                return $"Images/{имяФайла}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении фото: {ex.Message}");
                return null;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CbKatTovar.SelectedItem is Категория выбранная)
                {
                    товар1.НазваниеТовара = TbNameTovar.Text;
                    товар1.КатегорияТовара = выбранная.НомерКатегории;
                    товар1.Цена = int.Parse(TbPriceTovar.Text);
                    товар1.КолвоНаСкладе = int.Parse(TbKolTovar.Text);
                    товар1.ДействующаяСкидка = int.Parse(TbDiscountTovar.Text);

                    if (!string.IsNullOrEmpty(_pathNewPhoto))
                    {
                        string относительныйПуть = SavePhoto(_pathNewPhoto);
                        if (относительныйПуть != null)
                        {
                            if (!string.IsNullOrEmpty(_pathOldPhoto))
                            {
                                string путьСтарый = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _pathOldPhoto);
                                if (File.Exists(путьСтарый))
                                    File.Delete(путьСтарый);
                            }

                            товар1.Фото = относительныйПуть;
                        }
                    }
                    db.SaveChanges();

                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Выберите категорию!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\n{ex.StackTrace}", "Ошибка сохранения");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
