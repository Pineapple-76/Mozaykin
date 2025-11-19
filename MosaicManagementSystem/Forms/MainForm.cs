using MosaicManagementSystem.Enums;
using MosaicManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MosaicManagementSystem.Forms
{
    public partial class MainForm : Form
    {
        public User CurrentUser { get; set; }

        public MainForm(User user)
        {
            CurrentUser = user;
            InitializeComponent();
            ApplyStyles();
            SetupPermissions();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.White;
            this.Font = new Font("Comic Sans MS", 10);
            this.Text = "Учёт партнёров, заявок и производственных процессов - Мозаика";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void SetupPermissions()
        {
            switch (CurrentUser.Role)
            {
                case UserRole.Administrator:
                    break;
                case UserRole.Manager:
                    btnEmployees.Enabled = false;
                    break;
                case UserRole.Master:
                    btnPartners.Enabled = false;
                    btnOrders.Enabled = false;
                    btnSuppliers.Enabled = false;
                    btnEmployees.Enabled = false;
                    break;
                case UserRole.Partner:
                    btnPartners.Enabled = false;
                    btnMaterials.Enabled = false;
                    btnProduction.Enabled = false;
                    btnSuppliers.Enabled = false;
                    btnEmployees.Enabled = false;
                    btnReports.Enabled = false;
                    break;
            }

            lblUserInfo.Text = $"{CurrentUser.Username} ({CurrentUser.Role})";
        }

        private void btnPartners_Click(object sender, EventArgs e)
        {
            PartnersForm form = new PartnersForm();
            form.ShowDialog();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            OrdersForm form = new OrdersForm();
            form.ShowDialog();
        }

        private void btnMaterials_Click(object sender, EventArgs e)
        {
            MaterialsForm form = new MaterialsForm();
            form.ShowDialog();
        }

        private void btnProduction_Click(object sender, EventArgs e)
        {
            ProductionForm form = new ProductionForm();
            form.ShowDialog();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            SuppliersForm form = new SuppliersForm();
            form.ShowDialog();
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            EmployeesForm form = new EmployeesForm();
            form.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportsForm form = new ReportsForm();
            form.ShowDialog();
        }

        private void btnCalculator_Click(object sender, EventArgs e)
        {
            ProductionCalculatorForm form = new ProductionCalculatorForm();
            form.ShowDialog();
        }
    }
}