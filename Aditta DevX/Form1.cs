using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aditta_DevX
{
    public partial class Form1 : Form
    {
        DataTable DC = new DataTable();
        DataTable DN = new DataTable();
        DataTable ss = new DataTable();
        public Form1()
        {
            InitializeComponent();
        }

        private void DoctorCenter()
        {
            DC.Columns.Clear();
            DC.Columns.Add("CID" ,typeof(int));
            DC.Columns.Add("Name");
            DC.Columns.Add("Location");
            DC.Columns.Add("Routing Number");

            DC.Rows.Add(1,"Abdal Clinic","Aral,kapasia,gazipur","21321321");
            DC.Rows.Add(2,"Ma Clinic", "Dakhingaon,kapasia,gazipur", "3321321");
            DC.Rows.Add(3,"DADU Clinic", "Mirpur,Dhaka", "4421321");
            DC.Rows.Add(4,"KAKA Clinic", "Sonarga,Dhaka", "435431321");
          
        }
        private void DoctorName()
        {
            DN.Columns.Add("CID", typeof(int));
            DN.Columns.Add("Name");
            DN.Columns.Add("Hospital Name");
            DN.Columns.Add("Spicallist");
            DN.Columns.Add("NO");

            DN.Rows.Add(1,"Adnan Khan", "Abdal Clinic", "Heart Sergari","012312321321");
            DN.Rows.Add(1,"Aditta Chakraborty", "Abdal Clinic", "Kidni Opration", "013333321");
            DN.Rows.Add(1,"Tamanna", "Abdal Clinic", "Sizer", "013432323");
            DN.Rows.Add(2, "Adnan Khan", "Abdal Clinic", "Heart Sergari", "012312321321");
            DN.Rows.Add(2, "Aditta Chakraborty", "Abdal Clinic", "Kidni Opration", "013333321");
            DN.Rows.Add(3, "Tamanna", "Abdal Clinic", "Sizer", "013432323");
            DN.Rows.Add(3, "Adnan Khan", "Abdal Clinic", "Heart Sergari", "012312321321");
            DN.Rows.Add(4, "Aditta Chakraborty", "Abdal Clinic", "Kidni Opration", "013333321");
            DN.Rows.Add(4, "Tamanna", "Abdal Clinic", "Sizer", "013432323");


        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label2.Text = DC.Rows[comboBox1.SelectedIndex]["Name"].ToString();
            label8.Text = DC.Rows[comboBox1.SelectedIndex]["Location"].ToString();
            label6.Text = DC.Rows[comboBox1.SelectedIndex]["Routing Number"].ToString();

            ss = DN.Select("CID = " + DC.Rows[comboBox1.SelectedIndex]["CID"]).CopyToDataTable();

            comboBox2.DataSource = ss;
            comboBox2.DisplayMember = "Name";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DoctorCenter();
            DoctorName();

            comboBox1.DataSource = DC;
            comboBox1.DisplayMember = "Name";

           
            
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            label11.Text = DN.Rows[comboBox2.SelectedIndex]["Name"].ToString();
            label5.Text = DN.Rows[comboBox2.SelectedIndex]["Spicallist"].ToString();
            label7.Text = DN.Rows[comboBox2.SelectedIndex]["NO"].ToString();
        }
    }
}
