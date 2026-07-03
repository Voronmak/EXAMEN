using Microsoft.EntityFrameworkCore;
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
using опять_экзамен.Новая_папка;
using опять_экзамен.Новая_папка1;

namespace опять_экзамен
{
    /// <summary>
    /// Логика взаимодействия для Glavnoe.xaml
    /// </summary>
    public partial class Glavnoe : Window
    {
        ContextDB db;
        public Glavnoe()
        {
            InitializeComponent();
            db = new ContextDB();
            db.Database.EnsureCreated();
            LoadAllData();
        }

        private void LoadAllData()
        {
            dt.ItemsSource = db.products.ToList();
        }

        private void Dobavit_Click(object sender, RoutedEventArgs e)
        {
            if(NameText.Text == "")
            {
                MessageBox.Show("введите имя");
                return;
            }

            if (PriceText.Text == "")
            {
                MessageBox.Show("введите цену");
                return;
            }

            if (OstatokText.Text == "")
            {
                MessageBox.Show("введите остаток");
                return;
            }

            if (Discribe.Text == "")
            {
                MessageBox.Show("введите описание");
                return;
            }

            if (DateText.Text == "")
            {
                MessageBox.Show("выберите дату");
                return;
            }

            if (CategoryIdText.Text == "")
            {
                MessageBox.Show("введите категориид");
                return;
            }

            try
            {
                Product product = new Product()
                {

                    Name = NameText.Text,
                    Price = Convert.ToDecimal(PriceText.Text),
                    Ostatok = Convert.ToInt32(OstatokText.Text),
                    Discribe = Discribe.Text,
                    DateCreate = Convert.ToDateTime(DateText.Text),
                    CategoryID = Convert.ToInt32(CategoryIdText.Text)
                };
                db.products.Add(product);
                db.SaveChanges();
                LoadAllData();
            }

            catch
            {
                MessageBox.Show("error");
                return;
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (dt.SelectedItem is not Product selected)
            {
                MessageBox.Show("выберите продукт");
                return;
            }
            db.products.Remove(selected);
            db.SaveChanges();
            LoadAllData();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if(dt.SelectedItem is not Product selected)
            {
                MessageBox.Show("выберите продукт");
                return;
            }

            if (NameText.Text == "")
            {
                MessageBox.Show("введите имя");
                return;
            }

            if (PriceText.Text == "")
            {
                MessageBox.Show("введите цену");
                return;
            }

            if (OstatokText.Text == "")
            {
                MessageBox.Show("введите остаток");
                return;
            }

            if (Discribe.Text == "")
            {
                MessageBox.Show("введите описание");
                return;
            }

            if (DateText.Text == "")
            {
                MessageBox.Show("выберите дату");
                return;
            }

            if (CategoryIdText.Text == "")
            {
                MessageBox.Show("введите категориид");
                return;
            }

            try
            {


                selected.Name = NameText.Text;
                selected.Price = Convert.ToDecimal(PriceText.Text);
                selected.Ostatok = Convert.ToInt32(OstatokText.Text);
                selected.Discribe = Discribe.Text;
                selected.DateCreate = Convert.ToDateTime(DateText.Text);
                selected.CategoryID = Convert.ToInt32(CategoryIdText.Text);

                db.SaveChanges();
                LoadAllData();
            }

            catch
            {
                MessageBox.Show("error");
                return;
            }
        }

        private void filtr_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var price = (from p in db.products
                             where p.Price == Convert.ToDecimal(PriceText.Text)
                             select p).ToList();

                dt.ItemsSource = price;
            }

            catch
            {
                MessageBox.Show("error");
                return;
            }
        }


        private void dt_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dt.SelectedItem is Product selected)
            {
                NameText.Text = selected.Name;
                PriceText.Text = selected.Price.ToString();
                OstatokText.Text = selected.Ostatok.ToString();
                Discribe.Text = selected.Discribe.ToString();
                DateText.Text = selected.DateCreate.ToString();
                CategoryIdText.Text = selected.CategoryID.ToString();
            }
        }
    }
}
