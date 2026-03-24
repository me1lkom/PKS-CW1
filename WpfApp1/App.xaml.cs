using System;
using System.Diagnostics;
using System.Windows;
using LibraryApp.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Инициализация базы данных при запуске приложения
            try
            {
                using (var context = new ApplicationContext())
                {
                    // Применяем все ожидающие миграции (создает БД если нужно)
                    context.Database.Migrate();

                    // Проверяем, есть ли данные
                    var authorCount = context.Authors.Count();
                    var genreCount = context.Genres.Count();

                    Debug.WriteLine($"Найдено авторов: {authorCount}");
                    Debug.WriteLine($"Найдено жанров: {genreCount}");

                    // Проверяем результат
                    Debug.WriteLine($"После инициализации - авторов: {context.Authors.Count()}, книг: {context.Books.Count()}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при подключении к базе данных:\n\n{ex.Message}\n\n" +
                    "Убедитесь, что PostgreSQL сервер запущен и параметры подключения правильные.",
                    "Ошибка базы данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                // Закрываем приложение при ошибке подключения к БД
                Shutdown();
            }
        }
    }
}