using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Windows
{
    public partial class AuthorManagerWindow : Window
    {
        private ApplicationContext _context;

        public AuthorManagerWindow(ApplicationContext context)
        {
            InitializeComponent();
            _context = context;
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            dgAuthors.ItemsSource = _context.Authors.ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var window = new AuthorEditWindow(_context);
            if (window.ShowDialog() == true)
            {
                LoadAuthors();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgAuthors.SelectedItem is Author selectedAuthor)
            {
                var window = new AuthorEditWindow(_context, selectedAuthor.Id);
                if (window.ShowDialog() == true)
                {
                    LoadAuthors();
                }
            }
            else
            {
                MessageBox.Show("Выберите автора для редактирования", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgAuthors.SelectedItem is Author selectedAuthor)
            {
                // Проверка, есть ли книги этого автора (через связующую таблицу BookAuthor)
                var hasBooks = _context.BookAuthors.Any(ba => ba.AuthorId == selectedAuthor.Id);

                if (hasBooks)
                {
                    MessageBox.Show("Нельзя удалить автора, у которого есть книги.\nСначала удалите или переназначьте книги.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show($"Удалить автора {selectedAuthor.FullName}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _context.Authors.Remove(selectedAuthor);
                    _context.SaveChanges();
                    LoadAuthors();
                }
            }
            else
            {
                MessageBox.Show("Выберите автора для удаления", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}