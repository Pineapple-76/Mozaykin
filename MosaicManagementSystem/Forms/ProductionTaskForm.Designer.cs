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
    partial class ProductionTaskForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtTaskNumber;
        private ComboBox cmbOrder;
        private ComboBox cmbProduct;
        private ComboBox cmbMaster;
        private ComboBox cmbStatus;
        private ComboBox cmbPriority;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Button btnSave;
        private Button btnCancel;
        private Label lblTaskNumber;
        private Label lblOrder;
        private Label lblProduct;
        private Label lblMaster;
        private Label lblStatus;
        private Label lblPriority;
        private Label lblStartDate;
        private Label lblEndDate;
        private Panel panelMain;
        private Panel panelButtons;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductionTaskForm));
            this.SuspendLayout();
            // 
            // ProductionTaskForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ProductionTaskForm";
            this.ResumeLayout(false);

        }

        private void CreateLabelAndTextBox(string labelText, TextBox textBox, ref int yPos)
        {
            Label label = new Label();
            label.Text = labelText;
            label.Location = new Point(20, yPos);
            label.Size = new Size(150, 20);
            label.Font = new Font("Comic Sans MS", 9F);

            textBox.Location = new Point(180, yPos);
            textBox.Size = new Size(280, 24);
            textBox.Font = new Font("Comic Sans MS", 9F);

            this.panelMain.Controls.Add(label);
            this.panelMain.Controls.Add(textBox);

            yPos += 35;
        }

        private void CreateLabelAndComboBox(string labelText, ComboBox comboBox, ref int yPos)
        {
            CreateLabelAndComboBox(labelText, comboBox, new string[] { }, ref yPos);
        }

        private void CreateLabelAndComboBox(string labelText, ComboBox comboBox, string[] items, ref int yPos)
        {
            Label label = new Label();
            label.Text = labelText;
            label.Location = new Point(20, yPos);
            label.Size = new Size(150, 20);
            label.Font = new Font("Comic Sans MS", 9F);

            comboBox.Location = new Point(180, yPos);
            comboBox.Size = new Size(280, 27);
            comboBox.Font = new Font("Comic Sans MS", 9F);
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            if (items.Length > 0)
                comboBox.Items.AddRange(items);

            this.panelMain.Controls.Add(label);
            this.panelMain.Controls.Add(comboBox);

            yPos += 35;
        }
    }
}