using System.Windows;
using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace StaffAccessClient;

public partial class LoginWindow : Window
{
    public LoginWindow() => InitializeComponent();

    private async void Login_Click(object sender, RoutedEventArgs e)
    {
        ApiClient.Client.DefaultRequestHeaders.Authorization = null;

        var user = new
        {
            Login = LoginBox.Text,
            Password = PasswordBox.Password
        };

        try
        {
            var response = await ApiClient.Client.PostAsJsonAsync(
                "api/auth/login", user);

            if (!response.IsSuccessStatusCode)
            {
                ResultText.Text = "Неверный логин или пароль";
                return;
            }

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<string>>();

            if (result?.Success != true || string.IsNullOrWhiteSpace(result.Data))
            {
                ResultText.Text = "Не удалось получить токен";
                return;
            }

            ApiClient.Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", result.Data);

            new MainWindow().Show();
            Close();
        }
        catch (Exception ex)
        {
            ResultText.Text = "Ошибка подключения к серверу: " + ex.Message;
        }
    }
}
