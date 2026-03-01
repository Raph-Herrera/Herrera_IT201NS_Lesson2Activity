using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Herrera_IT201NS_Lesson2Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Browse_but_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select an Image";
            ofd.Filter = "Image Files|.jpg;.jpeg;.png;.bmp;*.gif";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void Programs_cbox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Programs_cbox.Items.Add("BS Computer Engineering");
            Programs_cbox.Items.Add("BS Civil Engineering");
            Programs_cbox.Items.Add("BS Electrical Engineering");
            Programs_cbox.Items.Add("BS Mechanical Engineering");
            Programs_cbox.Items.Add("BS Industrial Engineering");
        }

        private void NewCan_but_Click(object sender, EventArgs e)
        {
            StudentName_txt.Clear(); 
            StudentNumber_txt.Clear(); 
            Scholar_txt.Clear(); 
            CiscoLabFee1_txt.Clear(); 
            CiscoLabFee2_txt.Clear(); 
            CompLabFee_txt.Clear(); 
            CourseCode1_txt.Clear(); 
            CourseDesc1_txt.Clear(); 
            CourseNumber_txt.Clear(); 
            CreditUnits1_txt.Clear(); 
            Day1_txt.Clear(); 
            ExamBookletFee_txt.Clear(); 
            ExamBooklet_txt.Clear(); 
            LaboratoryFee_txt.Clear();
            Time1_txt.Clear();
            TotalMiscFee1_txt.Clear();
            TotalMiscFee2_txt.Clear();
            TotalNumOfUnits1_txt.Clear();
            TotalNumOfUnits2_txt.Clear();
            TotalOtherSchoolFees_txt.Clear();
            TotalTuitionAndFee1_txt.Clear();
            TotalTuitionAndFee2_txt.Clear();
            TotalTuitionFee1_txt.Clear();
            UnitLaboratory_txt.Clear();
            UnitLecture_txt.Clear();
            YearLevel_txt.Clear();
        }

        private void Submit_but_Click(object sender, EventArgs e)
        {
            CourseCode2_lb.Items.Add(CourseCode1_txt.Text);
            CourseDesc2_lb.Items.Add(CourseDesc1_txt.Text);
            CreditUnits_lb.Items.Add(CreditUnits1_txt.Text);
            Day2_lb.Items.Add(Day1_txt.Text);
            number_lb.Items.Add(CourseNumber_txt.Text);
            Time2_lb.Items.Add(Time1_txt.Text);
            UnitLab_lb.Items.Add(UnitLaboratory_txt.Text);
            UnitLec_lb.Items.Add(UnitLecture_txt.Text);
        }
    }
}
