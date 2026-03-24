using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Windows
{
    public partial class GenreEditWindow : Window
    {
        private ApplicationContext _context;
        private Genre? _genre;

        public GenreEditWindow(ApplicationContext context, int? genreId = null)
        {
            InitializeComponent();
            _context = context;

            if (genreId.HasValue && genreId.Value > 0)
            {
                _genre = _context.Genres.Find(genreId.Value);
                if (_genre != null)
                {
                    Title = "Редактирование жанра";
                    txtName.Text = _genre.Name;
                    txtDescription.Text = _genre.Description;
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Валидация 1: Название не пустое
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название жанра", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string genreName = txtName.Text.Trim();
            int? currentGenreId = _genre?.Id;

            // Валидация 2: Проверка на дубликат жанра (по названию)
            var existingGenre = _context.Genres.FirstOrDefault(g => g.Name == genreName);

            // Если нашли жанр с таким же названием
            if (existingGenre != null)
            {
                // Если это редактирование и найденный жанр - это тот же самый, то ок
                if (currentGenreId.HasValue && existingGenre.Id == currentGenreId.Value)
                {
                    // Это тот же жанр, ничего не делаем
                }
                else
                {
                    // Это другой жанр с таким же названием - ошибка
                    MessageBox.Show($"Жанр с названием \"{genreName}\" уже существует",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            // Сохранение
            if (_genre != null)
            {
                // Редактирование
                _genre.Name = genreName;
                _genre.Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();
            }
            else
            {
                // Добавление нового
                _genre = new Genre
                {
                    Name = genreName,
                    Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim()
                };
                _context.Genres.Add(_genre);
            }

            _context.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}