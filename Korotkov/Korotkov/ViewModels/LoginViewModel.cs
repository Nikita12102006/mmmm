using Korotkov.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Korotkov.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Korotkov.ViewModels
{
    public partial class LoginViewModel : ViewModelBase
    {
        private readonly Pm0126Context _context;

        public LoginViewModel() : this(new Pm0126Context()) { }

        public LoginViewModel(Pm0126Context context)
        {
            _context = context;
        }

        [ObservableProperty]
        private string? loginPage = "";

        [ObservableProperty]
        private string? passwordPage = "";

        [ObservableProperty]
        private string? errorMessage = "";

        [RelayCommand]
        private void Login()
        {
            try
            {
                var user = _context.Users
                    .Include(u => u.IdRoleNavigation)
                    .FirstOrDefault(x => x.Login == LoginPage && x.Password == PasswordPage);
                if (user != null)
                {
                    MainWindowViewModel.Instance!.LoginUser = user;
                    var mainVM = new MainViewModel(user, _context);
                    MainWindowViewModel.Instance!.PageSwitcher = mainVM;
                    _ = mainVM.LoadDataAsync(); // запускаем загрузку книг
                }
                else
                {
                    ErrorMessage = "Неверный логин или пароль";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Ошибка: " + ex.Message;
            }
        }
    }
}