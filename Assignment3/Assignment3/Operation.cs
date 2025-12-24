using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment3
{
    public partial class Operation : Form
    {
        AdvanceProgrammingEntities db = new AdvanceProgrammingEntities();
        public Operation()
        {
            InitializeComponent();
        }

        private void btnYearWiseStudent_Click(object sender, EventArgs e)
        {
            string p = @"^\d{4}$";

            if (string.IsNullOrEmpty(txtYear.Text) || !Regex.IsMatch(txtYear.Text, p))
            {
                MessageBox.Show("Enter a valid 4-digit year!", "Confirm Exit", MessageBoxButtons.OK, MessageBoxIcon.Question);
                return;
            }

            var students = db.Assignment3
                                  .Where(s => s.ARID_Number.StartsWith(txtYear.Text))
                                  .ToList();

            listBox1.Items.Clear();
            if (students != null)
            {
                foreach (var x in students)
                {
                    listBox1.Items.Add(x.ARID_Number + " | " + x.Email);
                }
            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            List<Assignment3> results = new List<Assignment3>();

            if (string.IsNullOrEmpty(searchText))
            {
                MessageBox.Show("Enter a search term!", "Search", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (Regex.IsMatch(searchText, "^\\d{4}$"))
            {
                results = db.Assignment3
                            .Where(s => s.ARID_Number.Contains(searchText))
                            .ToList();
            }
            else if (Regex.IsMatch(searchText, "^[A-Za-z]+$"))
            {
                results = db.Assignment3
                            .Where(s => s.Email.Contains(searchText))
                            .ToList();
            }
            else
            {
                results = db.Assignment3
                            .Where(s => s.ARID_Number.Contains(searchText) ||
                                        s.Email.Contains(searchText))
                            .ToList();
            }

            listBox1.Items.Clear();

            if (results.Count == 0)
            {
                MessageBox.Show("Record Does Not Exits", "Search", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (results != null)
            {
                foreach (var x in results)
                {
                    listBox1.Items.Add(x.ARID_Number + " | " + x.Email);
                }
            }
        }

        private void Operation_Load(object sender, EventArgs e)
        {

        }

        private void btnSortByArid_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            var sorted = db.Assignment3
                  .OrderBy(s => s.ARID_Number)
                  .Select(s => new
                  {
                      s.ARID_Number,
                      s.Email,
                  })
                  .ToList();
            if (sorted != null)
            {
                foreach (var x in sorted)
                {
                    listBox1.Items.Add(x.ARID_Number + " | " + x.Email);
                }
            }
        }

        private void btnSortDEC_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            var sortedStudents = db.Assignment3
                          .OrderByDescending(s => s.Email)  // LINQ OrderByDescending
                          .ToList();
            if (sortedStudents != null)
            {
                foreach (var x in sortedStudents)
                {
                    listBox1.Items.Add(x.ARID_Number + " | " + x.Email);
                }
            }
        }

        private void btnCountPerYear_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            string pattern = @"^\d{4}$";

            if (string.IsNullOrEmpty(txtYear1.Text) || !Regex.IsMatch(txtYear1.Text, pattern))
            {
                MessageBox.Show("Enter a valid 4-digit year!", "Input Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string searchYear = txtYear1.Text;

            try
            {
                int yearCount = db.Assignment3
                                 .Count(s => s.ARID_Number.StartsWith(searchYear));
                string result = $"Students admitted in {searchYear}:\n\n";
                result += $"Total: {yearCount} student(s)";

                if (yearCount > 0)
                {
                    var students = db.Assignment3
                                    .Where(s => s.ARID_Number.StartsWith(searchYear))
                                    .Select(s => new
                                    {
                                        s.ARID_Number,
                                        s.Email
                                    })
                                    .ToList();
                    foreach (var x in students)
                    {
                        listBox1.Items.Add(x.ARID_Number + " | " + x.Email);
                    }
                }

                MessageBox.Show(result, $"Admission Year: {searchYear}",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}