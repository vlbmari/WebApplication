using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.EnterpriseServices;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication
{
    public partial class EditarUsuario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string userId = Request.QueryString["user_Id"];
            
                if (!string.IsNullOrEmpty(userId))
                {
                    int id = Convert.ToInt32(userId);
                    CarregarDadosUsuario(id);
                }
                else
                {
                    Response.Redirect("VisualizarUsuarios.aspx");
                }
            }
        }
        private void CarregarDadosUsuario(int userId)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;
            string consulta = "SELECT c.name, c.lastname, c.mail, ci.nome AS cidade FROM tbl_cadastro c INNER JOIN tbl_cidade ci ON c.fk_cidade = ci.pk_cidade WHERE c.id = @userId";

            using (SqlConnection conexao = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(consulta, conexao);
                cmd.Parameters.AddWithValue("@userId", userId);

                conexao.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                { 
                    if (reader.Read())
                    {
                        txtName.Text = reader["name"].ToString();
                        txtLastname.Text = reader["lastname"].ToString();
                        txtMail.Text = reader["mail"].ToString();
                        txtCidade.Text = reader["cidade"].ToString();
                    }
                }
                conexao.Close();
            }
        }
    }
}