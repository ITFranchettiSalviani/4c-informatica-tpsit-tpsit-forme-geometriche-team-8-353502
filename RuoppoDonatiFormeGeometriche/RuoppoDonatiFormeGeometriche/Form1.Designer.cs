namespace RuoppoDonatiFormeGeometriche
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbFigura = new ComboBox();
            txtMisura = new TextBox();
            btnCalcola = new Button();
            lblPerimetro = new Label();
            lblArea = new Label();
            lblFigura = new Label();
            lblMisura = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // cmbFigura
            // 
            cmbFigura.FormattingEnabled = true;
            cmbFigura.Items.AddRange(new object[] { "Quadrato", "Cerchio", "Triangolo Equilatero", "Esagono Regolare" });
            cmbFigura.Location = new Point(275, 177);
            cmbFigura.Name = "cmbFigura";
            cmbFigura.Size = new Size(151, 28);
            cmbFigura.TabIndex = 0;
            // 
            // txtMisura
            // 
            txtMisura.Location = new Point(586, 178);
            txtMisura.Name = "txtMisura";
            txtMisura.Size = new Size(125, 27);
            txtMisura.TabIndex = 1;
            // 
            // btnCalcola
            // 
            btnCalcola.Location = new Point(451, 284);
            btnCalcola.Name = "btnCalcola";
            btnCalcola.Size = new Size(94, 29);
            btnCalcola.TabIndex = 2;
            btnCalcola.Text = "Calcola";
            btnCalcola.UseVisualStyleBackColor = true;
            btnCalcola.Click += btnCalcola_Click;
            // 
            // lblPerimetro
            // 
            lblPerimetro.AutoSize = true;
            lblPerimetro.Location = new Point(578, 391);
            lblPerimetro.Name = "lblPerimetro";
            lblPerimetro.Size = new Size(133, 20);
            lblPerimetro.TabIndex = 3;
            lblPerimetro.Text = "risultato perimetro";
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Location = new Point(310, 391);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(96, 20);
            lblArea.TabIndex = 4;
            lblArea.Text = "risultato area";
            // 
            // lblFigura
            // 
            lblFigura.AutoSize = true;
            lblFigura.Location = new Point(310, 132);
            lblFigura.Name = "lblFigura";
            lblFigura.Size = new Size(53, 20);
            lblFigura.TabIndex = 5;
            lblFigura.Text = "Figura:";
            // 
            // lblMisura
            // 
            lblMisura.AutoSize = true;
            lblMisura.Location = new Point(619, 132);
            lblMisura.Name = "lblMisura";
            lblMisura.Size = new Size(56, 20);
            lblMisura.TabIndex = 6;
            lblMisura.Text = "Misura:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = Color.Purple;
            label1.Location = new Point(255, 25);
            label1.Name = "label1";
            label1.Size = new Size(496, 37);
            label1.TabIndex = 7;
            label1.Text = "CALCOLATORE FORME GEOMETRICHE\r\n";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1062, 649);
            Controls.Add(label1);
            Controls.Add(lblMisura);
            Controls.Add(lblFigura);
            Controls.Add(lblArea);
            Controls.Add(lblPerimetro);
            Controls.Add(btnCalcola);
            Controls.Add(txtMisura);
            Controls.Add(cmbFigura);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbFigura;
        private TextBox txtMisura;
        private Button btnCalcola;
        private Label lblPerimetro;
        private Label lblArea;
        private Label lblFigura;
        private Label lblMisura;
        private Label label1;
    }
}
