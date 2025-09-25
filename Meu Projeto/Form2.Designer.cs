namespace Cadastro
{
    partial class form_Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(form_Login));
            txt_email = new TextBox();
            txt_senha = new TextBox();
            lbl_senha = new Label();
            lbl_email = new Label();
            btn_entrar = new Button();
            lbl_login = new Label();
            groupBox1 = new GroupBox();
            label1 = new Label();
            btn_cadastrar = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txt_email
            // 
            txt_email.Font = new Font("Segoe UI", 10F);
            txt_email.Location = new Point(43, 142);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(204, 25);
            txt_email.TabIndex = 0;
            // 
            // txt_senha
            // 
            txt_senha.Font = new Font("Segoe UI", 10F);
            txt_senha.Location = new Point(43, 205);
            txt_senha.Name = "txt_senha";
            txt_senha.Size = new Size(204, 25);
            txt_senha.TabIndex = 1;
            // 
            // lbl_senha
            // 
            lbl_senha.AutoSize = true;
            lbl_senha.BackColor = Color.Transparent;
            lbl_senha.Font = new Font("Segoe UI", 12F);
            lbl_senha.Location = new Point(43, 181);
            lbl_senha.Name = "lbl_senha";
            lbl_senha.Size = new Size(53, 21);
            lbl_senha.TabIndex = 2;
            lbl_senha.Text = "Senha";
            // 
            // lbl_email
            // 
            lbl_email.AutoSize = true;
            lbl_email.BackColor = Color.Transparent;
            lbl_email.Font = new Font("Segoe UI", 12F);
            lbl_email.Location = new Point(43, 118);
            lbl_email.Name = "lbl_email";
            lbl_email.Size = new Size(48, 21);
            lbl_email.TabIndex = 3;
            lbl_email.Text = "Email";
            // 
            // btn_entrar
            // 
            btn_entrar.BackColor = Color.FromArgb(192, 255, 192);
            btn_entrar.FlatStyle = FlatStyle.Flat;
            btn_entrar.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_entrar.Location = new Point(106, 260);
            btn_entrar.Name = "btn_entrar";
            btn_entrar.Size = new Size(80, 33);
            btn_entrar.TabIndex = 4;
            btn_entrar.Text = "Entrar";
            btn_entrar.UseVisualStyleBackColor = false;
            btn_entrar.Click += btn_entrar_Click;
            // 
            // lbl_login
            // 
            lbl_login.AutoSize = true;
            lbl_login.BackColor = Color.Transparent;
            lbl_login.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_login.Location = new Point(115, 64);
            lbl_login.Name = "lbl_login";
            lbl_login.Size = new Size(63, 28);
            lbl_login.TabIndex = 5;
            lbl_login.Text = "Login";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btn_cadastrar);
            groupBox1.Controls.Add(lbl_login);
            groupBox1.Controls.Add(btn_entrar);
            groupBox1.Controls.Add(lbl_email);
            groupBox1.Controls.Add(lbl_senha);
            groupBox1.Controls.Add(txt_senha);
            groupBox1.Controls.Add(txt_email);
            groupBox1.Location = new Point(73, 67);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(301, 373);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(133, 300);
            label1.Name = "label1";
            label1.Size = new Size(25, 19);
            label1.TabIndex = 7;
            label1.Text = "ou";
            // 
            // btn_cadastrar
            // 
            btn_cadastrar.BackColor = Color.FromArgb(128, 255, 128);
            btn_cadastrar.FlatStyle = FlatStyle.Flat;
            btn_cadastrar.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_cadastrar.Location = new Point(106, 324);
            btn_cadastrar.Name = "btn_cadastrar";
            btn_cadastrar.Size = new Size(80, 33);
            btn_cadastrar.TabIndex = 6;
            btn_cadastrar.Text = "Cadastre-se";
            btn_cadastrar.UseVisualStyleBackColor = false;
            btn_cadastrar.Click += btn_cadastrar_Click;
            // 
            // form_Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(446, 591);
            Controls.Add(groupBox1);
            Name = "form_Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            FormClosing += form_Login_FormClosing;
            Load += form_Login_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txt_email;
        private TextBox txt_senha;
        private Label lbl_senha;
        private Label lbl_email;
        private Button btn_entrar;
        private Label lbl_login;
        private GroupBox groupBox1;
        private Label label1;
        private Button btn_cadastrar;
    }
}