using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Practice_ProjectManager.Data;
using Practice_ProjectManager.Helpers;
using Practice_ProjectManager.Services;
using Practice_ProjectManager.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Practice_ProjectManager.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        [ObservableProperty]
        private string username;

        [ObservableProperty]
        private string password;

        [ObservableProperty]
        private string validationError;

        private readonly UserService _userService;

        public LoginViewModel()
        {
            _userService = new UserService(new AppDbContext());
        }

        [RelayCommand]
        private void Login()
        {
            ValidationError = string.Empty;
            if(string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ValidationError = "Plese Enter Username and Password";
                return;
            }
            var user = _userService.GetUserByUsername(Username);
            //var user = _userService.Login(Username, Password);
            if (user != null && PasswordHelper.VerifyPassword(user.Password, Password))
            {
                var mainView = new MainView(user);
                Application.Current.MainWindow.Content = mainView;
            }
            else
            {
                ValidationError = "Invalid Credentials";
            }
        }

        [RelayCommand]
        private void GoToRegister()
        {
            Application.Current.MainWindow.Content = new RegisterView();
        }

    }
}
