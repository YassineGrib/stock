Imports System.Windows
Imports System.Windows.Input

Namespace ViewModels
    Public Class LoginViewModel
        Inherits ViewModelBase

        Private _username As String
        Public Property Username As String
            Get
                Return _username
            End Get
            Set(value As String)
                SetProperty(_username, value)
                DirectCast(LoginCommand, RelayCommand).RaiseCanExecuteChanged()
            End Set
        End Property

        Private _password As String
        Public Property Password As String
            Get
                Return _password
            End Get
            Set(value As String)
                SetProperty(_password, value)
                DirectCast(LoginCommand, RelayCommand).RaiseCanExecuteChanged()
            End Set
        End Property

        Public ReadOnly Property LoginCommand As ICommand

        Public Sub New()
            LoginCommand = New RelayCommand(AddressOf Login, AddressOf CanLogin)
        End Sub

        Private Function CanLogin(parameter As Object) As Boolean
            Return Not String.IsNullOrWhiteSpace(Username) ' Password check might be separate due to security
        End Function

        Private Sub Login(parameter As Object)
            ' Placeholder for actual login logic
            MessageBox.Show($"محاولة تسجيل الدخول للمستخدم: {Username}", "تسجيل الدخول", MessageBoxButton.OK, MessageBoxImage.Information)
        End Sub

    End Class
End Namespace
