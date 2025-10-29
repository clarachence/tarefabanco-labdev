using System.Data;
using System.Data.SqlClient;


namespace BandoDeDadosLocal
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void CriarTabela(object sender, EventArgs e)
        {
            string stringDeConexao = "Data Source=LAB03-D13\\SQLEXPRESS;Initial Catalog=BancoFatec;Integrated Security=True;Encrypt=False";
            string stringDoComando = "CREATE TABLE Cadastro(Id int, Nome nchar(100), Telefone nchar(9), Idade int, )";
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(stringDeConexao);
                SqlCommand sqlCommand = new SqlCommand(stringDoComando, con);
                con.Open();
                sqlCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EXCECÇAO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }

        private void DeletarTabela(object sender, EventArgs e)
        {
            string stringDeConexao = "Data Source=LAB03-D13\\SQLEXPRESS;Initial Catalog=BancoFatec;Integrated Security=True;Encrypt=False";
            string stringDoComando = "DROP TABLE Cadastro";
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(stringDeConexao);
                SqlCommand sqlCommand = new SqlCommand(stringDoComando, con);
                con.Open();
                sqlCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EXCECÇAO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }




        private void InserirDados(object sender, EventArgs e)
        {
            string stringDeConexao = "Data Source=LAB03-D13\\SQLEXPRESS;Initial Catalog=BancoFatec;Integrated Security=True;Encrypt=False";
            string stringDoComando = "INSERT INTO Cadastro(Id,Nome,Telefone,Idade) Values(1,'Danilo',123456789, 30)";
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(stringDeConexao);
                SqlCommand sqlCommand = new SqlCommand(stringDoComando, con);
                con.Open();
                sqlCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EXCECÇAO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }
   
    }
}
