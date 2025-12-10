using System.Windows;
using System.Windows.Controls;

namespace pr10
{
    public partial class MainWindow : Window
    {
        private Library library = new Library();
        private Literature selectedLiterature = null;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void UpdateList()
        {
            lb.Items.Clear();
            for (int i = 0; i < library.Count; i++)
            {
                var lit = library.GetLiterature(i);
                lb.Items.Add($"{i + 1}. {lit.GetInfo()}");
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string yearStr = txtYear.Text.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(author) || string.IsNullOrEmpty(yearStr))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (!int.TryParse(yearStr, out int year) || year < 1000 || year > 2025)
            {
                MessageBox.Show("Год должен быть от 1000 до 2025.");
                return;
            }

            Literature lit = null;

            if (rbNovel.IsChecked == true)
            {
                lit = new Novel(title, author, year, "Не указан");
            }
            else if (rbPoetry.IsChecked == true)
            {
                lit = new Poetry(title, author, year, 10);
            }
            else if (rbArticle.IsChecked == true)
            {
                lit = new ScientificArticle(title, author, year, "Не указан");
            }

            if (lit != null)
            {
                library.Add(lit);
                UpdateList();
                ClearInputs();
                MessageBox.Show("Элемент добавлен!");
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (selectedLiterature == null)
            {
                MessageBox.Show("Выберите элемент для редактирования.");
                return;
            }

            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string yearStr = txtYear.Text.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(author) || string.IsNullOrEmpty(yearStr))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (!int.TryParse(yearStr, out int year) || year < 1000 || year > 2025)
            {
                MessageBox.Show("Год должен быть от 1000 до 2025.");
                return;
            }

            int index = library.FindIndex(selectedLiterature);
            if (index != -1)
            {
                library.UpdateAt(index, title, author, year);
                UpdateList();
                ClearInputs();
                selectedLiterature = null;
                MessageBox.Show("Данные обновлены!");
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedLiterature == null)
            {
                MessageBox.Show("Выберите элемент для удаления.");
                return;
            }

            library.Remove(selectedLiterature);
            UpdateList();
            ClearInputs();
            selectedLiterature = null;
            MessageBox.Show("Элемент удалён.");
        }

        private void lb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lb.SelectedIndex >= 0 && lb.SelectedIndex < library.Count)
            {
                selectedLiterature = library.GetLiterature(lb.SelectedIndex);
                if (selectedLiterature != null)
                {
                    txtTitle.Text = selectedLiterature.Title;
                    txtAuthor.Text = selectedLiterature.Author;
                    txtYear.Text = selectedLiterature.Year.ToString();

                    if (selectedLiterature is Novel) rbNovel.IsChecked = true;
                    else if (selectedLiterature is Poetry) rbPoetry.IsChecked = true;
                    else if (selectedLiterature is ScientificArticle) rbArticle.IsChecked = true;
                }
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearInputs();
            selectedLiterature = null;
        }

        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Практическая работа №10\n" +
                "Вариант 9: Библиотека\n" +
                "Базовый класс: Литература\n" +
                "Производные: Роман, Поэзия, Научная статья",
                "О программе"
            );
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ClearInputs()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            rbNovel.IsChecked = true;
        }
    }
}