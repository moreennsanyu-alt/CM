using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Prism.Services.Dialogs;

namespace ClinicManager.Win.ViewModels
{
    public partial class LoginViewModel : ObservableValidator, IDialogAware
    {
        private readonly IAuthService _auth;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = LoginText.UserNameRequired)]
        [StringLength(50, MinimumLength = 3, ErrorMessage = LoginText.UserNameLength)]
        private string _userName = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = LoginText.PasswordRequired)]
        private string _password = "";

        [ObservableProperty]
        private string _statusMessage = "";

        public LoginViewModel(IAuthService auth)
        {
            _auth = auth;
            ErrorsChanged += (_, _) => OnPropertyChanged(nameof(PasswordError));
        }

        public string PasswordError =>
            GetErrors(nameof(Password)).FirstOrDefault()?.ErrorMessage;

        public string Title => LoginText.Title;

        public event Action<IDialogResult> RequestClose;

        [RelayCommand]
        private async Task LoginAsync()
        {
            StatusMessage = "";
            ValidateAllProperties();
            if (HasErrors) return;

            try
            {
                var result = await _auth.LoginAsync(UserName, Password);

                if (result == LoginResult.Success)
                    RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
                else
                    StatusMessage = LoginText.For(result);
            }
            catch (Exception)
            {
                StatusMessage = LoginText.For(LoginResult.Unknown);
            }
        }

        public bool CanCloseDialog() => true;
        public void OnDialogOpened(IDialogParameters parameters) { }
        public void OnDialogClosed() { }
    }
}
