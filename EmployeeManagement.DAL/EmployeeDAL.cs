using Microsoft.Data.SqlClient;

namespace EmployeeManagement.DAL
{
    public class EmployeeDAL
    {
        private readonly string connectionString;

        public EmployeeDAL(string connection)
        {
            connectionString = connection;
        }

        public int InsertEmployee(
            string code, string name, string phone, string gender, string email, string role,
            string address, DateTime dob, decimal salary)
        {
            try
            {


                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"insert into EmployeeMaster (Code,Name,Phone,Gender,Email,Role,Address,DOB,Salary) values (@Code,@Name,@Phone,@Gender,@Email,@Role,@Address,@DOB,@Salary)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Code", code);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Role", role);
                        cmd.Parameters.AddWithValue("@Address", address);
                        cmd.Parameters.AddWithValue("@DOB", dob);
                        cmd.Parameters.AddWithValue("@Salary", salary);
                        con.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Employee Insert Failed: " + ex.Message);
            }
        }
    }
}
