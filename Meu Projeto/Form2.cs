using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cadastro
{
    public partial class form_Login : Form
    {
        string dbPathUser = @"C:\Users\joao.visousa\Usuarios.db";

        string connectionString;
        public form_Login()
        {
            InitializeComponent();

            connectionString = $"Data Source ={dbPathUser}; Version = 3";
        }

        private void btn_entrar_Click(object sender, EventArgs e)
        {
            // 1. Pega os valores digitados e tira espaços extras
            string email = txt_email.Text.Trim();
            string senha = txt_senha.Text.Trim();

            // 2. Verifica se algum campo está vazio
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Por favor, preencha os campos de email e senha.");
                return; // para a execução, não tenta acessar o banco
            }

            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    // 3. Consulta para verificar se existe usuário com email e senha
                    string query = "SELECT COUNT(*) FROM usuarios WHERE EmailUsuario = @Email AND SenhaUsuario = @Senha";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Senha", senha);

                        long count = (long)command.ExecuteScalar();

                        // 4. Se encontrou, faz o login; se não, mostra erro
                        if (count > 0)
                        {
                            Form1 frm = new Form1();
                            frm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Usuário ou senha inválidos.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro no acesso ao banco: " + ex.Message);
            }
        }

        private void form_Login_Load(object sender, EventArgs e)
        {
            TestarConexao();
        }

        private void TestarConexao()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open(); // abre a conexão

                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Deu ruim!:{ex.Message}");
            }
        }

        private void btn_cadastrar_Click(object sender, EventArgs e)
        {
            form_Cadastro cadastroForm = new form_Cadastro();
            cadastroForm.Show();
            this.Hide();
        }

        private void form_Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Deseja realmente sair", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            Application.OpenForms["form_Login"]?.Show();
        }
    }
}
