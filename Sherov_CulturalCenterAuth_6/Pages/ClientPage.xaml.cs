using System.Windows.Controls;
using Sherov_CulturalCenterAuth_6.Models;

namespace Sherov_CulturalCenterAuth_6.Pages
{
    public partial class ClientPage : Page
    {
        public ClientPage(Users currentUser, string roleName)
        {
            InitializeComponent();

            if (currentUser == null)
            {
                tblWelcome.Text = "Добро пожаловать, Гость!";
                tblRoleInfo.Text = "Режим просмотра афиши и мероприятий.";
            }
            else
            {
                tblWelcome.Text = $"Добро пожаловать, {currentUser.LoginName}!";
                tblRoleInfo.Text = $"Раздел клиента | Ваша роль: {roleName}";
            }
        }
    }
}