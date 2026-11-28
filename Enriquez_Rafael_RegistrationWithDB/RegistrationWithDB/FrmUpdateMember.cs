using System;
using System.Windows.Forms;

namespace RegistrationWithDB
{
    public partial class FrmUpdateMember : Form
    {
        // I pass the query object from the main form so both forms use the same one
        private ClubRegistrationQuery clubRegistrationQuery;

        public FrmUpdateMember(ClubRegistrationQuery query)
        {
            InitializeComponent();
            clubRegistrationQuery = query;
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            // fill the Student ID combo box with all the IDs in the database
            foreach (long id in clubRegistrationQuery.GetStudentIds())
            {
                cmbStudentID.Items.Add(id);
            }
        }

        // when a student ID is picked, show all the info of that student in the fields
        private void cmbStudentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStudentID.SelectedItem == null)
            {
                return;
            }

            long studentId = Convert.ToInt64(cmbStudentID.SelectedItem);

            if (clubRegistrationQuery.GetMember(studentId))
            {
                txtLastName.Text = clubRegistrationQuery._LastName;
                txtFirstName.Text = clubRegistrationQuery._FirstName;
                txtMiddleName.Text = clubRegistrationQuery._MiddleName;
                txtAge.Text = clubRegistrationQuery._Age.ToString();
                cmbGender.Text = clubRegistrationQuery._Gender;
                cmbProgram.Text = clubRegistrationQuery._Program;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // need to pick a student first
            if (cmbStudentID.SelectedItem == null)
            {
                MessageBox.Show("Please select a Student ID first.", "No Student Selected",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // check for empty fields
            if (txtLastName.Text.Trim() == "" || txtFirstName.Text.Trim() == "" ||
                txtMiddleName.Text.Trim() == "" || txtAge.Text.Trim() == "" ||
                cmbGender.SelectedIndex == -1 || cmbProgram.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all the fields.", "Missing Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int age;
            if (!int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Age should be a number.", "Invalid Input",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long studentId = Convert.ToInt64(cmbStudentID.SelectedItem);

            try
            {
                bool updated = clubRegistrationQuery.UpdateMember(studentId, txtFirstName.Text.Trim(),
                                    txtMiddleName.Text.Trim(), txtLastName.Text.Trim(), age,
                                    cmbGender.Text, cmbProgram.Text);

                if (updated)
                {
                    MessageBox.Show("Member updated successfully!", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // closing the form makes the main form refresh the grid
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No record was updated.", "Update Failed",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
