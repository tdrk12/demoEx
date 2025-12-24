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
        public string ФИО { get; private set; }
        public int ТекущаяРоль { get; private set; }
        public ПросмотрТоваров(int роль, string фио)
        {
            InitializeComponent();

            ТекущаяРоль = роль;
            ФИО = фио; // ← сохраняем ФИО

            // === ДОБАВЛЕНО: устанавливаем DataContext для привязки ===
            this.DataContext = this;

            if (роль == 3)
            {
                SpFilters.Visibility = Visibility.Collapsed;
                AddTovar.Visibility = Visibility.Collapsed;
                DeleteTovar.Visibility = Visibility.Collapsed;
                GoToTheZakaz.Visibility = Visibility.Collapsed;
            }
            else if (роль == 2)
            {
                SpFilters.Visibility = Visibility.Visible;
                AddTovar.Visibility = Visibility.Collapsed;
                DeleteTovar.Visibility = Visibility.Collapsed;
                GoToTheZakaz.Visibility = Visibility.Visible;
            }
            else
            {
                SpFilters.Visibility = Visibility.Visible;
                AddTovar.Visibility = Visibility.Visible;
                DeleteTovar.Visibility = Visibility.Visible;
                GoToTheZakaz.Visibility = Visibility.Visible;
            }


            CbSort.Items.Add("Без сортировки");
            CbSort.Items.Add("по возрастанию");
            CbSort.Items.Add("по убыванию");
            CbFilter.ItemsSource = new[] { "Все поставщики" }.Concat(db.Поставщик.Select(s => s.Поставщик1)).ToList();

            list = db.Товар.ToList();
            ListTovar.ItemsSource = list;
        }


        void SearchTovar()
        {
            if (ТекущаяРоль == 3) return;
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
            var авторизация = new Авторизация();
            авторизация.Show();
            Close();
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
            if (ТекущаяРоль == 1) 
            {
                var page = new AddEditTovar(this);
                ShowEditor(page);
            }
        }

        private void ListTovar_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (ТекущаяРоль == 1 && ListTovar.SelectedItem is Товар товар)
            {
                var страница = new AddEditTovar(товар, this);
                ShowEditor(страница);
            }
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
            if (ТекущаяРоль == 1 && ListTovar.SelectedItem is Товар товар) // только админ
            {
                var result = MessageBox.Show($"Удалить: {товар.НазваниеТовара}?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(товар.Фото))
                        {
                            string путь = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, товар.Фото);
                            if (File.Exists(путь)) File.Delete(путь);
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
        }

        private void GoToTheZakaz_Click(object sender, RoutedEventArgs e)
        {
            if (ТекущаяРоль == 1 || ТекущаяРоль == 2)
            {
                var просмотрЗаказов = new ПросмотрЗаказов(ТекущаяРоль);
                просмотрЗаказов.Show();
                this.Close();
            }
        }
    }
}