namespace Cadastro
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
            btn_Incluir = new Button();
            btn_Editar = new Button();
            btn_Consulta = new Button();
            btn_Excluir = new Button();
            btn_Sair = new Button();
            cb_UmAno = new CheckBox();
            txt_Codigo = new TextBox();
            lbl_CC = new Label();
            label2 = new Label();
            lbl_NC = new Label();
            lbl_Prospect = new Label();
            lbl_Local = new Label();
            label7 = new Label();
            txt_Nome = new TextBox();
            cb_seisMeses = new CheckBox();
            cb_Tres = new CheckBox();
            txt_Telefone = new TextBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            rd_Interno = new RadioButton();
            rd_Externo = new RadioButton();
            pictureBox1 = new PictureBox();
            dataGridView1 = new DataGridView();
            comboBox1 = new ComboBox();
            groupBox1 = new GroupBox();
            lbl_Cadastro = new Label();
            dt_Cadastro = new DateTimePicker();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // btn_Incluir
            // 
            btn_Incluir.BackColor = Color.GreenYellow;
            btn_Incluir.FlatStyle = FlatStyle.Flat;
            btn_Incluir.Font = new Font("Arial", 9F);
            btn_Incluir.Location = new Point(12, 343);
            btn_Incluir.Name = "btn_Incluir";
            btn_Incluir.Size = new Size(81, 23);
            btn_Incluir.TabIndex = 0;
            btn_Incluir.Text = "Incluir";
            btn_Incluir.UseVisualStyleBackColor = false;
            btn_Incluir.Click += btn_Incluir_Click;
            // 
            // btn_Editar
            // 
            btn_Editar.BackColor = Color.Khaki;
            btn_Editar.FlatStyle = FlatStyle.Flat;
            btn_Editar.Font = new Font("Arial", 9F);
            btn_Editar.Location = new Point(99, 343);
            btn_Editar.Name = "btn_Editar";
            btn_Editar.Size = new Size(81, 23);
            btn_Editar.TabIndex = 1;
            btn_Editar.Text = "Editar";
            btn_Editar.UseVisualStyleBackColor = false;
            btn_Editar.Click += btn_Editar_Click;
            // 
            // btn_Consulta
            // 
            btn_Consulta.BackColor = Color.LightSkyBlue;
            btn_Consulta.FlatStyle = FlatStyle.Flat;
            btn_Consulta.Font = new Font("Arial", 9F);
            btn_Consulta.Location = new Point(186, 343);
            btn_Consulta.Name = "btn_Consulta";
            btn_Consulta.Size = new Size(75, 23);
            btn_Consulta.TabIndex = 2;
            btn_Consulta.Text = "Consultar";
            btn_Consulta.UseVisualStyleBackColor = false;
            btn_Consulta.Click += btn_Consulta_Click;
            // 
            // btn_Excluir
            // 
            btn_Excluir.BackColor = Color.IndianRed;
            btn_Excluir.FlatStyle = FlatStyle.Flat;
            btn_Excluir.Font = new Font("Arial", 9F);
            btn_Excluir.Location = new Point(267, 343);
            btn_Excluir.Name = "btn_Excluir";
            btn_Excluir.Size = new Size(81, 23);
            btn_Excluir.TabIndex = 3;
            btn_Excluir.Text = "Excluir";
            btn_Excluir.UseVisualStyleBackColor = false;
            btn_Excluir.Click += btn_Excluir_Click;
            // 
            // btn_Sair
            // 
            btn_Sair.BackColor = Color.Chocolate;
            btn_Sair.FlatStyle = FlatStyle.Flat;
            btn_Sair.Font = new Font("Arial", 9F);
            btn_Sair.Location = new Point(354, 343);
            btn_Sair.Name = "btn_Sair";
            btn_Sair.Size = new Size(81, 23);
            btn_Sair.TabIndex = 4;
            btn_Sair.Text = "Sair";
            btn_Sair.UseVisualStyleBackColor = false;
            btn_Sair.Click += btn_Sair_Click;
            // 
            // cb_UmAno
            // 
            cb_UmAno.AutoSize = true;
            cb_UmAno.Font = new Font("Arial", 9F);
            cb_UmAno.Location = new Point(16, 36);
            cb_UmAno.Name = "cb_UmAno";
            cb_UmAno.Size = new Size(56, 19);
            cb_UmAno.TabIndex = 5;
            cb_UmAno.Text = "1 Ano";
            cb_UmAno.UseVisualStyleBackColor = true;
            cb_UmAno.CheckedChanged += cb_UmAno_CheckedChanged;
            // 
            // txt_Codigo
            // 
            txt_Codigo.Font = new Font("Arial", 8F);
            txt_Codigo.ForeColor = SystemColors.WindowFrame;
            txt_Codigo.Location = new Point(12, 42);
            txt_Codigo.Name = "txt_Codigo";
            txt_Codigo.ReadOnly = true;
            txt_Codigo.Size = new Size(155, 20);
            txt_Codigo.TabIndex = 6;
            // 
            // lbl_CC
            // 
            lbl_CC.AutoSize = true;
            lbl_CC.Font = new Font("Arial", 9F);
            lbl_CC.Location = new Point(12, 24);
            lbl_CC.Name = "lbl_CC";
            lbl_CC.Size = new Size(89, 15);
            lbl_CC.TabIndex = 7;
            lbl_CC.Text = "Código Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 9F);
            label2.Location = new Point(16, 6);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 8;
            label2.Text = "Cliente Vip";
            // 
            // lbl_NC
            // 
            lbl_NC.AutoSize = true;
            lbl_NC.Font = new Font("Arial", 9F);
            lbl_NC.Location = new Point(12, 112);
            lbl_NC.Name = "lbl_NC";
            lbl_NC.Size = new Size(100, 15);
            lbl_NC.TabIndex = 9;
            lbl_NC.Text = "Nome do Cliente";
            // 
            // lbl_Prospect
            // 
            lbl_Prospect.AutoSize = true;
            lbl_Prospect.Font = new Font("Arial", 9F);
            lbl_Prospect.Location = new Point(11, 0);
            lbl_Prospect.Name = "lbl_Prospect";
            lbl_Prospect.Size = new Size(56, 15);
            lbl_Prospect.TabIndex = 10;
            lbl_Prospect.Text = "Prospect";
            // 
            // lbl_Local
            // 
            lbl_Local.AutoSize = true;
            lbl_Local.Font = new Font("Arial", 9F);
            lbl_Local.Location = new Point(231, 24);
            lbl_Local.Name = "lbl_Local";
            lbl_Local.Size = new Size(37, 15);
            lbl_Local.TabIndex = 11;
            lbl_Local.Text = "Local";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial", 9F);
            label7.Location = new Point(12, 182);
            label7.Name = "label7";
            label7.Size = new Size(113, 15);
            label7.TabIndex = 13;
            label7.Text = "Telefone do Cliente";
            // 
            // txt_Nome
            // 
            txt_Nome.CharacterCasing = CharacterCasing.Upper;
            txt_Nome.Font = new Font("Arial", 9F);
            txt_Nome.Location = new Point(12, 130);
            txt_Nome.Name = "txt_Nome";
            txt_Nome.Size = new Size(423, 21);
            txt_Nome.TabIndex = 14;
            // 
            // cb_seisMeses
            // 
            cb_seisMeses.AutoSize = true;
            cb_seisMeses.Font = new Font("Arial", 9F);
            cb_seisMeses.Location = new Point(79, 36);
            cb_seisMeses.Name = "cb_seisMeses";
            cb_seisMeses.Size = new Size(73, 19);
            cb_seisMeses.TabIndex = 15;
            cb_seisMeses.Text = "6 Meses";
            cb_seisMeses.UseVisualStyleBackColor = true;
            cb_seisMeses.CheckedChanged += cb_seisMeses_CheckedChanged;
            // 
            // cb_Tres
            // 
            cb_Tres.AutoSize = true;
            cb_Tres.Font = new Font("Arial", 9F);
            cb_Tres.Location = new Point(153, 36);
            cb_Tres.Name = "cb_Tres";
            cb_Tres.Size = new Size(73, 19);
            cb_Tres.TabIndex = 16;
            cb_Tres.Text = "3 Meses";
            cb_Tres.UseVisualStyleBackColor = true;
            cb_Tres.CheckedChanged += cb_Tres_CheckedChanged;
            // 
            // txt_Telefone
            // 
            txt_Telefone.Font = new Font("Arial", 9F);
            txt_Telefone.Location = new Point(12, 200);
            txt_Telefone.Name = "txt_Telefone";
            txt_Telefone.Size = new Size(142, 21);
            txt_Telefone.TabIndex = 17;
            // 
            // rd_Interno
            // 
            rd_Interno.AutoSize = true;
            rd_Interno.Checked = true;
            rd_Interno.Font = new Font("Arial", 9F);
            rd_Interno.Location = new Point(231, 46);
            rd_Interno.Name = "rd_Interno";
            rd_Interno.Size = new Size(63, 19);
            rd_Interno.TabIndex = 18;
            rd_Interno.TabStop = true;
            rd_Interno.Text = "Interno";
            rd_Interno.UseVisualStyleBackColor = true;
            // 
            // rd_Externo
            // 
            rd_Externo.AutoSize = true;
            rd_Externo.Font = new Font("Arial", 9F);
            rd_Externo.Location = new Point(231, 71);
            rd_Externo.Name = "rd_Externo";
            rd_Externo.Size = new Size(66, 19);
            rd_Externo.TabIndex = 19;
            rd_Externo.TabStop = true;
            rd_Externo.Text = "Externo";
            rd_Externo.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(319, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 79);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 382);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(423, 198);
            dataGridView1.TabIndex = 21;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Sim", "Não" });
            comboBox1.Location = new Point(46, 24);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 23;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cb_Tres);
            groupBox1.Controls.Add(cb_seisMeses);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cb_UmAno);
            groupBox1.Location = new Point(216, 168);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(222, 67);
            groupBox1.TabIndex = 24;
            groupBox1.TabStop = false;
            // 
            // lbl_Cadastro
            // 
            lbl_Cadastro.AutoSize = true;
            lbl_Cadastro.Font = new Font("Arial", 9F);
            lbl_Cadastro.Location = new Point(15, 1);
            lbl_Cadastro.Name = "lbl_Cadastro";
            lbl_Cadastro.Size = new Size(104, 15);
            lbl_Cadastro.TabIndex = 12;
            lbl_Cadastro.Text = "Data do Cadastro";
            // 
            // dt_Cadastro
            // 
            dt_Cadastro.Format = DateTimePickerFormat.Short;
            dt_Cadastro.Location = new Point(11, 32);
            dt_Cadastro.Name = "dt_Cadastro";
            dt_Cadastro.Size = new Size(200, 23);
            dt_Cadastro.TabIndex = 22;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lbl_Cadastro);
            groupBox2.Controls.Add(dt_Cadastro);
            groupBox2.Location = new Point(220, 241);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(219, 71);
            groupBox2.TabIndex = 25;
            groupBox2.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(comboBox1);
            groupBox3.Controls.Add(lbl_Prospect);
            groupBox3.Location = new Point(12, 253);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(183, 59);
            groupBox3.TabIndex = 26;
            groupBox3.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(446, 591);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Controls.Add(pictureBox1);
            Controls.Add(rd_Externo);
            Controls.Add(rd_Interno);
            Controls.Add(txt_Telefone);
            Controls.Add(txt_Nome);
            Controls.Add(label7);
            Controls.Add(lbl_Local);
            Controls.Add(lbl_NC);
            Controls.Add(lbl_CC);
            Controls.Add(txt_Codigo);
            Controls.Add(btn_Sair);
            Controls.Add(btn_Excluir);
            Controls.Add(btn_Consulta);
            Controls.Add(btn_Editar);
            Controls.Add(btn_Incluir);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro Cliente";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Incluir;
        private Button btn_Editar;
        private Button btn_Consulta;
        private Button btn_Excluir;
        private Button btn_Sair;
        private CheckBox cb_UmAno;
        private TextBox txt_Codigo;
        private Label lbl_CC;
        private Label label2;
        private Label lbl_NC;
        private Label lbl_Prospect;
        private Label lbl_Local;
        private Label label7;
        private TextBox txt_Nome;
        private CheckBox cb_seisMeses;
        private CheckBox cb_Tres;
        private TextBox txt_Telefone;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private RadioButton rd_Interno;
        private RadioButton rd_Externo;
        private PictureBox pictureBox1;
        private DataGridView dataGridView1;
        private ComboBox comboBox1;
        private GroupBox groupBox1;
        private Label lbl_Cadastro;
        private DateTimePicker dt_Cadastro;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
    }
}
