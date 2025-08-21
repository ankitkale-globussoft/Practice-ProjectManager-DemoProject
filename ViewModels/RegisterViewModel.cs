using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Practice_ProjectManager.Data;
using Practice_ProjectManager.Helpers;
using Practice_ProjectManager.Services;
using Practice_ProjectManager.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Practice_ProjectManager.ViewModels
{
    public partial class RegisterViewModel : ObservableObject/*, INotifyDataErrorInfo*/
    {
        /*private readonly Dictionary<string, List<string>> _errors = new();

        public bool HasErrors => _errors.Any();

        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

        public System.Collections.IEnumerable GetErrors(string propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                return null;

            return _errors.ContainsKey(propertyName) ? _errors[propertyName] : null;
        }

        private void AddError(string propertyName, string error)
        {
            if (!_errors.ContainsKey(propertyName))
                _errors[propertyName] = new List<string>();
            if (!_errors[propertyName].Contains(error))
            {
                _errors[propertyName].Add(error);
                OnErrorsChanged(propertyName);
            }
        }

        private void ClearErrors(string propertyName)
        {
            if (_errors.ContainsKey(propertyName))
            {
                _errors.Remove(propertyName);
                OnErrorsChanged(propertyName);
            }
        }*/

        //private void OnErrorsChanged(string propertyName) => ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));

        [ObservableProperty]
        private string username;
        /*partial void OnUsernameChanged(string value)
        {
            ClearErrors(nameof(Username));

            if (string.IsNullOrWhiteSpace(value))
                AddError(nameof(Username), "Username is required.");
            else if (value.Length < 3)
                AddError(nameof(Username), "Username must be at least 3 characters.");
        }*/

        [ObservableProperty]
        private string password;

        /*partial void OnPasswordChanged(string value)
        {
            ClearErrors(nameof(Password));

            if (string.IsNullOrWhiteSpace(value))
                AddError(nameof(Password), "Password is required.");
            else if (value.Length < 5)
                AddError(nameof(Password), "Password must be at least 5 characters.");
        }*/

        [ObservableProperty]
        private string selectedRole;

        /*partial void OnSelectedRoleChanged(string value)
        {
            ClearErrors(nameof(SelectedRole));

            if (string.IsNullOrWhiteSpace(value))
                AddError(nameof(SelectedRole), "Please select a role.");
        }*/

        [ObservableProperty]
        private string usernameError;

        [ObservableProperty]
        private string passwordError;

        [ObservableProperty]
        private string roleError;


        public ObservableCollection<string> Roles { get; } = new() { "Developer", "Tester", "Reviewer" };

        private readonly UserService _userService;

        public RegisterViewModel()
        {
            _userService = new UserService(new AppDbContext());
        }

        [RelayCommand]
        private void Register()
        {
            UsernameError = PasswordError = RoleError = string.Empty;

            bool isValid = true;

            if (string.IsNullOrWhiteSpace(Username))
            {
                UsernameError = "Username is required.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                PasswordError = "Password is required.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(SelectedRole))
            {
                RoleError = "Please select a role.";
                isValid = false;
            }

            if (!isValid)
                return;

            var hashedPassword = PasswordHelper.HashPassword(Password);

            var success = _userService.RegisterUser(Username, hashedPassword, SelectedRole);
            // var success = _userService.RegisterUser(Username, Password, SelectedRole);

            if (success)
            {
                MessageBox.Show("Registration successful! You can now log in.");
                Application.Current.MainWindow.Content = new LoginView();
            }
            else
            {
                MessageBox.Show("User already exists.");
            }
        }

        [RelayCommand]
        private void GoToLogin()
        {
            Application.Current.MainWindow.Content = new LoginView();
        }
    }
}
