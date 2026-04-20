namespace Praktika
{
    partial class MetodNyton
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.X0 = new System.Windows.Forms.TextBox();
            this.Grapfik = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.Raschet = new System.Windows.Forms.Button();
            this.Ned = new System.Windows.Forms.DataGridView();
            this.Protokol = new System.Windows.Forms.RichTextBox();
            this.podpis1 = new System.Windows.Forms.Label();
            this.podpis2 = new System.Windows.Forms.Label();
            this.podpis3 = new System.Windows.Forms.Label();
            this.podpis4 = new System.Windows.Forms.Label();
            this.podpis5 = new System.Windows.Forms.Label();
            this.Back2 = new System.Windows.Forms.Button();
            this.fx = new System.Windows.Forms.ComboBox();
            this.fotx = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.Grapfik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Ned)).BeginInit();
            this.SuspendLayout();
            // 
            // X0
            // 
            this.X0.Location = new System.Drawing.Point(576, 118);
            this.X0.Name = "X0";
            this.X0.Size = new System.Drawing.Size(131, 20);
            this.X0.TabIndex = 0;
            this.X0.TextChanged += new System.EventHandler(this.X0_TextChanged);
            // 
            // Grapfik
            // 
            chartArea1.Name = "ChartArea1";
            this.Grapfik.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.Grapfik.Legends.Add(legend1);
            this.Grapfik.Location = new System.Drawing.Point(12, 102);
            this.Grapfik.Name = "Grapfik";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.Grapfik.Series.Add(series1);
            this.Grapfik.Size = new System.Drawing.Size(309, 244);
            this.Grapfik.TabIndex = 3;
            this.Grapfik.Text = "chart1";
            this.Grapfik.Click += new System.EventHandler(this.Grapfik_Click);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(576, 274);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(131, 20);
            this.numericUpDown1.TabIndex = 4;
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Location = new System.Drawing.Point(576, 235);
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(131, 20);
            this.numericUpDown2.TabIndex = 5;
            this.numericUpDown2.ValueChanged += new System.EventHandler(this.numericUpDown2_ValueChanged);
            // 
            // Raschet
            // 
            this.Raschet.BackColor = System.Drawing.Color.Silver;
            this.Raschet.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Raschet.Location = new System.Drawing.Point(576, 300);
            this.Raschet.Name = "Raschet";
            this.Raschet.Size = new System.Drawing.Size(131, 46);
            this.Raschet.TabIndex = 6;
            this.Raschet.Text = "Рассчёт";
            this.Raschet.UseVisualStyleBackColor = false;
            // 
            // Ned
            // 
            this.Ned.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Ned.Location = new System.Drawing.Point(327, 102);
            this.Ned.Name = "Ned";
            this.Ned.Size = new System.Drawing.Size(238, 244);
            this.Ned.TabIndex = 7;
            this.Ned.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Ned_CellContentClick);
            // 
            // Protokol
            // 
            this.Protokol.Location = new System.Drawing.Point(12, 12);
            this.Protokol.Name = "Protokol";
            this.Protokol.Size = new System.Drawing.Size(309, 84);
            this.Protokol.TabIndex = 8;
            this.Protokol.Text = "";
            // 
            // podpis1
            // 
            this.podpis1.AutoSize = true;
            this.podpis1.Location = new System.Drawing.Point(573, 102);
            this.podpis1.Name = "podpis1";
            this.podpis1.Size = new System.Drawing.Size(20, 13);
            this.podpis1.TabIndex = 9;
            this.podpis1.Text = "X0";
            // 
            // podpis2
            // 
            this.podpis2.AutoSize = true;
            this.podpis2.Location = new System.Drawing.Point(571, 141);
            this.podpis2.Name = "podpis2";
            this.podpis2.Size = new System.Drawing.Size(21, 13);
            this.podpis2.TabIndex = 10;
            this.podpis2.Text = "f(x)";
            // 
            // podpis3
            // 
            this.podpis3.AutoSize = true;
            this.podpis3.Location = new System.Drawing.Point(571, 180);
            this.podpis3.Name = "podpis3";
            this.podpis3.Size = new System.Drawing.Size(23, 13);
            this.podpis3.TabIndex = 11;
            this.podpis3.Text = "f\'(x)";
            // 
            // podpis4
            // 
            this.podpis4.AutoSize = true;
            this.podpis4.Location = new System.Drawing.Point(573, 219);
            this.podpis4.Name = "podpis4";
            this.podpis4.Size = new System.Drawing.Size(63, 13);
            this.podpis4.TabIndex = 12;
            this.podpis4.Text = "Точность ε";
            // 
            // podpis5
            // 
            this.podpis5.AutoSize = true;
            this.podpis5.Location = new System.Drawing.Point(573, 258);
            this.podpis5.Name = "podpis5";
            this.podpis5.Size = new System.Drawing.Size(66, 13);
            this.podpis5.TabIndex = 13;
            this.podpis5.Text = "Макс. итер.";
            // 
            // Back2
            // 
            this.Back2.BackColor = System.Drawing.Color.Silver;
            this.Back2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Back2.Location = new System.Drawing.Point(576, 12);
            this.Back2.Name = "Back2";
            this.Back2.Size = new System.Drawing.Size(131, 41);
            this.Back2.TabIndex = 14;
            this.Back2.Text = "К выбору метода";
            this.Back2.UseVisualStyleBackColor = false;
            this.Back2.Click += new System.EventHandler(this.Back2_Click);
            // 
            // fx
            // 
            this.fx.FormattingEnabled = true;
            this.fx.Items.AddRange(new object[] {
            "x³ - 12x + 6",
            "x³ + 3x² - 24x + 10",
            "x³ - 3x² + 3",
            "x³ + 3x² - 3"});
            this.fx.Location = new System.Drawing.Point(576, 157);
            this.fx.Name = "fx";
            this.fx.Size = new System.Drawing.Size(131, 21);
            this.fx.TabIndex = 15;
            this.fx.SelectedIndexChanged += new System.EventHandler(this.fx_SelectedIndexChanged);
            // 
            // fotx
            // 
            this.fotx.FormattingEnabled = true;
            this.fotx.Items.AddRange(new object[] {
            "3x² - 12",
            "3x² + 6x - 24",
            "3x² - 6x",
            "3x² + 6x"});
            this.fotx.Location = new System.Drawing.Point(576, 195);
            this.fotx.Name = "fotx";
            this.fotx.Size = new System.Drawing.Size(131, 21);
            this.fotx.TabIndex = 16;
            this.fotx.SelectedIndexChanged += new System.EventHandler(this.fotx_SelectedIndexChanged);
            // 
            // MetodNyton
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(719, 358);
            this.Controls.Add(this.fotx);
            this.Controls.Add(this.fx);
            this.Controls.Add(this.Back2);
            this.Controls.Add(this.podpis5);
            this.Controls.Add(this.podpis4);
            this.Controls.Add(this.podpis3);
            this.Controls.Add(this.podpis2);
            this.Controls.Add(this.podpis1);
            this.Controls.Add(this.Protokol);
            this.Controls.Add(this.Ned);
            this.Controls.Add(this.Raschet);
            this.Controls.Add(this.numericUpDown2);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.Grapfik);
            this.Controls.Add(this.X0);
            this.Name = "MetodNyton";
            this.Text = "Метод Ньютона";
            ((System.ComponentModel.ISupportInitialize)(this.Grapfik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Ned)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox X0;
        private System.Windows.Forms.DataVisualization.Charting.Chart Grapfik;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
        private System.Windows.Forms.Button Raschet;
        private System.Windows.Forms.DataGridView Ned;
        private System.Windows.Forms.RichTextBox Protokol;
        private System.Windows.Forms.Label podpis1;
        private System.Windows.Forms.Label podpis2;
        private System.Windows.Forms.Label podpis3;
        private System.Windows.Forms.Label podpis4;
        private System.Windows.Forms.Label podpis5;
        private System.Windows.Forms.Button Back2;
        private System.Windows.Forms.ComboBox fx;
        private System.Windows.Forms.ComboBox fotx;
    }
}