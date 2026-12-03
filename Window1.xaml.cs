using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace lab_10
{
    public partial class Window1 : Window
    {
        public string login;
        public Window1(string Login)
        {
            InitializeComponent();
            login = Login;
            if (login != "")
            {
                this.Title = "Пользователь: " + login;
            }
            else
            {
                this.Title = "Гость";
            }
        }
    }
}
