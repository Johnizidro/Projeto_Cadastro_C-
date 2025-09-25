using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;

namespace Cadastro
{
    public partial class Form1 : Form
    {

        string dbPath = @"C:\Users\joao.visousa\Contato.db";

        string connectionString;


        public Form1()


        {
            InitializeComponent();

            connectionString = $"Data Source ={dbPath}; Version = 3";
        }

        private void Form1_Load(object sender, EventArgs e)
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
                    MessageBox.Show("Conectou!");
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Deu ruim!:{ex.Message}");
            }
        }

        private void btn_Consulta_Click(object sender, EventArgs e)
        {
            ConsultarClientes();
        }
        //Método de consultar clinete / Exibe no DataGridView
        private void ConsultarClientes()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Clientes";

                    using (var da = new SQLiteDataAdapter(sql, connection))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                    }
                }
            }


            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao Consultar Clientes: {ex.Message}");
            }

        }

        private void btn_Incluir_Click(object sender, EventArgs e)

        {
            if (string.IsNullOrWhiteSpace(txt_Nome.Text))
            {
                MessageBox.Show("O campo nome deve ser preenchido!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Nome.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_Telefone.Text))
            {
                MessageBox.Show("O campo Telefone deve ser preenchido!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Telefone.Focus();
                return;
            }

            if (!cb_UmAno.Checked && !cb_seisMeses.Checked && !cb_Tres.Checked)
            {
                MessageBox.Show("O campo ClienteVip deve ser preenchido!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("O campo Prospect deve ser preenchido!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return;
            }

            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    if (btn_Incluir.Text == "Salvar" && codigoClienteSelecionado != -1)
                    {
                        string sqlUpdate = @"UPDATE Clientes SET
                                           NomeCliente=@NomeCliente,
                                           TelefoneCliente=@TelefoneCliente,
                                           Local=@Local,
                                           ClienteVip=@ClienteVip,
                                           DataCadastro=@DataCadastro,
                                           Prospect=@Prospect WHERE CodigoCliente=@CodigoCliente";

                        using(var cmd = new SQLiteCommand(sqlUpdate, connection))
                        {
                            cmd.Parameters.AddWithValue("@NomeCliente", txt_Nome.Text);
                            cmd.Parameters.AddWithValue("TelefoneCliente", txt_Telefone.Text);

                            string local = rd_Interno.Checked ? "Interno" : "Externo";
                            cmd.Parameters.AddWithValue("@Local", local);

                            int vip = 0;
                            if (cb_UmAno.Checked) vip = 1;
                            else if (cb_seisMeses.Checked) vip = 2;
                            else if (cb_Tres.Checked) vip = 3;
                            cmd.Parameters.AddWithValue("@ClienteVip", vip);

                            cmd.Parameters.AddWithValue("@DataCadastro", dt_Cadastro.Value.ToString("yyyy-MM-dd"));

                            cmd.Parameters.AddWithValue("@Prospect", comboBox1.Text);

                            cmd.Parameters.AddWithValue("@CodigoCliente", codigoClienteSelecionado);

                            cmd.ExecuteNonQuery();

                            

                        }
                        btn_Incluir.Text = "Incluir";
                        codigoClienteSelecionado = -1;
                        btn_Sair.Text = "Sair";
                        btn_Excluir.Enabled = true;
                        btn_Consulta.Enabled = true;
                    } 
                    else
                    {
                        string sql = @"INSERT INTO Clientes
                                 (NomeCliente, TelefoneCliente, Local, ClienteVip, DataCadastro, Prospect)
                                 Values(@NomeCliente, @TelefoneCliente, @Local, @ClienteVip, @DataCadastro, @Prospect)";

                        using (var cmd = new SQLiteCommand(sql, connection))
                        {
                            cmd.Parameters.AddWithValue("@NomeCliente", txt_Nome.Text);

                            cmd.Parameters.AddWithValue("@TelefoneCliente", txt_Telefone.Text);

                            string local = rd_Interno.Checked ? "Interno" : "Externo";
                            cmd.Parameters.AddWithValue("@Local", local);

                            int vip = 0;
                            if (cb_UmAno.Checked) vip = 1;
                            else if (cb_seisMeses.Checked) vip = 2;
                            else if (cb_Tres.Checked) vip = 3;
                            cmd.Parameters.AddWithValue("@ClienteVip", vip);

                            cmd.Parameters.AddWithValue("@DataCadastro", dt_Cadastro.Value.ToString("yyyy-MM-dd"));

                            cmd.Parameters.AddWithValue("@Prospect", comboBox1.Text);

                            cmd.ExecuteNonQuery();
                        }
                    }


                    MessageBox.Show("Cliente adicionado com sucesso!");
                    ConsultarClientes();
                    LimparCampos();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao Incluir Cliente: {ex.Message}");
            }
        }

        private void LimparCampos()
        {
            txt_Codigo.Clear();
            txt_Nome.Clear();
            txt_Telefone.Clear();
            rd_Interno.Checked = true; //Padrão
            cb_UmAno.Checked = false;
            cb_seisMeses.Checked = false;
            cb_Tres.Checked = false;
            dt_Cadastro.Value = DateTime.Today;
            comboBox1.SelectedIndex = -1;


        }

        private void cb_UmAno_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_UmAno.Checked)
            {
                cb_seisMeses.Checked = false;
                cb_Tres.Checked = false;

                cb_seisMeses.Enabled = false;
                cb_Tres.Enabled = false;
            }
            else
            {
                cb_seisMeses.Enabled = true;
                cb_Tres.Enabled = true;
            }
        }

        private void cb_seisMeses_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_seisMeses.Checked)
            {
                cb_UmAno.Checked = false;
                cb_Tres.Checked = false;

                cb_UmAno.Enabled = false;
                cb_Tres.Enabled = false;
            }
            else
            {
                cb_UmAno.Enabled = true;
                cb_Tres.Enabled = true;
            }
        }

        private void cb_Tres_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_Tres.Checked)
            {
                cb_seisMeses.Checked = false;
                cb_UmAno.Checked = false;

                cb_seisMeses.Enabled = false;
                cb_UmAno.Enabled = false;
            }
            else
            {
                cb_seisMeses.Enabled = true;
                cb_UmAno.Enabled = true;
            }
        }

        private void btn_Sair_Click(object sender, EventArgs e)
        {

            if (btn_Sair.Text == "Cancelar")
            {
                DialogResult resposta = MessageBox.Show("Deseja cancelar", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    LimparCampos();
                    btn_Sair.Text = "Sair";
                    btn_Incluir.Text = "Incluir";
                    btn_Excluir.Enabled = true;
                    btn_Consulta.Enabled = true;
                }
            }

            else
            {
                
                this.Close();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Deseja realmente sair", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            Application.OpenForms["form_Login"]?.Show();
        }

        private void btn_Excluir_Click(object sender, EventArgs e)
        {
          

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Selecione um cliente!", "atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            int codigoCliente = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CodigoCliente"].Value);

            DialogResult result = MessageBox.Show("Deseja realmente Excluir?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = "DELETE FROM Clientes WHERE CodigoCliente = @CodigoCliente";

                    using (var cmd = new SQLiteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@CodigoCliente", codigoCliente);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Cliente exlucido com sucesso!!");

                    ConsultarClientes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao Excluir Cliente: {ex.Message}");
            }

        }

        private int codigoClienteSelecionado = -1;


        private void btn_Editar_Click(object sender, EventArgs e)
        {
         

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Selecione um cliente para editar!", "atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            btn_Excluir.Enabled = false;
            btn_Consulta.Enabled = false;

            codigoClienteSelecionado = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CodigoCliente"].Value);

            txt_Codigo.Text = dataGridView1.CurrentRow.Cells["CodigoCliente"].Value.ToString();
            txt_Nome.Text = dataGridView1.CurrentRow.Cells["NomeCliente"].Value.ToString();
            txt_Telefone.Text = dataGridView1.CurrentRow.Cells["TelefoneCliente"].Value.ToString();

            string local = dataGridView1.CurrentRow.Cells["local"].Value.ToString();

            rd_Interno.Checked = local == "Interno";
            rd_Externo.Checked = local == "Externo";

            int vip = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ClienteVip"].Value);

            cb_UmAno.Checked = vip == 1;
            cb_seisMeses.Checked = vip == 2;
            cb_Tres.Checked = vip == 3;

            dt_Cadastro.Value = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["DataCadastro"].Value);

            comboBox1.Text = dataGridView1.CurrentRow.Cells["Prospect"].Value.ToString();

            btn_Incluir.Text = "Salvar";

            btn_Sair.Text = "Cancelar";
            
        }
    }
}
