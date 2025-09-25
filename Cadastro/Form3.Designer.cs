namespace Cadastro
{
    partial class form_Cadastro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(form_Cadastro));
            btn_cadastrar = new Button();
            lbl_titulo = new Label();
            txt_nome = new TextBox();
            txt_email = new TextBox();
            txt_senha = new TextBox();
            label2 = new Label();
            lbl_email = new Label();
            lbl_senha = new Label();
            txt_ConfSenha = new TextBox();
            lbl_ConfSenha = new Label();
            groupBox1 = new GroupBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btn_cadastrar
            // 
            btn_cadastrar.BackColor = Color.FromArgb(192, 255, 192);
            btn_cadastrar.FlatStyle = FlatStyle.Popup;
            btn_cadastrar.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            btn_cadastrar.Location = new Point(104, 396);
            btn_cadastrar.Name = "btn_cadastrar";
            btn_cadastrar.Size = new Size(86, 33);
            btn_cadastrar.TabIndex = 0;
            btn_cadastrar.Text = "Cadastrar";
            btn_cadastrar.UseVisualStyleBackColor = false;
            btn_cadastrar.Click += btn_cadastrar_Click;
            // 
            // lbl_titulo
            // 
            lbl_titulo.AutoSize = true;
            lbl_titulo.BackColor = Color.Transparent;
            lbl_titulo.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lbl_titulo.Location = new Point(121, 68);
            lbl_titulo.Name = "lbl_titulo";
            lbl_titulo.Size = new Size(91, 28);
            lbl_titulo.TabIndex = 1;
            lbl_titulo.Text = "Cadastro";
            // 
            // txt_nome
            // 
            txt_nome.Font = new Font("Segoe UI", 10F);
            txt_nome.Location = new Point(50, 145);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(204, 25);
            txt_nome.TabIndex = 2;
            // 
            // txt_email
            // 
            txt_email.Font = new Font("Segoe UI", 10F);
            txt_email.Location = new Point(50, 211);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(204, 25);
            txt_email.TabIndex = 3;
            // 
            // txt_senha
            // 
            txt_senha.Font = new Font("Segoe UI", 10F);
            txt_senha.Location = new Point(50, 272);
            txt_senha.Name = "txt_senha";
            txt_senha.Size = new Size(204, 25);
            txt_senha.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(50, 121);
            label2.Name = "label2";
            label2.Size = new Size(53, 21);
            label2.TabIndex = 5;
            label2.Text = "Nome";
            // 
            // lbl_email
            // 
            lbl_email.AutoSize = true;
            lbl_email.BackColor = Color.Transparent;
            lbl_email.Font = new Font("Segoe UI", 12F);
            lbl_email.Location = new Point(51, 187);
            lbl_email.Name = "lbl_email";
            lbl_email.Size = new Size(54, 21);
            lbl_email.TabIndex = 6;
            lbl_email.Text = "E-mail";
            // 
            // lbl_senha
            // 
            lbl_senha.AutoSize = true;
            lbl_senha.BackColor = Color.Transparent;
            lbl_senha.Font = new Font("Segoe UI", 12F);
            lbl_senha.Location = new Point(50, 248);
            lbl_senha.Name = "lbl_senha";
            lbl_senha.Size = new Size(53, 21);
            lbl_senha.TabIndex = 7;
            lbl_senha.Text = "Senha";
            // 
            // txt_ConfSenha
            // 
            txt_ConfSenha.Font = new Font("Segoe UI", 10F);
            txt_ConfSenha.Location = new Point(50, 333);
            txt_ConfSenha.Name = "txt_ConfSenha";
            txt_ConfSenha.Size = new Size(204, 25);
            txt_ConfSenha.TabIndex = 8;
            // 
            // lbl_ConfSenha
            // 
            lbl_ConfSenha.AutoSize = true;
            lbl_ConfSenha.BackColor = Color.Transparent;
            lbl_ConfSenha.Font = new Font("Segoe UI", 12F);
            lbl_ConfSenha.Location = new Point(50, 309);
            lbl_ConfSenha.Name = "lbl_ConfSenha";
            lbl_ConfSenha.Size = new Size(128, 21);
            lbl_ConfSenha.TabIndex = 9;
            lbl_ConfSenha.Text = "Confirmar Senha";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(lbl_ConfSenha);
            groupBox1.Controls.Add(txt_ConfSenha);
            groupBox1.Controls.Add(lbl_senha);
            groupBox1.Controls.Add(lbl_email);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txt_senha);
            groupBox1.Controls.Add(txt_email);
            groupBox1.Controls.Add(txt_nome);
            groupBox1.Controls.Add(lbl_titulo);
            groupBox1.Controls.Add(btn_cadastrar);
            groupBox1.Location = new Point(70, 60);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(306, 496);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(94, 454);
            label1.Name = "label1";
            label1.Size = new Size(107, 15);
            label1.TabIndex = 10;
            label1.Text = "Lembrou do login?";
            label1.Click += label1_Click;
            // 
            // form_Cadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(446, 591);
            Controls.Add(groupBox1);
            Name = "form_Cadastro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro";
            FormClosing += form_Cadastro_FormClosing;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btn_cadastrar;
        private Label lbl_titulo;
        private TextBox txt_nome;
        private TextBox txt_email;
        private TextBox txt_senha;
        private Label label2;
        private Label lbl_email;
        private Label lbl_senha;
        private TextBox txt_ConfSenha;
        private Label lbl_ConfSenha;
        private GroupBox groupBox1;
        private Label label1;
    }
}