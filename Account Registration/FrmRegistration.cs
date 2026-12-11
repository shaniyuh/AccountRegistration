using System;
using System.Drawing;
using System.Windows.Forms;

namespace Account_Registration
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.FlatAppearance.BorderColor = Color.Blue;
            btnNext.FlatAppearance.BorderSize = 2;

            // Enable type-ahead suggestions in the program combo box
            cbprogram.DropDownStyle = ComboBoxStyle.DropDown;
            cbprogram.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbprogram.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            StudentInfoClass.StudentNo = long.Parse(txtStudent.Text);
            StudentInfoClass.Program = cbprogram.Text;
            StudentInfoClass.LastName = txtLastName.Text;
            StudentInfoClass.FirstName = txtFirstName.Text;
            StudentInfoClass.MiddleName = txtMiddleName.Text;
            StudentInfoClass.Age = long.Parse(txtAge.Text);
            StudentInfoClass.ContactNo = long.Parse(txtContact.Text);
            StudentInfoClass.Address = txtAddress.Text;

            FrmConfirm confirmForm = new FrmConfirm();

            if (confirmForm.ShowDialog() == DialogResult.OK)
            {
                ClearFields();
            }
        }

        private void ClearFields()
        {
            txtStudent.Clear();
            cbprogram.SelectedIndex = -1;
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtAge.Clear();
            txtContact.Clear();
            txtAddress.Clear();

            txtStudent.Focus();
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtStudent = new TextBox();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            txtMiddleName = new TextBox();
            txtAge = new TextBox();
            txtContact = new TextBox();
            txtAddress = new TextBox();
            btnNext = new Button();
            cbprogram = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 32);
            label1.Name = "label1";
            label1.Size = new Size(87, 20);
            label1.TabIndex = 0;
            label1.Text = "Student No.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(208, 32);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 1;
            label2.Text = "Program:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 95);
            label3.Name = "label3";
            label3.Size = new Size(82, 20);
            label3.TabIndex = 2;
            label3.Text = "Last Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(208, 95);
            label4.Name = "label4";
            label4.Size = new Size(83, 20);
            label4.TabIndex = 3;
            label4.Text = "First Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(397, 95);
            label5.Name = "label5";
            label5.Size = new Size(103, 20);
            label5.TabIndex = 4;
            label5.Text = "Middle Name:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(19, 163);
            label6.Name = "label6";
            label6.Size = new Size(39, 20);
            label6.TabIndex = 5;
            label6.Text = "Age:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(154, 163);
            label7.Name = "label7";
            label7.Size = new Size(87, 20);
            label7.TabIndex = 6;
            label7.Text = "Contact No.";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 235);
            label8.Name = "label8";
            label8.Size = new Size(65, 20);
            label8.TabIndex = 7;
            label8.Text = "Address:";
            // 
            // txtStudent
            // 
            txtStudent.Location = new Point(17, 55);
            txtStudent.Name = "txtStudent";
            txtStudent.Size = new Size(183, 27);
            txtStudent.TabIndex = 8;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(17, 118);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(183, 27);
            txtLastName.TabIndex = 9;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(208, 118);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(183, 27);
            txtFirstName.TabIndex = 10;
            // 
            // txtMiddleName
            // 
            txtMiddleName.Location = new Point(397, 118);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(183, 27);
            txtMiddleName.TabIndex = 11;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(19, 186);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(118, 27);
            txtAge.TabIndex = 12;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(154, 186);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(183, 27);
            txtContact.TabIndex = 13;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(19, 258);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(342, 71);
            txtAddress.TabIndex = 14;
            // 
            // btnNext
            // 
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNext.Location = new Point(210, 355);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(94, 29);
            btnNext.TabIndex = 15;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // cbprogram
            // 
            cbprogram.FormattingEnabled = true;
            cbprogram.Items.AddRange(new object[] { "Bachelor of Science in Information Technology", "Bachelor of Science in Computer Engineer", "Bachelor of Science in Computer Science", "Bachelor of Science in Hospitality Management", "Bachelor of Science in Tourism Management" });
            cbprogram.Location = new Point(210, 54);
            cbprogram.Name = "cbprogram";
            cbprogram.Size = new Size(342, 28);
            cbprogram.TabIndex = 16;
            // 
            // FrmRegistration
            // 
            ClientSize = new Size(612, 418);
            Controls.Add(cbprogram);
            Controls.Add(btnNext);
            Controls.Add(txtAddress);
            Controls.Add(txtContact);
            Controls.Add(txtAge);
            Controls.Add(txtMiddleName);
            Controls.Add(txtFirstName);
            Controls.Add(txtLastName);
            Controls.Add(txtStudent);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmRegistration";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registration";
            ResumeLayout(false);
            PerformLayout();

        }

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtStudent;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private TextBox txtMiddleName;
        private TextBox txtAge;
        private TextBox txtContact;
        private TextBox txtAddress;
        private Button btnNext;
        private ComboBox cbprogram;
        private Label label8;
    }
}