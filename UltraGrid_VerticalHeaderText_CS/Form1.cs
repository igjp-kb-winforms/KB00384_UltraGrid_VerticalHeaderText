using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UltraGrid_VerticalHeaderText_CS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            #region configuration
            this.ultraGrid1.DataSource = getData();
            this.ultraGrid1.DisplayLayout.GroupByBox.Hidden = true;
            #endregion

            this.ultraGrid1.DisplayLayout.Bands[0].Columns[1].Header.TextOrientation 
                = Infragistics.Win.TextOrientationInfo.Vertical;
        }

        private DataTable getData()
        {
            DataColumn[] PrimaryColumn = new DataColumn[1];
            DataTable dt = new DataTable();
            PrimaryColumn[0] = dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("名前", typeof(string));
            dt.Columns.Add("年齢", typeof(int));
            dt.Columns.Add("場所", typeof(string));
            dt.Rows.Add(1, "たかし", 28, "静岡県");
            dt.Rows.Add(2, "としひこ", 30, "大阪府");
            dt.Rows.Add(3, "じゅんこ", 27, "鳥取県");
            dt.Rows.Add(4, "さとみ", 28, "神奈川県");
            dt.Rows.Add(5, "えりこ", 50, "東京都");
            dt.Rows.Add(6, "しんいち", 32, "島根県");
            dt.Rows.Add(7, "ゆみこ", 37, "静岡県");
            dt.Rows.Add(8, "みな", 31, "兵庫県");
            dt.Rows.Add(9, "たくや", 40, "徳島県");
            dt.Rows.Add(10, "まゆ", 43, "三重県");
            dt.PrimaryKey = PrimaryColumn;

            return dt;
        }

    }
}
