using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Windows
{
    public partial class GenreManagerWindow : Window
    {
        private ApplicationContext _context;

        public GenreManagerWindow(ApplicationContext context)
        {
            InitializeComponent();
            _context = context;
            LoadGenres();
        }

        private void LoadGenres()
        {
            dgGenres.ItemsSource = _context.Genres.ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var window = new GenreEditWindow(_context);
            if (window.ShowDialog() == true)
            {
                LoadGenres();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgGenres.SelectedItem is Genre selectedGenre)
            {
                var window = new GenreEditWindow(_context, selectedGenre.Id);
                if (window.ShowDialog() == true)
                {
                    LoadGenres();
                }
            }
            else
            {
                MessageBox.Show("Выберите жанр для редактирования", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgGenres.SelectedItem is Genre selectedGenre)
            {
                // Проверка, есть ли книги этого жанра (через связующую таблицу BookGenre)
                var hasBooks = _context.BookGenres.Any(bg => bg.GenreId == selectedGenre.Id);

                if (hasBooks)
                {
                    MessageBox.Show("Нельзя удалить жанр, к которому привязаны книги.\nСначала удалите или переназначьте книги.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show($"Удалить жанр \"{selectedGenre.Name}\"?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _context.Genres.Remove(selectedGenre);
                    _context.SaveChanges();
                    LoadGenres();
                }
            }
            else
            {
                MessageBox.Show("Выберите жанр для удаления", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}