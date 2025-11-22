using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace GestaoEstacionamento.classes
{
    public class Global
    {
        public static ArrayList ListClientes = new ArrayList();
        public static ArrayList ListReservas = new ArrayList();
        public static ArrayList ListPagamentos = new ArrayList();

        // String de conexão para o SQL Server
        public static string connectionString = @"
        Server=DESKTOP-459H7N6;
        Database=GestaodeEstacionamento;  
        Integrated Security=True;  
    ";

        // Variável de conexão
        public static SqlConnection conn = new SqlConnection(connectionString);
    }
}
