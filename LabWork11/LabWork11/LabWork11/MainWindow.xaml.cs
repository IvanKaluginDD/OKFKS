using System.Security.Principal;
using System.Windows;

namespace LabWork11
{
    public partial class MainWindow : Window
    {
        bool isAdmin = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            WindowsIdentity user = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(user);

            string[] data = user.Name.Split('\\');
            textUser.Text = "Компьютер: " + data[0] + "\nПользователь: " + data[1];

            isAdmin = principal.IsInRole(WindowsBuiltInRole.Administrator);

            if (isAdmin)
            {
                textStatus.Text = "Права: Администратор (доступ разрешен)";
            }
            else
            {
                textStatus.Text = "Права: Обычный пользователь (доступ ограничен)";
            }
        }

        private void btnAction_Click(object sender, RoutedEventArgs e)
        {
            if (isAdmin)
            {
                MessageBox.Show("Доступ разрешен! Функция выполнена.");
            }
            else
            {
                MessageBox.Show("Ошибка! У вас нет прав для этой функции.");
            }
        }
    }
}
