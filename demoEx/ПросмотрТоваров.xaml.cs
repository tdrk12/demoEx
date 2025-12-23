using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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
    /// Логика взаимодействия для ПросмотрТоваров.xaml
    /// </summary>
    public partial class ПросмотрТоваров : Window
    {
        ObuvMagazEntities1 db = new ObuvMagazEntities1();
        List<Товар> list;
        public ПросмотрТоваров()
        {
            InitializeComponent();

            CbSort.Items.Add("Без сортировки");
            CbSort.Items.Add("по возрастанию");
            CbSort.Items.Add("по убыванию");

            CbFilter.ItemsSource = new[] { "Все поставщики" }.Concat(db.Поставщик.Select(s => s.Поставщик1)).ToList();

            list = db.Товар.ToList();

            ListTovar.ItemsSource = db.Товар.ToList();
        }

        void SearchTovar()
        {
            if (list != null)
            {
                var result = list;
                if (!string.IsNullOrEmpty(TbSearchTovar.Text))
                {
                    result = result.Where(w => (w.НазваниеТовара != null && w.НазваниеТовара.ToLower().Contains(TbSearchTovar.Text.ToLower()))
                        || w.ОписаниеТовара != null && w.ОписаниеТовара.ToLower().Contains(TbSearchTovar.Text.ToLower())).ToList();
                }


                if (CbFilter.SelectedIndex != 0)
                {
                    result = result.Where(w => w.Поставщик1.Поставщик1.StartsWith(CbFilter.Text)).ToList();
                }

                if (CbSort.SelectedIndex == 1)
                {
                    result = result.OrderBy(o => o.КолвоНаСкладе).ToList();
                }

                if (CbSort.SelectedIndex == 2)
                {
                    result = result.OrderByDescending(o => o.КолвоНаСкладе).ToList();
                }

                ListTovar.ItemsSource = result;
            }
        }


        private void TbSearchTovar_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchTovar();
        }

        private void CbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SearchTovar();
        }

        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SearchTovar();
        }
        private void Выход_Click(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void CbSort_DropDownClosed(object sender, EventArgs e)
        {
            SearchTovar();
        }

        private void CbFilter_DropDownClosed(object sender, EventArgs e)
        {
            SearchTovar();
        }

        private void AddTovar_Click(object sender, RoutedEventArgs e)
        {
            var page = new AddEditTovar(this);
            ShowEditor(page);
        }

        private void ListTovar_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            
            if (ListTovar.SelectedItem is Товар товар)
            {
                var страница = new AddEditTovar(товар, this);
                ShowEditor(страница);
            }
            //NavigationService.Navigate(new AddEditTovar(ListTovar.SelectedItem as Товар));
        }

        public void ShowList()
        {
            list = db.Товар.AsNoTracking().ToList(); 
            SearchTovar();
            ListTovar.Visibility = Visibility.Visible;
            SpFilters.Visibility = Visibility.Visible;
            MainFrame.Visibility = Visibility.Collapsed;
        }

        private void ShowEditor (Page page)
        {
            ListTovar.Visibility = Visibility.Collapsed;
            SpFilters.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(page);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack) MainFrame.GoBack();
        }

        private void DeleteTovar_Click(object sender, RoutedEventArgs e)
        {
            if (ListTovar.SelectedItem is Товар товар)
            {
                // Подтверждение
                var result = MessageBox.Show(
                    $"Удалить: {товар.НазваниеТовара}?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Удаляем файл фото, если есть
                        if (!string.IsNullOrEmpty(товар.Фото))
                        {
                            string путь = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, товар.Фото);
                            if (File.Exists(путь))
                                File.Delete(путь);
                        }

                        var товарИзБД = db.Товар.FirstOrDefault(t => t.Артикул == товар.Артикул);
                        if (товарИзБД != null)
                        {
                            db.Товар.Remove(товарИзБД);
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
                MessageBox.Show("Выберите товар для удаления.", "Внимание",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void GoToTheZakaz_Click(object sender, RoutedEventArgs e)
        {
            ПросмотрЗаказов просмотрЗаказов = new ПросмотрЗаказов();
            просмотрЗаказов.Show();
            this.Close();
        }
    }
}