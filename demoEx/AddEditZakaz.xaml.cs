using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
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
    /// Логика взаимодействия для AddEditZakaz.xaml
    /// </summary>
    public partial class AddEditZakaz : Page
    {
        ТоварЗаказ context = new ТоварЗаказ();
        Заказ contextOrd = new Заказ();
        ObuvMagazEntities1 db = new ObuvMagazEntities1();
        private ПросмотрЗаказов _главноеОкно;
        public AddEditZakaz(ПросмотрЗаказов главное)
        {
            InitializeComponent();
            CbStatusZakaz.ItemsSource = db.Статус.ToList();
            _главноеОкно = главное;
            DataContext = context;
        }

        public AddEditZakaz(ТоварЗаказ tovZak, ПросмотрЗаказов главное)
        {
            InitializeComponent();
            _главноеОкно = главное;
            CbStatusZakaz.ItemsSource = db.Статус.ToList();

            if (tovZak != null)
            {
                context = db.ТоварЗаказ.Where(w => w.АртикулЗаказа == tovZak.АртикулЗаказа && w.НомерЗаказа == tovZak.НомерЗаказа).ToList().LastOrDefault();
                contextOrd = db.Заказ.Where(w => w.НомерЗаказа == tovZak.НомерЗаказа).ToList().LastOrDefault();
            }

            DataContext = context; 
            Delete.IsEnabled = (tovZak != null);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbArticulZakaz.Text))
            {
                MessageBox.Show("Введите артикул.");
                return;
            }

            if (!int.TryParse(TbAddressZakaz.Text, out int пвз))
            {
                MessageBox.Show("Адрес ПВЗ должен быть числом (ID).");
                return;
            }

            if (CbStatusZakaz.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус.");
                return;
            }

            if (contextOrd == null)
                contextOrd.НомерФИО = 1;
            if (contextOrd == null)
                contextOrd.НомерЗаказа= 1;
            if (context.Количество == null)
                context.Количество = 1;

            try
            {
                if (contextOrd == null)
                {
                    contextOrd = new Заказ();
                }
                context.АртикулЗаказа = TbArticulZakaz.Text;
                contextOrd.ПВЗ = int.Parse(TbAddressZakaz.Text);
                contextOrd.ДатаЗаказа = Convert.ToDateTime(dateOrd.Text);
                contextOrd.ДатаДоставки = Convert.ToDateTime(dateDev.Text);
                contextOrd.СтатусЗаказа = (CbStatusZakaz.SelectedItem as Статус).НомерСтатус;

                context.Количество = context.Количество > 0 ? context.Количество : 1;

                if (contextOrd.НомерЗаказа == 0) 
                {
                    int новыйНомер;
                    var последнийЗаказ = db.Заказ.OrderByDescending(z => z.НомерЗаказа).FirstOrDefault();
                    if (последнийЗаказ == null)
                        новыйНомер = 1;
                    else
                        новыйНомер = последнийЗаказ.НомерЗаказа + 1;

                    contextOrd.НомерЗаказа = новыйНомер;

                    db.Заказ.Add(contextOrd);
                    db.SaveChanges();

                    context.НомерЗаказа = contextOrd.НомерЗаказа;
                    db.ТоварЗаказ.Add(context);
                }

                db.SaveChanges();
                MessageBox.Show("Сохранено!");
                _главноеОкно.ShowList();
            }
            catch (Exception ex)
            {
                var fullMessage = ex.Message;
                var inner = ex.InnerException;
                while (inner != null)
                {
                    fullMessage += "\n" + inner.Message;
                    inner = inner.InnerException;
                }
                MessageBox.Show($"Ошибка:\n{fullMessage}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            _главноеОкно.ShowList();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (context != null)
            {
                var result = MessageBox.Show("Удалить заказ?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        db.ТоварЗаказ.Remove(context);
                        db.SaveChanges();
                        MessageBox.Show("Удалено!");
                        _главноеОкно.ShowList();
                    }
                    catch (Exception ex)
                    {
                        var fullMessage = ex.Message;
                        var inner = ex.InnerException;
                        while (inner != null)
                        {
                            fullMessage += "\n" + inner.Message;
                            inner = inner.InnerException;
                        }
                        MessageBox.Show($"Ошибка:\n{fullMessage}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            CbStatusZakaz.ItemsSource = db.Статус.ToList();

            if (context != null && contextOrd != null)
            {
                TbArticulZakaz.Text = context.АртикулЗаказа;
                TbAddressZakaz.Text = contextOrd.ПВЗ.ToString();
                dateOrd.SelectedDate = contextOrd.ДатаЗаказа;
                dateDev.SelectedDate = contextOrd.ДатаДоставки;

                // Выбираем статус
                var статус = db.Статус.FirstOrDefault(s => s.НомерСтатус == contextOrd.СтатусЗаказа);
                if (статус != null)
                    CbStatusZakaz.SelectedItem = статус;
            }
            else
            {
                dateOrd.SelectedDate = DateTime.Now;
            }
        }

    }
}
