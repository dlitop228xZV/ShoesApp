using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Linq;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShoesApp
{
    public partial class LoginForm : Form
    {
        private static ShoesDataClassesDataContext ctxUsers;

        public bool isLogin = false;
        public Users currentUser = null;

        public LoginForm()
        {
            InitializeComponent();

        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if (UsernameTB.Text != string.Empty && passwordTB.Text != string.Empty)
            {
                try
                {
                    ctxUsers = new ShoesDataClassesDataContext(
                        Properties.Settings.Default.ShoeStoreConnectionString);

                    Table<Users> table = ctxUsers.GetTable<Users>();

                    foreach (Users user in table)
                    {
                        if (UsernameTB.Text == user.Login &&
                            passwordTB.Text == user.PasswordHash)
                        {
                            isLogin = true;
                            currentUser = user;
                            this.Close();
                            return;
                        }
                    }

                    errorLabel.Visible = true;
                    errorLabel.Text = "Неверный логин или пароль";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                errorLabel.Visible = true;
                errorLabel.Text = "Логин и пароль не могут быть пустыми!";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            isLogin = true;
            currentUser = null;
            this.Close();
        }
    }
}
