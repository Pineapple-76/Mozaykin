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
    partial class MaterialEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtName;
        private TextBox txtType;
        private NumericUpDown numPackQuantity;
        private TextBox txtUnit;
        private NumericUpDown numPrice;
        private NumericUpDown numStockQuantity;
        private NumericUpDown numMinQuantity;
        private ComboBox cmbSupplier;
        private Button btnSave;
        private Button btnCancel;
        private Label lblName;
        private Label lblType;
        private Label lblPackQuantity;
        private Label lblUnit;
        private Label lblPrice;
        private Label lblStockQuantity;
        private Label lblMinQuantity;
        private Label lblSupplier;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaterialEditForm));
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtType = new System.Windows.Forms.TextBox();
            this.numPackQuantity = new System.Windows.Forms.NumericUpDown();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.numStockQuantity = new System.Windows.Forms.NumericUpDown();
            this.numMinQuantity = new System.Windows.Forms.NumericUpDown();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblPackQuantity = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblStockQuantity = new System.Windows.Forms.Label();
            this.lblMinQuantity = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.numPackQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinQuantity)).BeginInit();
            this.panelMain.SuspendLayout();
            this.panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(0, 0);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(100, 20);
            this.txtName.TabIndex = 0;
            // 
            // txtType
            // 
            this.txtType.Location = new System.Drawing.Point(0, 0);
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(100, 20);
            this.txtType.TabIndex = 0;
            // 
            // numPackQuantity
            // 
            this.numPackQuantity.Location = new System.Drawing.Point(0, 0);
            this.numPackQuantity.Name = "numPackQuantity";
            this.numPackQuantity.Size = new System.Drawing.Size(120, 20);
            this.numPackQuantity.TabIndex = 0;
            // 
            // txtUnit
            // 
            this.txtUnit.Location = new System.Drawing.Point(0, 0);
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(100, 20);
            this.txtUnit.TabIndex = 0;
            // 
            // numPrice
            // 
            this.numPrice.Location = new System.Drawing.Point(0, 0);
            this.numPrice.Name = "numPrice";
            this.numPrice.Size = new System.Drawing.Size(120, 20);
            this.numPrice.TabIndex = 0;
            // 
            // numStockQuantity
            // 
            this.numStockQuantity.Location = new System.Drawing.Point(0, 0);
            this.numStockQuantity.Name = "numStockQuantity";
            this.numStockQuantity.Size = new System.Drawing.Size(120, 20);
            this.numStockQuantity.TabIndex = 0;
            // 
            // numMinQuantity
            // 
            this.numMinQuantity.Location = new System.Drawing.Point(0, 0);
            this.numMinQuantity.Name = "numMinQuantity";
            this.numMinQuantity.Size = new System.Drawing.Size(120, 20);
            this.numMinQuantity.TabIndex = 0;
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.cmbSupplier.Location = new System.Drawing.Point(180, 20);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(280, 25);
            this.cmbSupplier.TabIndex = 1;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(111)))), ((int)(((byte)(148)))));
            this.btnSave.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(150, 15);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(111)))), ((int)(((byte)(148)))));
            this.btnCancel.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(260, 15);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(0, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(100, 23);
            this.lblName.TabIndex = 0;
            // 
            // lblType
            // 
            this.lblType.Location = new System.Drawing.Point(0, 0);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(100, 23);
            this.lblType.TabIndex = 0;
            // 
            // lblPackQuantity
            // 
            this.lblPackQuantity.Location = new System.Drawing.Point(0, 0);
            this.lblPackQuantity.Name = "lblPackQuantity";
            this.lblPackQuantity.Size = new System.Drawing.Size(100, 23);
            this.lblPackQuantity.TabIndex = 0;
            // 
            // lblUnit
            // 
            this.lblUnit.Location = new System.Drawing.Point(0, 0);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(100, 23);
            this.lblUnit.TabIndex = 0;
            // 
            // lblPrice
            // 
            this.lblPrice.Location = new System.Drawing.Point(0, 0);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(100, 23);
            this.lblPrice.TabIndex = 0;
            // 
            // lblStockQuantity
            // 
            this.lblStockQuantity.Location = new System.Drawing.Point(0, 0);
            this.lblStockQuantity.Name = "lblStockQuantity";
            this.lblStockQuantity.Size = new System.Drawing.Size(100, 23);
            this.lblStockQuantity.TabIndex = 0;
            // 
            // lblMinQuantity
            // 
            this.lblMinQuantity.Location = new System.Drawing.Point(0, 0);
            this.lblMinQuantity.Name = "lblMinQuantity";
            this.lblMinQuantity.Size = new System.Drawing.Size(100, 23);
            this.lblMinQuantity.TabIndex = 0;
            // 
            // lblSupplier
            // 
            this.lblSupplier.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblSupplier.Location = new System.Drawing.Point(20, 20);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(150, 20);
            this.lblSupplier.TabIndex = 0;
            this.lblSupplier.Text = "Поставщик:";
            // 
            // panelMain
            // 
            this.panelMain.AutoScroll = true;
            this.panelMain.Controls.Add(this.lblSupplier);
            this.panelMain.Controls.Add(this.cmbSupplier);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(500, 440);
            this.panelMain.TabIndex = 0;
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.panelButtons.Controls.Add(this.pictureBox1);
            this.panelButtons.Controls.Add(this.btnSave);
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 440);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(10);
            this.panelButtons.Size = new System.Drawing.Size(500, 60);
            this.panelButtons.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::MosaicManagementSystem.Properties.Resources.logo1;
            this.pictureBox1.Location = new System.Drawing.Point(13, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(47, 44);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // MaterialEditForm
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(500, 500);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelButtons);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MaterialEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Добавление материала";
            ((System.ComponentModel.ISupportInitialize)(this.numPackQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinQuantity)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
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

        private void CreateLabelAndNumeric(string labelText, NumericUpDown numeric, decimal min, decimal max, ref int yPos)
        {
            CreateLabelAndNumeric(labelText, numeric, min, max, 1, ref yPos);
        }

        private PictureBox pictureBox1;

        private void CreateLabelAndNumeric(string labelText, NumericUpDown numeric, decimal min, decimal max, decimal increment, ref int yPos)
        {
            Label label = new Label();
            label.Text = labelText;
            label.Location = new Point(20, yPos);
            label.Size = new Size(150, 20);
            label.Font = new Font("Comic Sans MS", 9F);

            numeric.Location = new Point(180, yPos);
            numeric.Size = new Size(280, 24);
            numeric.Font = new Font("Comic Sans MS", 9F);
            numeric.Minimum = min;
            numeric.Maximum = max;
            numeric.Increment = increment;
            numeric.DecimalPlaces = 2;

            this.panelMain.Controls.Add(label);
            this.panelMain.Controls.Add(numeric);

            yPos += 35;
        }
    }
}