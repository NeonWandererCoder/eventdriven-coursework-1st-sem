using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RegistrationWithDB
{
    // this class holds all the database code so the forms stay clean
    public class ClubRegistrationQuery
    {
        // private stuff for the connection (see Table 2)
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
        private SqlDataAdapter sqlAdapter;
        private SqlDataReader sqlReader;

        // public so the forms can bind the grid to them
        public DataTable dataTable;
        public BindingSource bindingSource;

        private string connectionString;

        // these store the values of one member (used when loading data in the update form)
        public string _FirstName, _MiddleName, _LastName, _Gender, _Program;
        public int _Age;

        public ClubRegistrationQuery()
        {
            // NOTE: replace this with the connection string from the ClubDB properties
            // (right-click ClubDB.mdf in Server Explorer > Properties) if yours is different
            connectionString =
                @"Data Source=ANNEX-PC00;Initial Catalog=ClubDbEnriquez;User ID=enriquez.287395;Password=123456;Encrypt=True;TrustServerCertificate=True";

            sqlConnect = new SqlConnection(connectionString);

            dataTable = new DataTable();
            bindingSource = new BindingSource();
        }

        // selects all the members and puts them in the binding source for the DataGridView
        public bool DisplayList()
        {
            string ViewClubMembers = "SELECT StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers";

            sqlAdapter = new SqlDataAdapter(ViewClubMembers, sqlConnect);

            dataTable.Clear();
            sqlAdapter.Fill(dataTable);
            bindingSource.DataSource = dataTable;

            return true;
        }

        // inserts a new student in the table
        public bool RegisterStudent(int ID, long StudentID, string FirstName, string MiddleName,
                                    string LastName, int Age, string Gender, string Program)
        {
            // I listed the column names here so it won't break if the column order changes
            sqlCommand = new SqlCommand("INSERT INTO ClubMembers (ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program) " +
                                        "VALUES(@ID, @StudentID, @FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)", sqlConnect);

            sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
            // the given code had an extra @RegistrationID and the StudentID was VarChar,
            // so I removed the extra one and changed it to BigInt to match the table
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;

            try
            {
                sqlConnect.Open();
                sqlCommand.ExecuteNonQuery();
            }
            finally
            {
                // always close the connection even if there is an error
                sqlConnect.Close();
            }

            return true;
        }

        // gets the biggest ID in the table so the counter in the form continues after the last record
        public int GetLastId()
        {
            int lastId = 0;
            sqlCommand = new SqlCommand("SELECT ISNULL(MAX(ID), 0) FROM ClubMembers", sqlConnect);

            try
            {
                sqlConnect.Open();
                lastId = Convert.ToInt32(sqlCommand.ExecuteScalar());
            }
            finally
            {
                sqlConnect.Close();
            }

            return lastId;
        }

        // gets all the student IDs for the combo box in the update form
        public List<long> GetStudentIds()
        {
            List<long> ids = new List<long>();
            sqlCommand = new SqlCommand("SELECT StudentId FROM ClubMembers", sqlConnect);

            try
            {
                sqlConnect.Open();
                sqlReader = sqlCommand.ExecuteReader();

                while (sqlReader.Read())
                {
                    ids.Add(Convert.ToInt64(sqlReader["StudentId"]));
                }

                sqlReader.Close();
            }
            finally
            {
                sqlConnect.Close();
            }

            return ids;
        }

        // finds one member by student ID and saves the details in the public variables
        public bool GetMember(long StudentID)
        {
            bool found = false;
            sqlCommand = new SqlCommand("SELECT FirstName, MiddleName, LastName, Age, Gender, Program " +
                                        "FROM ClubMembers WHERE StudentId = @StudentID", sqlConnect);
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;

            try
            {
                sqlConnect.Open();
                sqlReader = sqlCommand.ExecuteReader();

                if (sqlReader.Read())
                {
                    _FirstName = sqlReader["FirstName"].ToString();
                    _MiddleName = sqlReader["MiddleName"].ToString();
                    _LastName = sqlReader["LastName"].ToString();
                    _Age = Convert.ToInt32(sqlReader["Age"]);
                    _Gender = sqlReader["Gender"].ToString();
                    _Program = sqlReader["Program"].ToString();
                    found = true;
                }

                sqlReader.Close();
            }
            finally
            {
                sqlConnect.Close();
            }

            return found;
        }

        // updates the record of the selected student (challenge exercise)
        public bool UpdateMember(long StudentID, string FirstName, string MiddleName, string LastName,
                                 int Age, string Gender, string Program)
        {
            sqlCommand = new SqlCommand("UPDATE ClubMembers SET FirstName = @FirstName, MiddleName = @MiddleName, " +
                                        "LastName = @LastName, Age = @Age, Gender = @Gender, Program = @Program " +
                                        "WHERE StudentId = @StudentID", sqlConnect);

            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;

            int rowsAffected = 0;

            try
            {
                sqlConnect.Open();
                rowsAffected = sqlCommand.ExecuteNonQuery();
            }
            finally
            {
                sqlConnect.Close();
            }

            return rowsAffected > 0;
        }
    }
}
