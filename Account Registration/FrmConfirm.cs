using System;
using System.Windows.Forms;

namespace Account_Registration
{
    public partial class FrmConfirm : Form
    {
        // Text Delegates
        private StudentInfoClass.DelegateText DelProgram;
        private StudentInfoClass.DelegateText DelLastName;
        private StudentInfoClass.DelegateText DelFirstName;
        private StudentInfoClass.DelegateText DelMiddleName;
        private StudentInfoClass.DelegateText DelAddress;

        // Number Delegates
        private StudentInfoClass.DelegateNumber DelNumAge;
        private StudentInfoClass.DelegateNumber DelNumContactNo;
        private StudentInfoClass.DelegateNumber DelStudNo;

        public FrmConfirm()
        {
            InitializeComponent();

            // Initialize Text Delegates
            DelProgram = new StudentInfoClass.DelegateText(StudentInfoClass.GetProgram);
            DelLastName = new StudentInfoClass.DelegateText(StudentInfoClass.GetLastName);
            DelFirstName = new StudentInfoClass.DelegateText(StudentInfoClass.GetFirstName);
            DelMiddleName = new StudentInfoClass.DelegateText(StudentInfoClass.GetMiddleName);
            DelAddress = new StudentInfoClass.DelegateText(StudentInfoClass.GetAddress);

            // Initialize Number Delegates
            DelNumAge = new StudentInfoClass.DelegateNumber(StudentInfoClass.GetAge);
            DelNumContactNo = new StudentInfoClass.DelegateNumber(StudentInfoClass.GetContactNo);
            DelStudNo = new StudentInfoClass.DelegateNumber(StudentInfoClass.GetStudentNo);

            // Form Events
            this.Load += FrmConfirm_Load;
            this.FormClosing += FrmConfirm_FormClosing;
        }

        private void FrmConfirm_Load(object sender, EventArgs e)
        {
            // Display Student Information
            lblStudentNo.Text = "Student No.: " + DelStudNo(StudentInfoClass.StudentNo).ToString();
            lblProgram.Text = "Program: " + DelProgram(StudentInfoClass.Program);
            lblLastName.Text = "Last Name: " + DelLastName(StudentInfoClass.LastName);
            lblFirstName.Text = "First Name: " + DelFirstName(StudentInfoClass.FirstName);
            lblMiddleName.Text = "Middle Name: " + DelMiddleName(StudentInfoClass.MiddleName);
            lblAge.Text = "Age: " + DelNumAge(StudentInfoClass.Age).ToString();
            lblContactNo.Text = "Contact No.: " + DelNumContactNo(StudentInfoClass.ContactNo).ToString();
            lblAddress.Text = "Address: " + DelAddress(StudentInfoClass.Address);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void FrmConfirm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
    }
}