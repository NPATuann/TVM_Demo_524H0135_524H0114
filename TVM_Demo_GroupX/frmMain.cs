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
    public partial class frmMain : Form
    {
        string gaDangChon = "";
        int giaVeGoc = 0;
        public frmMain()
        {
            InitializeComponent();
        }
        private void TinhTongTien()
        {
            if (gaDangChon == "") return;

            int soLuong = (int)numQuantity.Value;
            double tongTien = giaVeGoc * soLuong;

            if (cboTicketType.Text == "Student")
            {
                tongTien = tongTien * 0.5;
            }

            lblTotalPrice.Text = string.Format("{0:N0} VND", tongTien);
            lblSoLuong.Text = soLuong.ToString();
            lblGaDaChon.Text = gaDangChon;
        }

        private void btnBenThanh_Click(object sender, EventArgs e)
        {
            gaDangChon = "Ga Bến Thành";
            giaVeGoc = 20000;
            TinhTongTien();
        }

        private void btnNhaHatTP_Click(object sender, EventArgs e)
        {
            gaDangChon = "Ga Nhà Hát TP";
            giaVeGoc = 20000;
            TinhTongTien();
        }

        private void btnBason_Click(object sender, EventArgs e)
        {
            gaDangChon = "Ga Ba Son";
            giaVeGoc = 15000;
            TinhTongTien();
        }

        private void btnTanCang_Click(object sender, EventArgs e)
        {
            gaDangChon = "Ga Tân Cảng";
            giaVeGoc = 16000;
            TinhTongTien();
        }

        private void btnThaoDien_Click(object sender, EventArgs e)
        {
            gaDangChon = "Ga Thảo Điền";
            giaVeGoc = 18000;
            TinhTongTien();
        }

        private void btnSuoiTien_Click(object sender, EventArgs e)
        {
            gaDangChon = "Ga Suối Tiên";
            giaVeGoc = 20000;
            TinhTongTien();
        }

        private void btnRachChiec_Click(object sender, EventArgs e)
        {
            gaDangChon = "Ga Rạch Chiếc";
            giaVeGoc = 12000;
            TinhTongTien();
        }

        private void btnPhuocLong_Click(object sender, EventArgs e)
        {
            gaDangChon = "Ga Phước Long";
            giaVeGoc = 14000;
            TinhTongTien();
        }

        private void btnBinhThai_Click(object sender, EventArgs e)
        {
            gaDangChon = "Ga Bình Thái";
            giaVeGoc = 15000;
            TinhTongTien();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (gaDangChon == "")
            {
                MessageBox.Show("Vui lòng chọn ga trước khi thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string status = (cboTicketType.Text == "Student") ? "Pending" : "Active";
            int soLuong = (int)numQuantity.Value;
            decimal tongTien = (decimal)(giaVeGoc * soLuong * (cboTicketType.Text == "Student" ? 0.5 : 1));

            string strConn = @"Data Source=LAPTOP-3G5B5CV4\SQLEXPRESS;Initial Catalog=TVM_System;Integrated Security=True";
            string sql = "INSERT INTO Tickets (Destination, TicketType, Price, Status) VALUES (@dest, @type, @price, @status)";

            try
            {
                using (SqlConnection conn = new SqlConnection(strConn))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@dest", gaDangChon);
                        cmd.Parameters.AddWithValue("@type", cboTicketType.Text);
                        cmd.Parameters.AddWithValue("@price", tongTien);
                        cmd.Parameters.AddWithValue("@status", status);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Thanh toán thành công! Vé của bạn đang được in.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnHuy_Click(null, null);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboTicketType_SelectedIndexChanged(object sender, EventArgs e)
        {
            TinhTongTien();
        }

        private void numQuantity_ValueChanged(object sender, EventArgs e)
        {
            TinhTongTien();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            gaDangChon = "";
            giaVeGoc = 0;
            numQuantity.Value = 1;
            cboTicketType.SelectedIndex = 0;

            lblGaDaChon.Text = "Chưa chọn";
            lblSoLuong.Text = "0";
            lblTotalPrice.Text = "0 VND";
        }

        private void btnViewReport_Click(object sender, EventArgs e)
        {
            frmReport reportForm = new frmReport();
            reportForm.ShowDialog();
        }
    }
}
