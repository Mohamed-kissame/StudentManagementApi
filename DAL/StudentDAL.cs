using System.Data;
using Microsoft.Data.SqlClient;
using Models;

namespace DAL
{
    public class StudentDAL
    {

        private readonly string _connectionString;

        public StudentDAL(string connectionString)
        {
            _connectionString = connectionString;
        }


        public async Task<List<Student>> GetAllStudentsAsync()
        {

            List<Student> students = new List<Student>();

            await using SqlConnection connection = new SqlConnection(_connectionString);
            await using SqlCommand command = new SqlCommand("dbo.sp_Students_GetAll", connection);

            command.CommandType = System.Data.CommandType.StoredProcedure;

            await connection.OpenAsync();

            await using SqlDataReader reader = await command.ExecuteReaderAsync();

            while(await reader.ReadAsync())
            {
                students.Add(MapStudent(reader));
            }

            return students;

        }

        public async Task<Student?> GetStudentByIDAsync(int StudentID)
        {

            try
            {

                await using SqlConnection connection = new SqlConnection(_connectionString);
                await using SqlCommand command = new SqlCommand("dbo.sp_Students_GetByID", connection);

                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add("@StudentID", System.Data.SqlDbType.Int).Value = StudentID;

                await connection.OpenAsync();

                await using SqlDataReader reader = await command.ExecuteReaderAsync();

                if(await reader.ReadAsync())
                {
                    return MapStudent(reader);
                }

                return null;

            }
            catch (Exception ex)
            {
               
                throw new Exception("An error occurred while retrieving the student.", ex);


            }

           
        }

        public async Task<Student?> AddNewStudentAsync(string fullName, string Email, int Age, decimal Grade)
        {


            try
            {

                await using SqlConnection connection = new SqlConnection(_connectionString);
                await using SqlCommand command = new SqlCommand("dbo.sp_Students_Add", connection);

                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add("@FullName", System.Data.SqlDbType.NVarChar).Value = fullName;
                command.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar).Value = Email;
                command.Parameters.Add("@Age", System.Data.SqlDbType.Int).Value = Age;
                command.Parameters.Add("@Grade", System.Data.SqlDbType.Decimal).Value = Grade;

                SqlParameter NewstudentID = new SqlParameter
                {
                    ParameterName = "@NewStudentID",
                    SqlDbType = SqlDbType.Int, 
                    Direction = ParameterDirection.Output
                };

                command.Parameters.Add(NewstudentID);
              

                await connection.OpenAsync();

                await command.ExecuteNonQueryAsync();

                int NewStudentIDValue = (int)NewstudentID.Value;
               

                if(NewStudentIDValue > 0 )
                {
                    return await GetStudentByIDAsync(NewStudentIDValue);
                }

                return null;


            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while adding the student. Details: {ex.Message}", ex);
            }
        }

        public async Task<bool> EmailExistsAsync(string email)
        {

            bool result = false;

            try
            {
                await using SqlConnection connection = new SqlConnection(_connectionString);
                await using SqlCommand command = new SqlCommand("dbo.CheckEmailExists", connection);

                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.Add("@EmailToCheck", System.Data.SqlDbType.NVarChar).Value = email;

                SqlParameter emailExistsParam = new SqlParameter
                {
                    ParameterName = "@IsExisting",
                    SqlDbType = System.Data.SqlDbType.Bit,
                    Direction = System.Data.ParameterDirection.Output
                };

                command.Parameters.Add(emailExistsParam);

                await connection.OpenAsync();

                await command.ExecuteNonQueryAsync();


                 result = (bool)emailExistsParam.Value;


            }
            catch(Exception ex)
            {
                throw new Exception("An error occurred while checking the email.", ex);
            }

            return result;


        }

        public async Task<Student?> UpdateStudentAsync(int studentId, string fullName, string email, int age, decimal grade)
        {

            bool IsSuccess = false;

            try
            {

                await using SqlConnection connection = new SqlConnection(_connectionString);
                await using SqlCommand command = new SqlCommand("Sp_Update_Student", connection);

                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@StudentID", studentId);
                command.Parameters.AddWithValue("@FullName", fullName);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Age", age);
                command.Parameters.AddWithValue("@Grade", grade);

                SqlParameter IsUpdated = new SqlParameter
                {
                    ParameterName = "@IsUpdated",
                    SqlDbType = System.Data.SqlDbType.Bit,
                    Direction = System.Data.ParameterDirection.Output
                };

                command.Parameters.Add(IsUpdated);

                await connection.OpenAsync();

                await command.ExecuteNonQueryAsync();


                IsSuccess = (bool)IsUpdated.Value;

                if(IsSuccess)
                {
                    return await GetStudentByIDAsync(studentId) ?? throw new Exception("Student not found after update.");
                }
                else
                {
                    throw new Exception("Update operation failed.");
                }


            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while updating the student. Details: {ex.Message}", ex);
            }

           
        }

        public async Task<bool> DeleteStudentAsync(int studentId)
        {
            bool IsSuccess = false;
            try
            {
                await using SqlConnection connection = new SqlConnection(_connectionString);

                await using SqlCommand command = new SqlCommand("dbo.sp_Students_Delete", connection);

                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@StudentID", studentId);

                SqlParameter IsDeleted = new SqlParameter
                {
                    ParameterName = "@IsDeleted",
                    SqlDbType = System.Data.SqlDbType.Bit,
                    Direction = System.Data.ParameterDirection.Output
                };

                command.Parameters.Add(IsDeleted);

                await connection.OpenAsync();

                await command.ExecuteNonQueryAsync();

                IsSuccess = (bool)IsDeleted.Value;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while deleting the student. Details: {ex.Message}", ex);
            }
            return IsSuccess;
        }

        private static Student MapStudent(SqlDataReader reader)
        {
            return new Student
            {
                StudentID = Convert.ToInt32(reader["StudentID"]),
                StudentCode = Convert.ToString(reader["StudentCode"]) ?? string.Empty,
                FullName = Convert.ToString(reader["FullName"]) ?? string.Empty,
                Email = Convert.ToString(reader["Email"]) ?? string.Empty,
                Age = Convert.ToInt32(reader["Age"]),
                Grade = Convert.ToDecimal(reader["Grade"]),
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                UpdatedAt = reader["UpdatedAt"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(reader["UpdatedAt"])
            };
        }

       

    }
}
