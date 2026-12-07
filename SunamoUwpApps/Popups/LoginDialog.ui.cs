#nullable disable
namespace apps.Popups;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class LoginDialog
{
    private bool isContentLoaded;

    /// <summary>Builds the content of the control, only once.</summary>
    public void InitializeComponent()
    {
        if (isContentLoaded)
        {
            return;
        }
        isContentLoaded = true;
        BuildUi();
    }

    private Border border;
    private TextBox txtLogin;
    private PasswordBox txtHeslo;
    private CheckBox chbRememberLogin;
    private Button btnCloseDialog;
    private CheckBox chbAutoLogin;
    private Button btnLogin;
    private Button btnForgetPassword;
    private Button btnForgetLoginAndPassword;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        Name = "uc";
        txtLogin = new TextBox { Name = "txtLogin", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Text = "sunamo", PlaceholderText = "Login" };
        txtHeslo = new PasswordBox { Name = "txtHeslo", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Password = "1Pompinka5*", PlaceholderText = "Password" };
        chbRememberLogin = new CheckBox { Name = "chbRememberLogin", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Content = "Remember login" };
        XUidResources.Apply(chbRememberLogin, "chbRememberLogin");

        btnCloseDialog = new Button { Name = "btnCloseDialog", HorizontalContentAlignment = HorizontalAlignment.Left, HorizontalAlignment = HorizontalAlignment.Center, Content = "Zavřít dialog" };
        btnCloseDialog.Click += btnCloseDialog_Click;
        XUidResources.Apply(btnCloseDialog, "btnCloseDialog");

        chbAutoLogin = new CheckBox { Name = "chbAutoLogin", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Content = "Auto login" };
        XUidResources.Apply(chbAutoLogin, "chbAutoLogin");

        btnLogin = new Button { Name = "btnLogin", HorizontalContentAlignment = HorizontalAlignment.Left, HorizontalAlignment = HorizontalAlignment.Center, Content = "Přihlásit" };
        btnLogin.Click += btnLogin_Click;
        XUidResources.Apply(btnLogin, "btnLogin");

        btnForgetPassword = new Button { Name = "btnForgetPassword", HorizontalContentAlignment = HorizontalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, Content = "Zapomenout heslo", FontSize = 15 };
        btnForgetPassword.Click += btnForgetPassword_Click;
        XUidResources.Apply(btnForgetPassword, "btnForgetPassword");

        btnForgetLoginAndPassword = new Button { Name = "btnForgetLoginAndPassword", HorizontalContentAlignment = HorizontalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, Content = "Zapomenout login i heslo" };
        btnForgetLoginAndPassword.Click += btnForgetLoginAndPassword_Click;
        XUidResources.Apply(btnForgetLoginAndPassword, "btnForgetLoginAndPassword");

        var root = new Grid();
        Rows(root, Auto, Auto, Auto, Auto, Auto);
        Columns(root, Star(), Star());
        Place(root, txtLogin, 0);
        Place(root, txtHeslo, 1);
        Place(root, chbRememberLogin, 2);
        Place(root, btnCloseDialog, 0, 1);
        Place(root, chbAutoLogin, 2, 2);
        Place(root, btnLogin, 1, 1);
        Place(root, btnForgetPassword, 3, 0, 2);
        Place(root, btnForgetLoginAndPassword, 4, 0, 2);

        border = new Border { Name = "border", Background = new SolidColorBrush(Microsoft.UI.Colors.White), BorderThickness = new Thickness(2), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Child = root };
        Content = border;
    }
}
