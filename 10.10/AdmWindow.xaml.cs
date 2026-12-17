using App10.Models;
using Microsoft.EntityFrameworkCore;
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
    /// Логика взаимодействия для AdmWindow.xaml
    /// </summary>
    public partial class AdmWindow : Window
    {
        _1010Context db = new _1010Context();
        private string _name;
        private int _id;

        List<Table> tables = new List<Table>();
        List<Комплектующее> comp = new List<Комплектующее>();
        public AdmWindow(string name, int id)
        {
            InitializeComponent();
            _name = name;
            _id = id;

            LoadData();
        }

        private void LoadData()
        {
            FIOBlock.Text = _name;
            /*
            tables = db.Комплектующееs
                .Include(k => k.КодКатегорииNavigation)
                .Include(k => k.ПоступлениеКомплектующегоs)
                .Select()
                .ToList();

            Table.ItemsSource = tables;*/


            comp = db.Комплектующееs.ToList();

            List<Data_> data = new List<Data_>();
            foreach ( var p in comp)
            {
                string categ = db.КатегорияКомпЩегоs.FirstOrDefault(f => f.Код == p.КодКатегории).Наименование;
                DateOnly last = db.ПоступлениеКомплектующегоs.OrderByDescending(o => o.Код ).FirstOrDefault(l => l.Код == p.КодКатегории).ДатаПоступления;
                int ostatok = db.ПоступлениеКомплектующегоs.FirstOrDefault(l => l.Код == p.КодКатегории).Количество;

                data.Add(new Data_(p.Наименование, categ, last, ostatok, p.Стоимость));
            }

            Table.ItemsSource = data.Select(
                n => new
                {
                    Название = n.Name,
                    Категория = n.Category,
                    Последняя_поставка = n.Last,
                    Остаток = n.Ostatok,
                    Цена = n.Price
                }


                );
            
            if (_id  == 3)
            {
                GridPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                GridPanel.Visibility = Visibility.Visible;
            }
        }

        class Data_
        {
            public string Name;
            public string Category;
            public DateOnly Last;
            public int Ostatok;
            public decimal Price;

            public Data_(string name, string category, DateOnly last, int ostatok, decimal price)
            {
                Name = name;
                Last = last;
                Category = category;
                Ostatok = ostatok;
                Price = price;
            }

            
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            AddItem add = new AddItem();
            if ( add.ShowDialog() == true )
            {
                LoadData();
            }
        }

        private void AddBtnCln_Click(object sender, RoutedEventArgs e)
        {
            AddZakaz add = new AddZakaz();
            if (add.ShowDialog() == true)
            {
                LoadData();
            }
        }
    }
}
