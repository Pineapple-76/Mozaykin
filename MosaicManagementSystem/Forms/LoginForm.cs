using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MosaicManagementSystem.Data;
using MosaicManagementSystem.Models;
using MosaicManagementSystem.Enums;

namespace MosaicManagementSystem.Forms
{
    public partial class LoginForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        public User CurrentUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // В реальной системе здесь проверка из БД
            if (txtUsername.Text == "admin" && txtPassword.Text == "admin")
            {
                CurrentUser = new User
                {
                    Username = "admin",
                    Role = UserRole.Administrator
                };
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else if (txtUsername.Text == "manager" && txtPassword.Text == "manager")
            {
                CurrentUser = new User
                {
                    Username = "manager",
                    Role = UserRole.Manager
                };
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else if (txtUsername.Text == "master" && txtPassword.Text == "master")
            {
                CurrentUser = new User
                {
                    Username = "master",
                    Role = UserRole.Master
                };
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else if (txtUsername.Text == "partner" && txtPassword.Text == "partner")
            {
                CurrentUser = new User
                {
                    Username = "partner",
                    Role = UserRole.Partner
                };
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Установка иконки через код (если нужно)
            // this.Icon = Properties.Resources.YourIcon;
        }
    }
}