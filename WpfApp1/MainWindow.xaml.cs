using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Windows;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp
{
    public partial class MainWindow : Window
    {
        private ApplicationContext? _context;

        public MainWindow()
        {
            InitializeComponent();
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                _context = new ApplicationContext();
                _context.Database.Migrate();

                LoadData();
                LoadFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            if (_context == null) return;

            var books = _context.Books
                .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
                .Include(b => b.BookGenres)
                .ThenInclude(bg => bg.Genre)
                .ToList();

            // Формируем строки для отображения
            var booksWithDisplay = books.Select(b => new
            {
                b.Id,
                b.Title,
                b.PublishYear,
                b.ISBN,
                b.QuantityInStock,
                AuthorsDisplay = string.Join(", ", b.BookAuthors.Select(ba => ba.Author.FullName)),
                GenresDisplay = string.Join(", ", b.BookGenres.Select(bg => bg.Genre.Name))
            }).ToList();

            dgBooks.ItemsSource = booksWithDisplay;
        }

        private void LoadFilters()
        {
            if (_context == null) return;

            var genresList = new System.Collections.Generic.List<dynamic>();
            genresList.Add(new { Id = 0, Name = "Все жанры" });
            foreach (var genre in _context.Genres.ToList())
            {
                genresList.Add(new { Id = genre.Id, Name = genre.Name });
            }
            cmbGenreFilter.ItemsSource = genresList;
            cmbGenreFilter.SelectedIndex = 0;

            var authorsList = new System.Collections.Generic.List<dynamic>();
            authorsList.Add(new { Id = 0, FullName = "Все авторы" });
            foreach (var author in _context.Authors.ToList())
            {
                authorsList.Add(new { Id = author.Id, FullName = author.FullName });
            }
            cmbAuthorFilter.ItemsSource = authorsList;
            cmbAuthorFilter.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            if (_context == null) return;

            var query = _context.Books
                .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
                .Include(b => b.BookGenres)
                .ThenInclude(bg => bg.Genre)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                query = query.Where(b => b.Title.Contains(txtSearch.Text));
            }

            var selectedGenre = cmbGenreFilter.SelectedItem;
            if (selectedGenre != null)
            {
                int genreId = (int)selectedGenre.GetType().GetProperty("Id").GetValue(selectedGenre, null);
                if (genreId != 0)
                {
                    query = query.Where(b => b.BookGenres.Any(bg => bg.GenreId == genreId));
                }
            }

            var selectedAuthor = cmbAuthorFilter.SelectedItem;
            if (selectedAuthor != null)
            {
                int authorId = (int)selectedAuthor.GetType().GetProperty("Id").GetValue(selectedAuthor, null);
                if (authorId != 0)
                {
                    query = query.Where(b => b.BookAuthors.Any(ba => ba.AuthorId == authorId));
                }
            }

            var result = query.ToList();
            var booksWithDisplay = result.Select(b => new
            {
                b.Id,
                b.Title,
                b.PublishYear,
                b.ISBN,
                b.QuantityInStock,
                AuthorsDisplay = string.Join(", ", b.BookAuthors.Select(ba => ba.Author.FullName)),
                GenresDisplay = string.Join(", ", b.BookGenres.Select(bg => bg.Genre.Name))
            }).ToList();

            dgBooks.ItemsSource = booksWithDisplay;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void btnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            cmbGenreFilter.SelectedIndex = 0;
            cmbAuthorFilter.SelectedIndex = 0;
            ApplyFilters();
        }

        private void btnAddBook_Click(object sender, RoutedEventArgs e)
        {
            if (_context == null) return;
            var window = new BookEditWindow(_context);
            if (window.ShowDialog() == true)
            {
                LoadData();
                LoadFilters();
                ApplyFilters();
            }
        }

        private void btnEditBook_Click(object sender, RoutedEventArgs e)
        {
            if (_context == null) return;

            if (dgBooks.SelectedItem != null)
            {
                var selectedItem = dgBooks.SelectedItem;
                var idProperty = selectedItem.GetType().GetProperty("Id");
                if (idProperty != null)
                {
                    int bookId = (int)idProperty.GetValue(selectedItem);
                    var window = new BookEditWindow(_context, bookId);
                    if (window.ShowDialog() == true)
                    {
                        LoadData();
                        LoadFilters();
                        ApplyFilters();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для редактирования", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (_context == null) return;

            if (dgBooks.SelectedItem != null)
            {
                var selectedItem = dgBooks.SelectedItem;
                var idProperty = selectedItem.GetType().GetProperty("Id");
                var titleProperty = selectedItem.GetType().GetProperty("Title");

                if (idProperty != null && titleProperty != null)
                {
                    int bookId = (int)idProperty.GetValue(selectedItem);
                    string bookTitle = (string)titleProperty.GetValue(selectedItem);

                    var result = MessageBox.Show($"Удалить книгу \"{bookTitle}\"?",
                        "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        var book = _context.Books.Find(bookId);
                        if (book != null)
                        {
                            _context.Books.Remove(book);
                            _context.SaveChanges();
                            LoadData();
                            LoadFilters();
                            ApplyFilters();
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для удаления", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnManageAuthors_Click(object sender, RoutedEventArgs e)
        {
            if (_context == null) return;
            var window = new AuthorManagerWindow(_context);
            window.ShowDialog();
            LoadData();
            LoadFilters();
            ApplyFilters();
        }

        private void btnManageGenres_Click(object sender, RoutedEventArgs e)
        {
            if (_context == null) return;
            var window = new GenreManagerWindow(_context);
            window.ShowDialog();
            LoadData();
            LoadFilters();
            ApplyFilters();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _context?.Dispose();
        }
    }
}