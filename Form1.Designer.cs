namespace CalculadoraPOO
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtVisor = new TextBox();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnSoma = new Button();
            btnSubt = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btnMult = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btnDiv = new Button();
            btnLimpar = new Button();
            btnIgual = new Button();
            btn0 = new Button();
            lblExpressao = new Label();
            SuspendLayout();
            // 
            // txtVisor
            // 
            txtVisor.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtVisor.BackColor = Color.Lavender;
            txtVisor.CharacterCasing = CharacterCasing.Lower;
            txtVisor.Font = new Font("Calibri", 25F);
            txtVisor.Location = new Point(13, 51);
            txtVisor.Margin = new Padding(4);
            txtVisor.Name = "txtVisor";
            txtVisor.PlaceholderText = "0";
            txtVisor.ReadOnly = true;
            txtVisor.RightToLeft = RightToLeft.No;
            txtVisor.Size = new Size(318, 48);
            txtVisor.TabIndex = 1;
            txtVisor.Text = "0";
            txtVisor.TextAlign = HorizontalAlignment.Right;
            txtVisor.WordWrap = false;
            // 
            // btn7
            // 
            btn7.BackColor = Color.LightSteelBlue;
            btn7.FlatAppearance.BorderSize = 0;
            btn7.FlatAppearance.MouseDownBackColor = SystemColors.GradientActiveCaption;
            btn7.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btn7.FlatStyle = FlatStyle.Flat;
            btn7.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btn7.Location = new Point(13, 106);
            btn7.Name = "btn7";
            btn7.Size = new Size(75, 75);
            btn7.TabIndex = 1;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += BotoesNumeros_Click;
            // 
            // btn8
            // 
            btn8.BackColor = Color.LightSteelBlue;
            btn8.FlatAppearance.BorderSize = 0;
            btn8.FlatAppearance.MouseDownBackColor = SystemColors.GradientActiveCaption;
            btn8.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btn8.FlatStyle = FlatStyle.Flat;
            btn8.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btn8.Location = new Point(94, 106);
            btn8.Name = "btn8";
            btn8.Size = new Size(75, 75);
            btn8.TabIndex = 2;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += BotoesNumeros_Click;
            // 
            // btn9
            // 
            btn9.BackColor = Color.LightSteelBlue;
            btn9.FlatAppearance.BorderSize = 0;
            btn9.FlatAppearance.MouseDownBackColor = SystemColors.GradientActiveCaption;
            btn9.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btn9.FlatStyle = FlatStyle.Flat;
            btn9.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btn9.Location = new Point(175, 106);
            btn9.Name = "btn9";
            btn9.Size = new Size(75, 75);
            btn9.TabIndex = 3;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += BotoesNumeros_Click;
            // 
            // btnSoma
            // 
            btnSoma.BackColor = Color.LightSteelBlue;
            btnSoma.FlatAppearance.BorderSize = 0;
            btnSoma.FlatAppearance.MouseDownBackColor = Color.LightBlue;
            btnSoma.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btnSoma.FlatStyle = FlatStyle.Flat;
            btnSoma.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btnSoma.Location = new Point(256, 106);
            btnSoma.Name = "btnSoma";
            btnSoma.Size = new Size(75, 75);
            btnSoma.TabIndex = 4;
            btnSoma.Text = "+";
            btnSoma.UseVisualStyleBackColor = false;
            btnSoma.Click += BotoesOperacao_Click;
            // 
            // btnSubt
            // 
            btnSubt.BackColor = Color.LightSteelBlue;
            btnSubt.FlatAppearance.BorderSize = 0;
            btnSubt.FlatAppearance.MouseDownBackColor = Color.LightBlue;
            btnSubt.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btnSubt.FlatStyle = FlatStyle.Flat;
            btnSubt.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btnSubt.Location = new Point(256, 187);
            btnSubt.Name = "btnSubt";
            btnSubt.Size = new Size(75, 75);
            btnSubt.TabIndex = 8;
            btnSubt.Text = "-";
            btnSubt.UseVisualStyleBackColor = false;
            btnSubt.Click += BotoesOperacao_Click;
            // 
            // btn6
            // 
            btn6.BackColor = Color.LightSteelBlue;
            btn6.FlatAppearance.BorderSize = 0;
            btn6.FlatAppearance.MouseDownBackColor = SystemColors.GradientActiveCaption;
            btn6.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btn6.FlatStyle = FlatStyle.Flat;
            btn6.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btn6.Location = new Point(175, 187);
            btn6.Name = "btn6";
            btn6.Size = new Size(75, 75);
            btn6.TabIndex = 7;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += BotoesNumeros_Click;
            // 
            // btn5
            // 
            btn5.BackColor = Color.LightSteelBlue;
            btn5.FlatAppearance.BorderSize = 0;
            btn5.FlatAppearance.MouseDownBackColor = SystemColors.GradientActiveCaption;
            btn5.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btn5.FlatStyle = FlatStyle.Flat;
            btn5.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btn5.Location = new Point(94, 187);
            btn5.Name = "btn5";
            btn5.Size = new Size(75, 75);
            btn5.TabIndex = 6;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += BotoesNumeros_Click;
            // 
            // btn4
            // 
            btn4.BackColor = Color.LightSteelBlue;
            btn4.FlatAppearance.BorderSize = 0;
            btn4.FlatAppearance.MouseDownBackColor = SystemColors.GradientActiveCaption;
            btn4.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btn4.FlatStyle = FlatStyle.Flat;
            btn4.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btn4.Location = new Point(13, 187);
            btn4.Name = "btn4";
            btn4.Size = new Size(75, 75);
            btn4.TabIndex = 5;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += BotoesNumeros_Click;
            // 
            // btnMult
            // 
            btnMult.BackColor = Color.LightSteelBlue;
            btnMult.FlatAppearance.BorderSize = 0;
            btnMult.FlatAppearance.MouseDownBackColor = Color.LightBlue;
            btnMult.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btnMult.FlatStyle = FlatStyle.Flat;
            btnMult.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btnMult.Location = new Point(256, 268);
            btnMult.Name = "btnMult";
            btnMult.Size = new Size(75, 75);
            btnMult.TabIndex = 12;
            btnMult.Text = "*";
            btnMult.UseVisualStyleBackColor = false;
            btnMult.Click += BotoesOperacao_Click;
            // 
            // btn3
            // 
            btn3.BackColor = Color.LightSteelBlue;
            btn3.FlatAppearance.BorderSize = 0;
            btn3.FlatAppearance.MouseDownBackColor = SystemColors.GradientActiveCaption;
            btn3.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btn3.FlatStyle = FlatStyle.Flat;
            btn3.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btn3.Location = new Point(175, 268);
            btn3.Name = "btn3";
            btn3.Size = new Size(75, 75);
            btn3.TabIndex = 11;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += BotoesNumeros_Click;
            // 
            // btn2
            // 
            btn2.BackColor = Color.LightSteelBlue;
            btn2.FlatAppearance.BorderSize = 0;
            btn2.FlatAppearance.MouseDownBackColor = SystemColors.GradientActiveCaption;
            btn2.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btn2.FlatStyle = FlatStyle.Flat;
            btn2.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btn2.Location = new Point(94, 268);
            btn2.Name = "btn2";
            btn2.Size = new Size(75, 75);
            btn2.TabIndex = 10;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += BotoesNumeros_Click;
            // 
            // btn1
            // 
            btn1.BackColor = Color.LightSteelBlue;
            btn1.FlatAppearance.BorderSize = 0;
            btn1.FlatAppearance.MouseDownBackColor = SystemColors.GradientActiveCaption;
            btn1.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btn1.FlatStyle = FlatStyle.Flat;
            btn1.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btn1.Location = new Point(13, 268);
            btn1.Name = "btn1";
            btn1.Size = new Size(75, 75);
            btn1.TabIndex = 9;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += BotoesNumeros_Click;
            // 
            // btnDiv
            // 
            btnDiv.BackColor = Color.LightSteelBlue;
            btnDiv.FlatAppearance.BorderSize = 0;
            btnDiv.FlatAppearance.MouseDownBackColor = Color.LightBlue;
            btnDiv.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btnDiv.FlatStyle = FlatStyle.Flat;
            btnDiv.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btnDiv.Location = new Point(256, 349);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(75, 75);
            btnDiv.TabIndex = 16;
            btnDiv.Text = " /";
            btnDiv.UseVisualStyleBackColor = false;
            btnDiv.Click += BotoesOperacao_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.LightSteelBlue;
            btnLimpar.FlatAppearance.BorderSize = 0;
            btnLimpar.FlatAppearance.MouseDownBackColor = Color.PowderBlue;
            btnLimpar.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btnLimpar.FlatStyle = FlatStyle.Flat;
            btnLimpar.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btnLimpar.Location = new Point(13, 349);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(75, 75);
            btnLimpar.TabIndex = 13;
            btnLimpar.Text = "C";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnIgual
            // 
            btnIgual.BackColor = Color.LightSteelBlue;
            btnIgual.FlatAppearance.BorderSize = 0;
            btnIgual.FlatAppearance.MouseDownBackColor = Color.PowderBlue;
            btnIgual.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btnIgual.FlatStyle = FlatStyle.Flat;
            btnIgual.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btnIgual.Location = new Point(175, 349);
            btnIgual.Name = "btnIgual";
            btnIgual.Size = new Size(75, 75);
            btnIgual.TabIndex = 18;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = false;
            btnIgual.Click += btnIgual_Click;
            // 
            // btn0
            // 
            btn0.BackColor = Color.LightSteelBlue;
            btn0.FlatAppearance.BorderSize = 0;
            btn0.FlatAppearance.MouseDownBackColor = SystemColors.GradientActiveCaption;
            btn0.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            btn0.FlatStyle = FlatStyle.Flat;
            btn0.Font = new Font("Calibri", 15F, FontStyle.Bold);
            btn0.Location = new Point(94, 349);
            btn0.Name = "btn0";
            btn0.Size = new Size(75, 75);
            btn0.TabIndex = 17;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += BotoesNumeros_Click;
            // 
            // lblExpressao
            // 
            lblExpressao.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblExpressao.AutoSize = true;
            lblExpressao.BackColor = Color.Transparent;
            lblExpressao.FlatStyle = FlatStyle.Flat;
            lblExpressao.Font = new Font("Calibri", 12F, FontStyle.Bold);
            lblExpressao.Location = new Point(13, 28);
            lblExpressao.Name = "lblExpressao";
            lblExpressao.RightToLeft = RightToLeft.No;
            lblExpressao.Size = new Size(17, 19);
            lblExpressao.TabIndex = 19;
            lblExpressao.Text = "0";
            lblExpressao.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SlateGray;
            CancelButton = btn2;
            ClientSize = new Size(343, 436);
            Controls.Add(lblExpressao);
            Controls.Add(btnIgual);
            Controls.Add(btn0);
            Controls.Add(btnDiv);
            Controls.Add(btnLimpar);
            Controls.Add(btnMult);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btnSubt);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btnSoma);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(txtVisor);
            Font = new Font("Calibri", 12F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculadora POO";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtVisor;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnSoma;
        private Button btnSubt;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btnMult;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Button btnDiv;
        private Button button2;
        private Button button3;
        private Button btnLimpar;
        private Button button1;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button btnIgual;
        private Button btn0;
        private Label lblExpressao;
    }
}
