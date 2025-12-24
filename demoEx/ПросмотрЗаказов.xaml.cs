using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace demoEx
{
    /// <summary>
    /// Логика взаимодействия для ПросмотрЗаказов.xaml
    /// </summary>
    public partial class ПросмотрЗаказов : Window
    {
        ObuvMagazEntities1 db = new ObuvMagazEntities1();
        private int _роль;
        public ПросмотрЗаказов(int роль)
        {
            InitializeComponent();
            _роль = роль;
            if (роль == 1)
            {
                SpAddDel.Visibility = Visibility.Visible;
            }
            else
            {
                SpAddDel.Visibility = Visibility.Collapsed;
            }
            ListZakaz.ItemsSource = db.ТоварЗаказ.ToList();

        }
        private void ListZakaz_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_роль == 1 && ListZakaz.SelectedItem is ТоварЗаказ товарЗаказ)
            {
                var страница = new AddEditZakaz(товарЗаказ, this);
                ShowEditor(страница);
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ListZakaz.ItemsSource = null;
            ListZakaz.ItemsSource = db.ТоварЗаказ.ToList();
        }

        private void Выход_Click(object sender, RoutedEventArgs e)
        {
            var авторизация = new Авторизация();
            авторизация.Show();
            Close();
        }

        private void AddZakaz_Click(object sender, RoutedEventArgs e)
        {
            var страница = new AddEditZakaz(this);
            ShowEditor(страница);
        }

        private void DeleteZakaz_Click(object sender, RoutedEventArgs e)
        {
            if (_роль == 1 && ListZakaz.SelectedItem is ТоварЗаказ товарЗаказ)
            {
                var result = MessageBox.Show(
                    $"Удалить заказ с артикулом {товарЗаказ.АртикулЗаказа}?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var товарЗаказИзБД = db.ТоварЗаказ.FirstOrDefault(t => t.АртикулЗаказа == товарЗаказ.АртикулЗаказа && t.НомерЗаказа == товарЗаказ.НомерЗаказа);
                        if (товарЗаказИзБД != null)
                        {
                            db.ТоварЗаказ.Remove(товарЗаказИзБД);
                            db.SaveChanges();
                        }

                        ShowList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите заказ для удаления.");
            }
        }

        public void ShowList()
        {
            ListZakaz.ItemsSource = db.ТоварЗаказ.ToList();
            ListZakaz.Visibility = Visibility.Visible;
            SpAddDel.Visibility = (_роль == 1) ? Visibility.Visible : Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Collapsed;
        }
        private void ShowEditor(Page page)
        {
            ListZakaz.Visibility = Visibility.Collapsed;
            SpAddDel.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(page);
        }

        private void GoToTovar_Click(object sender, RoutedEventArgs e)
        {
            var просмотрТоваров = new ПросмотрТоваров(_роль,"");
            просмотрТоваров.Show();
            this.Close();
        }
    }
}
