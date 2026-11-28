using System;
using System.Windows.Forms;

namespace RegistrationWithDB
{
    public partial class FrmClubRegistration : Form
    {
        // variables from Table 3
        private ClubRegistrationQuery clubRegistrationQuery;
        private int ID, Age, count;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
        }

        // shows the list of members in the DataGridView
        private void RefreshListOfClubMembers()
        {
            clubRegistrationQuery.DisplayList();
            dataGridView.DataSource = clubRegistrationQuery.bindingSource;
        }

        // gives the next ID, goes up by 1 every transaction
        private int RegistrationID()
        {
            count++;
            return count;
        }

        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();

            // start the counter at the last ID in the table so the IDs don't repeat when I run the program again
            count = clubRegistrationQuery.GetLastId();

            RefreshListOfClubMembers();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // check first if there are empty fields
            if (txtStudentID.Text.Trim() == "" || txtLastName.Text.Trim() == "" ||
                txtFirstName.Text.Trim() == "" || txtMiddleName.Text.Trim() == "" ||
                txtAge.Text.Trim() == "" || cmbGender.SelectedIndex == -1 || cmbProgram.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all the fields first.", "Missing Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // make sure the student ID and age are really numbers
            if (!long.TryParse(txtStudentID.Text.Trim(), out StudentId))
            {
                MessageBox.Show("Student ID should be numbers only.", "Invalid Input",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtAge.Text.Trim(), out Age))
            {
                MessageBox.Show("Age should be a number.", "Invalid Input",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // assign the inputs to the variables
            FirstName = txtFirstName.Text.Trim();
            MiddleName = txtMiddleName.Text.Trim();
            LastName = txtLastName.Text.Trim();
            Gender = cmbGender.Text;
            Program = cmbProgram.Text;

            try
            {
                ID = RegistrationID();
                clubRegistrationQuery.RegisterStudent(ID, StudentId, FirstName, MiddleName,
                                                      LastName, Age, Gender, Program);

                MessageBox.Show("Student registered successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshListOfClubMembers();
            }
            catch (Exception ex)
            {
                // the counter already went up so bring it back if the insert failed
                count--;
                MessageBox.Show("Something went wrong: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // open the update form, then refresh the grid after it closes so the changes show up
            FrmUpdateMember frmUpdate = new FrmUpdateMember(clubRegistrationQuery);
            frmUpdate.ShowDialog();
            RefreshListOfClubMembers();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }
    }
}
