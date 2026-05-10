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
using Модули3Практическая.Models;
using Модули3Практическая.Services;
using System.Data.Entity;

namespace Модули3Практическая.Pages
{
    /// <summary>
    /// Логика взаимодействия для Autho.xaml
    /// </summary>
    public partial class Autho : Page
    {
        int click;
        public Autho()
        {

            InitializeComponent();
            click = 0;
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            click++;
            string login = tbLogin.Text.Trim();
            string password = tbPassword.Text.Trim();

            using (var db = new pr6Entities1())
            {
                var user = db.User
                    .Where(x => x.UserLogin == login && x.UserPassword == password)
                    .FirstOrDefault();

                if (click == 1)
                {
                    if (user != null)
                    {
                        MessageBox.Show("Вы вошли под: " + user.role);
                        LoadPage(user.role, user);
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!");
                        tbPassword.Clear();
                        ShowCaptcha();
                    }
                }
                else
                {
                    if (user != null && tbCaptcha.Text == tblCaptcha.Text)
                    {
                        MessageBox.Show("Вы вошли под: " + user.role);
                        LoadPage(user.role, user);
                    }
                    else
                    {
                        MessageBox.Show("Неверные данные или капча!");
                        tbPassword.Clear();
                        ShowCaptcha();
                    }
                }
            }
        }


        private void ShowCaptcha()
        {
            
            tblCaptcha.Visibility = Visibility.Visible;
            tbCaptcha.Visibility = Visibility.Visible;

            
            string captchaText = CaptchaGenerator.GenerateCaptchaText(6);
            tblCaptcha.Text = captchaText;
            tblCaptcha.TextDecorations = TextDecorations.Strikethrough;

            
            tbCaptcha.Clear();
        }

        private void btnEnterGuests_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Client(null, null));
        }

        private void GenerateCapctcha()
        {
            tbCaptcha.Visibility = Visibility.Visible;
            tblCaptcha.Visibility = Visibility.Visible;

            string capctchaText = CaptchaGenerator.GenerateCaptchaText(6);
            tblCaptcha.Text = capctchaText;
            tblCaptcha.TextDecorations = TextDecorations.Strikethrough;
        }

        private void LoadPage(string role, User user)
        {
            click = 0;

            
            tblCaptcha.Visibility = Visibility.Collapsed;
            tbCaptcha.Visibility = Visibility.Collapsed;

            switch (role)
            {
                case "Client":
                    NavigationService.Navigate(new Client(user, role));
                    break;
                
                default:
                    MessageBox.Show("Неизвестная роль: " + role);
                    break;
            }
        }

        private void btnEnterGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Client(null, null));
        }
    }
}