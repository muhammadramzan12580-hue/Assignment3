namespace Assignment3
{
    partial class Operation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.btnYearWiseStudent = new System.Windows.Forms.Button();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblArid = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnSortByArid = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtYear1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCountPerYear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(583, 63);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(383, 276);
            this.listBox1.TabIndex = 0;
            // 
            // btnYearWiseStudent
            // 
            this.btnYearWiseStudent.Location = new System.Drawing.Point(391, 56);
            this.btnYearWiseStudent.Name = "btnYearWiseStudent";
            this.btnYearWiseStudent.Size = new System.Drawing.Size(90, 29);
            this.btnYearWiseStudent.TabIndex = 1;
            this.btnYearWiseStudent.Text = "Year Wise";
            this.btnYearWiseStudent.UseVisualStyleBackColor = true;
            this.btnYearWiseStudent.Click += new System.EventHandler(this.btnYearWiseStudent_Click);
            // 
            // txtYear
            // 
            this.txtYear.Location = new System.Drawing.Point(155, 63);
            this.txtYear.Name = "txtYear";
            this.txtYear.Size = new System.Drawing.Size(212, 22);
            this.txtYear.TabIndex = 2;
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Location = new System.Drawing.Point(12, 69);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(70, 16);
            this.lblYear.TabIndex = 3;
            this.lblYear.Text = "Enter Year";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(155, 110);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(212, 22);
            this.txtSearch.TabIndex = 2;
            // 
            // lblArid
            // 
            this.lblArid.AutoSize = true;
            this.lblArid.Location = new System.Drawing.Point(12, 110);
            this.lblArid.Name = "lblArid";
            this.lblArid.Size = new System.Drawing.Size(118, 16);
            this.lblArid.TabIndex = 3;
            this.lblArid.Text = "Enter ARID#/Email";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(391, 103);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 31);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnSortByArid
            // 
            this.btnSortByArid.Location = new System.Drawing.Point(391, 214);
            this.btnSortByArid.Name = "btnSortByArid";
            this.btnSortByArid.Size = new System.Drawing.Size(126, 27);
            this.btnSortByArid.TabIndex = 5;
            this.btnSortByArid.Text = "SortASC By Arid ";
            this.btnSortByArid.UseVisualStyleBackColor = true;
            this.btnSortByArid.Click += new System.EventHandler(this.btnSortByArid_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(391, 262);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(126, 27);
            this.button1.TabIndex = 5;
            this.button1.Text = "SortDEC By Email";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnSortDEC_Click);
            // 
            // txtYear1
            // 
            this.txtYear1.Location = new System.Drawing.Point(155, 155);
            this.txtYear1.Name = "txtYear1";
            this.txtYear1.Size = new System.Drawing.Size(212, 22);
            this.txtYear1.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 161);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Enter Year";
            // 
            // btnCountPerYear
            // 
            this.btnCountPerYear.Location = new System.Drawing.Point(391, 154);
            this.btnCountPerYear.Name = "btnCountPerYear";
            this.btnCountPerYear.Size = new System.Drawing.Size(126, 23);
            this.btnCountPerYear.TabIndex = 6;
            this.btnCountPerYear.Text = "Count Per Year ";
            this.btnCountPerYear.UseVisualStyleBackColor = true;
            this.btnCountPerYear.Click += new System.EventHandler(this.btnCountPerYear_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(876, 345);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(81, 41);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Operation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(978, 398);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnCountPerYear);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnSortByArid);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblArid);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.txtYear1);
            this.Controls.Add(this.txtYear);
            this.Controls.Add(this.btnYearWiseStudent);
            this.Controls.Add(this.listBox1);
            this.Name = "Operation";
            this.Text = "Operation";
            this.Load += new System.EventHandler(this.Operation_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button btnYearWiseStudent;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblArid;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSortByArid;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtYear1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCountPerYear;
        private System.Windows.Forms.Button btnExit;
    }
}