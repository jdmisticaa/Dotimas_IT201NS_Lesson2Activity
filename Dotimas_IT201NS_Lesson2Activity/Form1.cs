using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dotimas_IT201NS_Lesson2Activity
{
    public partial class LessonActivity2 : Form
    {
        public LessonActivity2()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox25_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbProgram_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbProgram.Items.Add("BS Information Technology");
            cmbProgram.Items.Add("BS Computer Engineering");
            cmbProgram.Items.Add("BS Computer Science");
            cmbProgram.Items.Add("BS Electrical Engineering");
            cmbProgram.Items.Add("BS Mechanical Engineering");
        }

        private void txtStudName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtStudNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtYearLev_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpDateEnroll_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtScholar_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCourseNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTime_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDate_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCredUni_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTotalNoUni_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLabFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTotalTF_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTotalMF_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCiscoLF_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtExamBF_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnNewCancel_Click(object sender, EventArgs e)
        {
            txtStudName.Clear();
            txtStudNo.Clear();
            txtYearLev.Clear();
            txtScholar.Clear();
            cmbProgram.SelectedIndex = -1; 

            txtCourseNo.Clear();
            txtCourseCode.Clear();
            txtCourseDesc.Clear();
            txtUniLec.Clear();
            txtUniLab.Clear();
            txtTime.Clear();
            txtDate.Clear();

            dataGridView1.Rows.Clear();
      
            txtCredUni.Clear();
            txtTotalTF.Clear();
            txtMF.Clear();
            txtComLabFee.Clear();
            txtCiscoFee.Clear();
            txtExamBFee.Clear();

            txtStudName.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp)|*.jpg; *.jpeg; *.gif; *.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
 
                pictureBox1.Image = new Bitmap(open.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            double lecUnits = 0;
            double labUnits = 0;
            double.TryParse(txtUniLec.Text, out lecUnits);
            double.TryParse(txtUniLab.Text, out labUnits);

            double tuition = lecUnits * 1500;
            double labFee = labUnits * 2500;
            double totalMisc = labFee + 4500 + 2000 + 450;
            double grandTotal = tuition + totalMisc;

            txtTotalTF.Text = tuition.ToString("N2");        
            txtLabFee.Text = labFee.ToString("N2");          
            txtDisplayTotalNoUnit.Text = (lecUnits + labUnits).ToString();
            txtMF.Text = totalMisc.ToString("N2");      
            txtGrandTotal.Text = grandTotal.ToString("N2");   

            txtCiscoFee.Text = "4,500.00";
            txtOtherSF.Text = "2,000.00";
            txtExamBFee.Text = "450.00";
            txtComLabFee.Text = labFee.ToString("N2"); 
        }

        private void txtTF_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
