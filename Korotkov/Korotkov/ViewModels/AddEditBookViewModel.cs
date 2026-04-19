using Avalonia;
using Korotkov.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Korotkov.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;  

namespace Korotkov.ViewModels
{
    public partial class AddEditBookViewModel : ViewModelBase
    {
        private readonly Pm0126Context _context;
        private readonly Book? _editingBook;

        [ObservableProperty] private string title = "";
        [ObservableProperty] private string author = "";
        [ObservableProperty] private string description = "";
        [ObservableProperty] private int price;
        [ObservableProperty] private int countShop;
        [ObservableProperty] private int countStock;
        [ObservableProperty] private Genre? selectedGenre;
        [ObservableProperty] private ObservableCollection<Genre> genres = new();
        [ObservableProperty] private string errorMessage = "";

        public ICommand SaveAsyncCommand { get; }
        public ICommand CancelCommand { get; }

        public AddEditBookViewModel(Pm0126Context context, Book? bookToEdit = null)
        {
            _context = context;
            _editingBook = bookToEdit;

            SaveAsyncCommand = new AsyncRelayCommand(SaveAsync);
            CancelCommand = new RelayCommand(Cancel);

            if (bookToEdit != null)
            {
                Title = bookToEdit.Title;
                Author = bookToEdit.Author;
                Description = bookToEdit.Description ?? "";
                Price = bookToEdit.Price;
                CountShop = bookToEdit.CountShop;
                CountStock = bookToEdit.CountStock;
                SelectedGenre = bookToEdit.IdGenreNavigation;
            }

            LoadGenresAsync();
        }

        private async void LoadGenresAsync()
        {
            var list = await _context.Genres.OrderBy(g => g.Title).ToListAsync();
            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                Genres.Clear();
                foreach (var g in list) Genres.Add(g);
            });
        }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(Author) || SelectedGenre == null)
            {
                ErrorMessage = "Название, автор и жанр обязательны!";
                return;
            }

            Book book;
            if (_editingBook == null)
            {
                book = new Book();
                _context.Books.Add(book);
            }
            else
            {
                book = _editingBook;
            }

            book.Title = Title;
            book.Author = Author;
            book.Description = Description;
            book.Price = Price;
            book.CountShop = CountShop;
            book.CountStock = CountStock;
            book.IdGenre = SelectedGenre.Id;

            await _context.SaveChangesAsync();

            var mainVM = new MainViewModel(MainWindowViewModel.Instance!.LoginUser!, _context);
            MainWindowViewModel.Instance!.PageSwitcher = mainVM;
            await mainVM.LoadDataAsync();
        }

        private void Cancel()
        {
            MainWindowViewModel.Instance!.PageSwitcher = new MainViewModel(
                MainWindowViewModel.Instance.LoginUser!, _context);
        }
    }
}