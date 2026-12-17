using App10.Models;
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
using System.Windows.Shapes;

namespace App10
{
    /// <summary>
    /// Логика взаимодействия для AddItem.xaml
    /// </summary>
    public partial class AddItem : Window
    {
        _1010Context db = new _1010Context();
        List<КатегорияКомпЩего> items =  new List<КатегорияКомпЩего>();
        public AddItem()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            CategoryBox.ItemsSource = db.КатегорияКомпЩегоs.ToList();
        }


        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {

            Комплектующее newItem = new Комплектующее
            {
                Наименование = NameBox.Text,
                
            };

        }
    }
}
