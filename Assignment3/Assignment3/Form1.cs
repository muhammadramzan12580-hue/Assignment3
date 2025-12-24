using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment3
{
    public partial class Form1 : Form
    {
        AdvanceProgrammingEntities db=new AdvanceProgrammingEntities();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            string inputPath = @"E:\SEMESTER 4\C#(Advance Programming)\Assignments & Task\Assignment Solved Code\Assginemnt 3 SolvedAssignment\Student_data.txt";
            string invalidPath = @"E:\SEMESTER 4\C#(Advance Programming)\Assignments & Task\Assignment Solved Code\Assginemnt 3 SolvedAssignment\Invalid_entries.txt";

            string pAridNumber = @"^\d{4}-arid-\d{4}$";
            string pEmail = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            
            StreamReader s = new StreamReader(inputPath);
            StreamWriter sw = new StreamWriter(invalidPath, true);
            string sline;

            while ((sline = s.ReadLine()) != null)
            {
                string[] data = sline.Split('|');

                if (data.Length == 2)
                {
                    string arid = data[0].Trim();
                    string email = data[1].Trim();
                    if (Regex.IsMatch(data[0], pAridNumber) &&
                        Regex.IsMatch(data[1], pEmail))
                    {
                        db.Assignment3.Add(new Assignment3
                        {
                            ARID_Number = data[0],
                            Email = data[1]
                        });
                    }
                    else
                    {
                        sw.WriteLine(arid+"|"+email);
                    }
                }
            }

            sw.Close();
            s.Close();
            db.SaveChanges();
            DialogResult res = MessageBox.Show("SuccessFully Validate your Record","Exit",
                MessageBoxButtons.OK,
                MessageBoxIcon.Stop);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Operation p = new Operation();
            p.Show();
            this.Hide();
        }
    } 
}

