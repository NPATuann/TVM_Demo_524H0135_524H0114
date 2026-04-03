using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TVM_Demo_GroupX
{
    public partial class frmReport : Form
    {
        public frmReport()
        {
            InitializeComponent();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            string strConn = @"Data Source=LAPTOP-3G5B5CV4\SQLEXPRESS;Initial Catalog=TVM_System;Integrated Security=True";
            string sql = "SELECT * FROM Tickets ORDER BY PurchaseTime DESC";

            using (SqlConnection conn = new SqlConnection(strConn))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTickets.DataSource = dt;
            }
        }
    }
}
