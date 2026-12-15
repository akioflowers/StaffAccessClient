using System.Windows;
using System.Net.Http.Json;
namespace StaffAccessClient;
public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();
    private async void Info_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            using var response = await ApiClient.Client.GetAsync("api/company/info");
            ResultText.Text = $"HTTP {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}";
        }
        catch (Exception ex) { ResultText.Text = ex.Message; }
    }
    private async void Employees_Click(object sender, RoutedEventArgs e)
    {
        EmployeesGrid.ItemsSource = null;
        try
        {
            using var response = await ApiClient.Client.GetAsync("api/company/employees");
            ResultText.Text = $"HTTP {(int)response.StatusCode}";
            if (!response.IsSuccessStatusCode) return;
            var employees = await response.Content.ReadFromJsonAsync<List<Employee>>();
            EmployeesGrid.ItemsSource = employees;
            ResultText.Text += $" — загружено {employees?.Count ?? 0} сотрудников";
        }
        catch (Exception ex) { ResultText.Text = ex.Message; }
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        ApiClient.Client.DefaultRequestHeaders.Authorization = null;

        new LoginWindow().Show();
        Close();
    }

}
