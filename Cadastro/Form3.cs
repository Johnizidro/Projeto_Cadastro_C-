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
    public partial class form_Cadastro : Form
    {
        string dbPathUser = @"C:\Users\joao.visousa\Usuarios.db";

        string connectionString;
        public form_Cadastro()
        {
            InitializeComponent();
            connectionString = $"Data Source ={dbPathUser}; Version = 3";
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
            string nome = txt_nome.Text.Trim();
            string email = txt_email.Text.Trim();
            string senha = txt_senha.Text.Trim();
            string ConfSenha = txt_ConfSenha.Text.Trim();

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(senha) || string.IsNullOrEmpty(ConfSenha))
            {
                MessageBox.Show("Por favor, preencha todos os campos.");
                return;
            }

            if (senha != ConfSenha)
            {
                MessageBox.Show("As senhas não coincidem.");
                return;
            }

            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"INSERT INTO Usuarios 
                           (NomeUsuario, EmailUsuario, SenhaUsuario)
                           VALUES (@NomeUsuario, @EmailUsuario, @SenhaUsuario)";

                    using (var cmd = new SQLiteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@NomeUsuario", nome);
                        cmd.Parameters.AddWithValue("@EmailUsuario", email);
                        cmd.Parameters.AddWithValue("@SenhaUsuario", senha);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Usuário cadastrado com sucesso!");

                    // Voltar para tela de login
                    form_Login loginForm = new form_Login();
                    loginForm.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao realizar cadastro: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            form_Login loginForm = new form_Login();
            loginForm.Show();
            this.Close();
        }

        private void form_Cadastro_FormClosing(object sender, FormClosingEventArgs e)
        {
            form_Login loginForm = new form_Login();
            loginForm.Show();
            this.Close();
        }
    }

}
