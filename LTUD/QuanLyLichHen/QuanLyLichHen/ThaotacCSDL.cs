using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyLichHen
{
    internal class ThaotacCSDL
    {
        SqlConnection sqlConn;
        SqlDataAdapter da;
        DataSet ds;
        public ThaotacCSDL()
        {
            string strCnn = @"Data Source=.\SQLEXPRESS; Database=QLLichHen; Integrated Security = True";
            sqlConn = new SqlConnection(strCnn);
        }

        public DataTable Execute(string sqlStr)
        {
            da = new SqlDataAdapter(sqlStr, sqlConn);
            ds = new DataSet();
            da.Fill(ds);
            return ds.Tables[0];
        }

        public void ExecuteNonQuery(string strSQL)
        {
            SqlCommand sqlcmd = new SqlCommand(strSQL, sqlConn);
            try
            {
                sqlConn.Open();
                sqlcmd.ExecuteNonQuery();
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
