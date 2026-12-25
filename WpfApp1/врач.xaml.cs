using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class врач : Window
    {
        public врач()
        {
            InitializeComponent();
            ОбновитьТаблицы();
        }

        private void ОбновитьТаблицы()
        {
            string сегодня = DateTime.Today.ToString("dd.MM.yyyy");
            dgСегодня.ItemsSource = null;
            dgСегодня.ItemsSource = БазаПоликлиники.записи
                .Where(z => z.Дата == сегодня)
                .ToList();

            dgИстория.ItemsSource = null;
            dgИстория.ItemsSource = БазаПоликлиники.записи
                .Where(z => !string.IsNullOrEmpty(z.Диагноз) || !string.IsNullOrEmpty(z.Жалобы) || z.Статус == БазаПоликлиники.статусЗавершен)
                .ToList();
        }

        private void dgСегодня_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Запись z = dgСегодня.SelectedItem as Запись;
            if (z != null)
            {
                lblПациент.Text = z.Пациент;
                txtЖалобы.Text = z.Жалобы;
                txtДиагноз.Text = z.Диагноз;
                txtНазначения.Text = z.Назначения;
            }
        }

        private void Сохранить_Click(object sender, RoutedEventArgs e)
        {
            Запись z = dgСегодня.SelectedItem as Запись;
            if (z == null)
            {
                MessageBox.Show("Выберите пациента из списка на сегодня", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            z.Жалобы = txtЖалобы.Text.Trim();
            z.Диагноз = txtДиагноз.Text.Trim();
            z.Назначения = txtНазначения.Text.Trim();
            ОбновитьТаблицы();
            MessageBox.Show("Данные приёма сохранены", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Завершить_Click(object sender, RoutedEventArgs e)
        {
            Запись z = dgСегодня.SelectedItem as Запись;
            if (z == null)
            {
                MessageBox.Show("Выберите пациента из списка на сегодня", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            z.Жалобы = txtЖалобы.Text.Trim();
            z.Диагноз = txtДиагноз.Text.Trim();
            z.Назначения = txtНазначения.Text.Trim();
            z.Статус = БазаПоликлиники.статусЗавершен;
            ОбновитьТаблицы();
            MessageBox.Show("Приём завершён", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Выйти_Click(object sender, RoutedEventArgs e)
        {
            new авторизация().Show();
            Close();
        }
    }
}
