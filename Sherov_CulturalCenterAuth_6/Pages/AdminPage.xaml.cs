using System.Windows.Controls;
using Sherov_CulturalCenterAuth_6.Models;

namespace Sherov_CulturalCenterAuth_6.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage(Users currentUser, string roleName)
        {
            InitializeComponent();

            tblAdminWelcome.Text = $"Панель администратора — {currentUser.LoginName}";
            tblAdminDetails.Text = $"Роль: {roleName} | ID пользователя: {currentUser.UserID}";
        }
    }
}