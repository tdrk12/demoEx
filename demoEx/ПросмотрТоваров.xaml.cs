using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

            foreach (var item in list)
            {
                ListTovar.ItemsSource = db.Товар.ToList();
            }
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
                if (!string.IsNullOrEmpty(TbSearchTovar.Text))
                {
                    result = result.Where(w => w.ОписаниеТовара != null && w.ОписаниеТовара.ToLower().Contains(TbSearchTovar.Text.ToLower())).ToList();
                }
                //if (!string.IsNullOrEmpty(TbSearchTovar.Text))
                //{
                //    result = result.Where(w => w.Артикул != null && w.Артикул.ToLower().Contains(TbSearchTovar.Text.ToLower())).ToList();
                //}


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

                ListTovar.ItemsSource = result.ToList();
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
    }
}

//        (new ТоварДляОтображения
//    {
//        Фото = item.Фото,
//        НазваниеКатегории = item.Категория?.КатегорияТовара,
//        НазваниеТовара = item.НазваниеТовара,
//        ОписаниеТовара = item.ОписаниеТовара,
//        НазваниеПроизводителя = item.Производитель1?.Производитель1,
//        НазваниеПоставщика = item.Поставщик1?.Поставщик1,
//        НазваниеЕД = item.ЕдИзм1?.ЕдИзм1,
//        Цена = item.Цена,
//        ЦенаНОВ = новаяЦена,
//        КолвоНаСкладе = item.КолвоНаСкладе,
//        ДействующаяСкидка = item.ДействующаяСкидка
//    });
//}

//}
//public class ТоварДляОтображения
//{
//    public string Фото { get; set; }
//    public string НазваниеКатегории { get; set; }
//    public string НазваниеТовара { get; set; }
//    public string ОписаниеТовара { get; set; }
//    public string НазваниеПроизводителя { get; set; }
//    public string НазваниеПоставщика { get; set; }
//    public double? ЦенаНОВ { get; set; }
//    public string НазваниеЕД { get; set; }
//    public int? КолвоНаСкладе { get; set; }

//    public int? Цена { get; set; }
//    public int? ДействующаяСкидка { get; set; }
//    public string СтараяЦена => Цена?.ToString() + " руб.";
//    public string НоваяЦена => ДействующаяСкидка > 0 && Цена.HasValue
//    ? $"{Цена.Value * (1 - ДействующаяСкидка.Value / 100.0):F0} руб." : "";

//    public Visibility ВидимостьНовойЦены =>
//ДействующаяСкидка > 0 ? Visibility.Visible : Visibility.Collapsed;

//    public Visibility ВидимостьЗачёркнутойЦены =>
//        ДействующаяСкидка > 0 ? Visibility.Visible : Visibility.Collapsed;

//    public Visibility ВидимостьОбычнойЦены =>
//        ДействующаяСкидка > 0 ? Visibility.Collapsed : Visibility.Visible;

//    public string ЦветСтаройЦены => ДействующаяСкидка != 0 ? "Red" : "Black";

//    public string ФонЭлемента => ДействующаяСкидка > 15 ? "#2E8B57" : "Transparent";
//}
