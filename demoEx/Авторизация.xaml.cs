using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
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
using System.Windows.Shapes;

namespace demoEx
{
    /// <summary>
    /// Логика взаимодействия для Авторизация.xaml
    /// </summary>
    public partial class Авторизация : Window
    {
        ObuvMagazEntities1 db = new ObuvMagazEntities1();


        public Авторизация()
        {
            InitializeComponent();
        }

        private void Войти_Click(object sender, RoutedEventArgs e)
        {
            string логин = TboxLogin.Text;
            string пароль = TboxPass.Text;

            if (string.IsNullOrWhiteSpace(логин) || string.IsNullOrWhiteSpace(пароль))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            var user = db.Пользователь.FirstOrDefault(u => u.Логин == логин && u.Пароль == пароль);
            if (user != null)
            {
                int роль = (int)user.РольСотрудника;
                string фио = user.ФИО;
                if (роль == 3 || роль == 2 || роль == 1)
                {
                    var окно = new ПросмотрТоваров(роль, фио);
                    окно.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неизвестная роль.");
                }
            }
            else MessageBox.Show("Неверный логин или пароль");
        }

        private void ВойтиГость_Click(object sender, RoutedEventArgs e)
        {
            var роль = 3;
            var окно = new ПросмотрТоваров(роль, "Гость");
            окно.Show();
            this.Close();
        }

        private void Выйти_Click(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
