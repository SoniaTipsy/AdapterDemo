using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapterDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private DataService svc = new DataService();

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (cmbType.SelectedItem == null)
                return;

            DatabaseReader rdr = null;

            switch (cmbType.SelectedItem.ToString())
            {
                case "SQL":
                    rdr = new SqlAdapter();
                    break;
                case "XML":
                    rdr = new XmlAdapter();
                    break;
                case "JSON":
                    rdr = new JsonAdapter();
                    break;
            }

            svc.SetReader(rdr);
            txtData.Text = svc.LoadData();

        }
    }
}
