using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShoesApp
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (LoginForm loginForm = new LoginForm())
                {
                    Application.Run(loginForm);

                    if (loginForm.isLogin)
                    {
                        if (loginForm.currentUser != null)
                        {
                            using (UserForm userForm = new UserForm(loginForm.currentUser))
                            {
                                Application.Run(userForm);

                                if (userForm.WasLogoutClicked)
                                {
                                    continue;
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        else
                        {
                            using (UserForm userForm = new UserForm())
                            {
                                Application.Run(userForm);
                                if (userForm.WasLogoutClicked)
                                {
                                    continue;
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }

            Application.Exit();
        }
    }
}
