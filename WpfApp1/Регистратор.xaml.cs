using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class Регистратор : Window
    {
        public Регистратор()
        {
            InitializeComponent();
            cbПациент.ItemsSource = БазаПоликлиники.пациенты;
            cbВрач.ItemsSource = БазаПоликлиники.врачи;
            cbВремя.ItemsSource = Расписание.ПолучитьСлоты();
            dpДата.SelectedDate = DateTime.Today;
            if (БазаПоликлиники.пациенты.Count > 0)
            {
                cbПациент.SelectedIndex = 0;
            }
            if (БазаПоликлиники.врачи.Count > 0)
            {
                cbВрач.SelectedIndex = 0;
            }
            if (cbВремя.Items.Count > 0)
            {
                cbВремя.SelectedIndex = 0;
            }
            ОбновитьТаблицу();
        }

        private void ОбновитьТаблицу()
        {
            dgЗаписи.ItemsSource = null;
            dgЗаписи.ItemsSource = БазаПоликлиники.записи;
        }

        private void txtПоискПациента_TextChanged(object sender, TextChangedEventArgs e)
        {
            string q = (txtПоискПациента.Text ?? "").Trim().ToLower();
            var list = string.IsNullOrEmpty(q)
                ? БазаПоликлиники.пациенты
                : БазаПоликлиники.пациенты.Where(p => p.Фио.ToLower().Contains(q)).ToList();
            cbПациент.ItemsSource = list;
            if (list.Count > 0)
            {
                cbПациент.SelectedIndex = 0;
            }
        }

        private void Записать_Click(object sender, RoutedEventArgs e)
        {
            Пациент п = cbПациент.SelectedItem as Пациент;
            Доктор д = cbВрач.SelectedItem as Доктор;
            string время = cbВремя.SelectedItem as string;

            if (п == null || д == null || dpДата.SelectedDate == null || string.IsNullOrEmpty(время))
            {
                MessageBox.Show("Заполните все поля записи", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string дата = dpДата.SelectedDate.Value.ToString("dd.MM.yyyy");

            if (Расписание.запретитьДвойнуюЗапись)
            {
                bool занято = БазаПоликлиники.записи.Any(z =>
                    z.ВрачФио == д.Фио && z.Дата == дата && z.Время == время && z.Статус != БазаПоликлиники.статусЗавершен
                );
                if (занято)
                {
                    MessageBox.Show("Это время у врача уже занято", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            БазаПоликлиники.записи.Add(new Запись
            {
                Пациент = п.Фио,
                ВрачФио = д.Фио,
                Дата = дата,
                Время = время,
                Статус = БазаПоликлиники.статусЗаписан,
                Жалобы = "",
                Диагноз = "",
                Назначения = ""
            });
            ОбновитьТаблицу();
            MessageBox.Show("Пациент записан на " + дата + " в " + время, "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Выйти_Click(object sender, RoutedEventArgs e)
        {
            new авторизация().Show();
            Close();
        }
    }
}
