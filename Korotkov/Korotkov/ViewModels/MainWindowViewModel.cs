using Korotkov.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using Korotkov.ViewModels;

namespace Korotkov.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ViewModelBase? pageSwitcher;

        [ObservableProperty]
        private User? loginUser;

        private readonly Pm0126Context _context;

        public static MainWindowViewModel? Instance { get; set; }

        public MainWindowViewModel() : this(new Pm0126Context()) { }

        public MainWindowViewModel(Pm0126Context context)
        {
            _context = context;
            Instance = this;
            PageSwitcher = new LoginViewModel(_context);
        }
    }
}