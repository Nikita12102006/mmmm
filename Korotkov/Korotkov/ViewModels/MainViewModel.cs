using Korotkov.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Korotkov.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace Korotkov.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        private readonly Pm0126Context _context;

        [ObservableProperty]
        private User? currentUser;

        [ObservableProperty]
        private Book? selectedBook;

        [ObservableProperty]
        private ObservableCollection<Book> books = new();

        [ObservableProperty]
        private string searchText = "";

        [ObservableProperty]
        private bool sortAscending = true; // true - по возрастанию (а->я), false - по убыванию

        public MainViewModel(User currentUser, Pm0126Context context)
        {
            _context = context;
            CurrentUser = currentUser;

            this.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(SearchText) || e.PropertyName == nameof(SortAscending))
                {
                    OnPropertyChanged(nameof(FilteredBooks));
                }
            };
        }

        [RelayCommand]
        public async Task LoadDataAsync()
        {
            var booksList = await _context.Books
                .Include(b => b.IdGenreNavigation)
                .OrderBy(b => b.Title)
                .ToListAsync();

            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                Books.Clear();
                foreach (var book in booksList)
                    Books.Add(book);
            });

            OnPropertyChanged(nameof(FilteredBooks));
        }

        [RelayCommand]
        private void ResetFilters()
        {
            SearchText = "";
            SortAscending = true;
        }

        [RelayCommand]
        private void Logout()
        {
            // возврат на экран авторизации
            MainWindowViewModel.Instance!.LoginUser = null;
            MainWindowViewModel.Instance!.PageSwitcher = new LoginViewModel(_context);
        }

        public IEnumerable<Book> FilteredBooks
        {
            get
            {
                var query = Books.AsEnumerable();

                // поиск по названию или автору 
                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    query = query.Where(b =>
                        (b.Title != null && b.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) ||
                        (b.Author != null && b.Author.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
                }

                // сортировка по автору
                var ordered = SortAscending
                    ? query.OrderBy(b => b.Author)
                    : query.OrderByDescending(b => b.Author);

                return ordered.ToList();
            }
        }

        // свойство для отображения роли (админ или нет)
        public bool IsAdmin => CurrentUser?.IdRoleNavigation?.Role1?.ToLower() == "администратор";

        [RelayCommand]
        private void OpenAddBook()
        {
            MainWindowViewModel.Instance!.PageSwitcher = new AddEditBookViewModel(_context, null);
        }
    }
}