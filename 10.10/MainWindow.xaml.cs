using App10;
using App10.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _10._10
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        _1010Context db = new _1010Context();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AuthBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var l = db.УчетныеДанныеs.FirstOrDefault(u => u.Логин == LogBox.Text &&  u.Пароль == PassBox.Text);
                string name = db.Пользовательs.FirstOrDefault(p => p.Код == l.КодПользователя).Фио;
                int id = db.Пользовательs.FirstOrDefault(p => p.КодРоли == l.КодПользователя).КодРоли;
                if (l != null)
                {
                    AdmWindow admWindow = new AdmWindow(name, id);
                    admWindow.Show();
                    this.Hide();
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Ошибка " + ex.Message);
            }
        }
    }
}