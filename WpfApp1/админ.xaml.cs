using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class админ : Window
    {
        public админ()
        {
            InitializeComponent();
            Обновить("");
        }

        private void Обновить(string поиск)
        {
            string q = (поиск ?? "").Trim().ToLower();
            if (string.IsNullOrEmpty(q))
            {
                dgВрачи.ItemsSource = null;
                dgВрачи.ItemsSource = БазаПоликлиники.врачи;
                dgПациенты.ItemsSource = null;
                dgПациенты.ItemsSource = БазаПоликлиники.пациенты;
                return;
            }
            dgВрачи.ItemsSource = БазаПоликлиники.врачи
                .Where(d => d.Фио.ToLower().Contains(q) || d.Специальность.ToLower().Contains(q))
                .ToList();
            dgПациенты.ItemsSource = БазаПоликлиники.пациенты
                .Where(p => p.Фио.ToLower().Contains(q) || p.Полис.ToLower().Contains(q))
                .ToList();
        }

        private void txtПоиск_TextChanged(object sender, TextChangedEventArgs e)
        {
            Обновить(txtПоиск.Text);
        }

        private void Выйти_Click(object sender, RoutedEventArgs e)
        {
            new авторизация().Show();
            Close();
        }
    }
}
