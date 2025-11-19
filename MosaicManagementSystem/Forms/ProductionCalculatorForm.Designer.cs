namespace MosaicManagementSystem.Forms
{
    partial class ProductionCalculatorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbParameters = new System.Windows.Forms.GroupBox();
            this.lblDimensions = new System.Windows.Forms.Label();
            this.numHeight = new System.Windows.Forms.NumericUpDown();
            this.lblHeight = new System.Windows.Forms.Label();
            this.numWidth = new System.Windows.Forms.NumericUpDown();
            this.lblWidth = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.numRawMaterialAmount = new System.Windows.Forms.NumericUpDown();
            this.lblRawMaterial = new System.Windows.Forms.Label();
            this.cmbMaterialType = new System.Windows.Forms.ComboBox();
            this.lblMaterialType = new System.Windows.Forms.Label();
            this.cmbProductType = new System.Windows.Forms.ComboBox();
            this.lblProductType = new System.Windows.Forms.Label();
            this.gbResult = new System.Windows.Forms.GroupBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnShowDetails = new System.Windows.Forms.Button();
            this.gbParameters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRawMaterialAmount)).BeginInit();
            this.gbResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(180, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(261, 27);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Калькулятор производства";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbParameters
            // 
            this.gbParameters.BackColor = System.Drawing.Color.White;
            this.gbParameters.Controls.Add(this.lblDimensions);
            this.gbParameters.Controls.Add(this.numHeight);
            this.gbParameters.Controls.Add(this.lblHeight);
            this.gbParameters.Controls.Add(this.numWidth);
            this.gbParameters.Controls.Add(this.lblWidth);
            this.gbParameters.Controls.Add(this.lblUnit);
            this.gbParameters.Controls.Add(this.numRawMaterialAmount);
            this.gbParameters.Controls.Add(this.lblRawMaterial);
            this.gbParameters.Controls.Add(this.cmbMaterialType);
            this.gbParameters.Controls.Add(this.lblMaterialType);
            this.gbParameters.Controls.Add(this.cmbProductType);
            this.gbParameters.Controls.Add(this.lblProductType);
            this.gbParameters.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.gbParameters.Location = new System.Drawing.Point(30, 70);
            this.gbParameters.Name = "gbParameters";
            this.gbParameters.Size = new System.Drawing.Size(350, 320);
            this.gbParameters.TabIndex = 1;
            this.gbParameters.TabStop = false;
            this.gbParameters.Text = "Параметры производства";
            // 
            // lblDimensions
            // 
            this.lblDimensions.AutoSize = true;
            this.lblDimensions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.lblDimensions.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.lblDimensions.Location = new System.Drawing.Point(20, 174);
            this.lblDimensions.Name = "lblDimensions";
            this.lblDimensions.Size = new System.Drawing.Size(138, 16);
            this.lblDimensions.TabIndex = 11;
            this.lblDimensions.Text = "Размеры плитки (см):";
            // 
            // numHeight
            // 
            this.numHeight.DecimalPlaces = 1;
            this.numHeight.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.numHeight.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numHeight.Location = new System.Drawing.Point(136, 261);
            this.numHeight.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numHeight.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numHeight.Name = "numHeight";
            this.numHeight.Size = new System.Drawing.Size(80, 24);
            this.numHeight.TabIndex = 10;
            this.numHeight.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblHeight
            // 
            this.lblHeight.AutoSize = true;
            this.lblHeight.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblHeight.Location = new System.Drawing.Point(26, 263);
            this.lblHeight.Name = "lblHeight";
            this.lblHeight.Size = new System.Drawing.Size(54, 17);
            this.lblHeight.TabIndex = 9;
            this.lblHeight.Text = "Высота:";
            // 
            // numWidth
            // 
            this.numWidth.DecimalPlaces = 1;
            this.numWidth.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.numWidth.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numWidth.Location = new System.Drawing.Point(136, 223);
            this.numWidth.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numWidth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numWidth.Name = "numWidth";
            this.numWidth.Size = new System.Drawing.Size(80, 24);
            this.numWidth.TabIndex = 8;
            this.numWidth.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblWidth.Location = new System.Drawing.Point(26, 223);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(58, 17);
            this.lblWidth.TabIndex = 7;
            this.lblWidth.Text = "Ширина:";
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblUnit.Location = new System.Drawing.Point(280, 120);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(44, 17);
            this.lblUnit.TabIndex = 6;
            this.lblUnit.Text = "грамм";
            // 
            // numRawMaterialAmount
            // 
            this.numRawMaterialAmount.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.numRawMaterialAmount.Location = new System.Drawing.Point(150, 118);
            this.numRawMaterialAmount.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numRawMaterialAmount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRawMaterialAmount.Name = "numRawMaterialAmount";
            this.numRawMaterialAmount.Size = new System.Drawing.Size(120, 24);
            this.numRawMaterialAmount.TabIndex = 5;
            this.numRawMaterialAmount.ThousandsSeparator = true;
            this.numRawMaterialAmount.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // lblRawMaterial
            // 
            this.lblRawMaterial.AutoSize = true;
            this.lblRawMaterial.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblRawMaterial.Location = new System.Drawing.Point(20, 120);
            this.lblRawMaterial.Name = "lblRawMaterial";
            this.lblRawMaterial.Size = new System.Drawing.Size(117, 17);
            this.lblRawMaterial.TabIndex = 4;
            this.lblRawMaterial.Text = "Количество сырья:";
            // 
            // cmbMaterialType
            // 
            this.cmbMaterialType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaterialType.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.cmbMaterialType.FormattingEnabled = true;
            this.cmbMaterialType.Items.AddRange(new object[] {
            "Глина/сырье",
            "Краситель",
            "Глазурь",
            "Добавки"});
            this.cmbMaterialType.Location = new System.Drawing.Point(150, 77);
            this.cmbMaterialType.Name = "cmbMaterialType";
            this.cmbMaterialType.Size = new System.Drawing.Size(180, 25);
            this.cmbMaterialType.TabIndex = 3;
            // 
            // lblMaterialType
            // 
            this.lblMaterialType.AutoSize = true;
            this.lblMaterialType.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblMaterialType.Location = new System.Drawing.Point(20, 80);
            this.lblMaterialType.Name = "lblMaterialType";
            this.lblMaterialType.Size = new System.Drawing.Size(101, 17);
            this.lblMaterialType.TabIndex = 2;
            this.lblMaterialType.Text = "Тип материала:";
            // 
            // cmbProductType
            // 
            this.cmbProductType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductType.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.cmbProductType.FormattingEnabled = true;
            this.cmbProductType.Items.AddRange(new object[] {
            "Обычная плитка",
            "Мозаика",
            "Бордюр",
            "Декоративный элемент"});
            this.cmbProductType.Location = new System.Drawing.Point(150, 37);
            this.cmbProductType.Name = "cmbProductType";
            this.cmbProductType.Size = new System.Drawing.Size(180, 25);
            this.cmbProductType.TabIndex = 1;
            // 
            // lblProductType
            // 
            this.lblProductType.AutoSize = true;
            this.lblProductType.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblProductType.Location = new System.Drawing.Point(20, 40);
            this.lblProductType.Name = "lblProductType";
            this.lblProductType.Size = new System.Drawing.Size(103, 17);
            this.lblProductType.TabIndex = 0;
            this.lblProductType.Text = "Тип продукции:";
            // 
            // gbResult
            // 
            this.gbResult.BackColor = System.Drawing.Color.White;
            this.gbResult.Controls.Add(this.lblResult);
            this.gbResult.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.gbResult.Location = new System.Drawing.Point(400, 70);
            this.gbResult.Name = "gbResult";
            this.gbResult.Size = new System.Drawing.Size(250, 120);
            this.gbResult.TabIndex = 2;
            this.gbResult.TabStop = false;
            this.gbResult.Text = "Результат расчета";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.lblResult.Location = new System.Drawing.Point(20, 30);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(229, 19);
            this.lblResult.TabIndex = 0;
            this.lblResult.Text = "Результат будет отображен здесь";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(111)))), ((int)(((byte)(148)))));
            this.btnCalculate.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(400, 220);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(120, 40);
            this.btnCalculate.TabIndex = 3;
            this.btnCalculate.Text = "Рассчитать";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.LightGray;
            this.btnClear.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(530, 220);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 40);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnShowDetails
            // 
            this.btnShowDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.btnShowDetails.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.btnShowDetails.ForeColor = System.Drawing.Color.Black;
            this.btnShowDetails.Location = new System.Drawing.Point(400, 280);
            this.btnShowDetails.Name = "btnShowDetails";
            this.btnShowDetails.Size = new System.Drawing.Size(250, 35);
            this.btnShowDetails.TabIndex = 5;
            this.btnShowDetails.Text = "Показать детали расчета";
            this.btnShowDetails.UseVisualStyleBackColor = false;
            this.btnShowDetails.Click += new System.EventHandler(this.btnShowDetails_Click);
            // 
            // ProductionCalculatorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(684, 411);
            this.Controls.Add(this.btnShowDetails);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.gbResult);
            this.Controls.Add(this.gbParameters);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Comic Sans MS", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductionCalculatorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Калькулятор производства плитки - Мозаика";
            this.gbParameters.ResumeLayout(false);
            this.gbParameters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRawMaterialAmount)).EndInit();
            this.gbResult.ResumeLayout(false);
            this.gbResult.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbParameters;
        private System.Windows.Forms.Label lblDimensions;
        private System.Windows.Forms.NumericUpDown numHeight;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.NumericUpDown numWidth;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.NumericUpDown numRawMaterialAmount;
        private System.Windows.Forms.Label lblRawMaterial;
        private System.Windows.Forms.ComboBox cmbMaterialType;
        private System.Windows.Forms.Label lblMaterialType;
        private System.Windows.Forms.ComboBox cmbProductType;
        private System.Windows.Forms.Label lblProductType;
        private System.Windows.Forms.GroupBox gbResult;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnShowDetails;
    }
}