using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using System.Data;
using System.Windows.Forms; // Cần thiết cho WinForms để hiển thị lỗi kết nối nghiêm trọng

namespace ATZCRM
{
    // Đổi internal class thành public static class để truy cập toàn cục
    public static class ConnectDatabase
    {
        // Giữ nguyên khai báo chuỗi kết nối của bạn, nhưng chuyển nó thành static readonly
        private static readonly string MysqlConString = "server=localhost; user=root; database=atzcrm_winform; password=";

        // Đối tượng kết nối toàn cục
        public static MySqlConnection Connection { get; private set; }

        public static string ConnectionString
        {
            get { return MysqlConString; }
        }
        /// <summary>
        /// Phương thức mở kết nối CSDL khi ứng dụng khởi động.
        /// Trả về true nếu thành công, false nếu thất bại (dùng để quyết định chạy ứng dụng hay không).
        /// </summary>
        public static bool OpenConnection()
        {
            if (Connection == null)
            {
                // Sử dụng chuỗi kết nối đã khai báo của bạn
                Connection = new MySqlConnection(MysqlConString);
            }

            try
            {
                // Chỉ mở kết nối nếu trạng thái hiện tại là Closed
                if (Connection.State == ConnectionState.Closed)
                {
                    Connection.Open();
                }
                return true;
            }
            catch (Exception ex)
            {
                // Báo lỗi nghiêm trọng và thoát ứng dụng nếu không kết nối được
                MessageBox.Show("Lỗi kết nối Cơ sở dữ liệu: " + ex.Message +
                                "\nỨng dụng sẽ đóng.",
                                "Lỗi Nghiêm trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Connection = null;
                return false;
            }
        }


        /// <summary>
        /// Đóng kết nối CSDL khi ứng dụng kết thúc.
        /// </summary>
        public static void CloseConnection()
        {
            if (Connection != null && Connection.State == ConnectionState.Open)
            {
                Connection.Close();
                // Connection = null; // Tùy chọn: giải phóng đối tượng
            }
        }
    }
}