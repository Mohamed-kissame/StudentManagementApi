using DAL;
using Models;
namespace BLL

{
    public class StudentService
    {

        private readonly StudentDAL _studentDAL;

        public StudentService(StudentDAL studentDAL)
        {
            _studentDAL = studentDAL;
        }

        private bool IsValidFullName(string Fullname)
        {
            return !string.IsNullOrEmpty(Fullname) && Fullname.Length <= 100;
        }

        private bool IsValidEmail(string Email)
        {
            return !string.IsNullOrWhiteSpace(Email) && Email.Contains("@");
        }

        private bool IsValidAge(int Age)
        {
            return Age >= 5 && Age <= 100;
        }

        private bool IsValidGrade(decimal Grade)
        {
            return Grade >= 0 && Grade <= 20;
        }

        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await _studentDAL.GetAllStudentsAsync();
        }

        public async Task<Student?> GetStudentByIDAsync(int StudentID)
        {
            return await _studentDAL.GetStudentByIDAsync(StudentID);
        }

        private async Task<bool> CheckEmailAsync(string Email)
        {
            return await _studentDAL.EmailExistsAsync(Email);
        }

        public async Task<Student> AddNewStudentAsync(string Fullname , string Email , int Age , decimal Grade)
        {

            if(!IsValidFullName(Fullname))
            {
                throw new ArgumentException("Invalid Full Name");
            }

            if(!IsValidEmail(Email))
            {
                throw new ArgumentException("Invalid Email should contain @");
            }

            if (!IsValidAge(Age))
            {
                throw new ArgumentException("Invalid Age it should be between 5 and 100");
            }

            if(!IsValidGrade(Grade))
            {
                throw new ArgumentException("Invalid Grade it should be between 0 and 20");
            }

            if(await CheckEmailAsync(Email))
            {
                throw new InvalidOperationException("Email already exists");
            }

            Student? student = await _studentDAL.AddNewStudentAsync(Fullname, Email, Age, Grade);

            if (student == null)
            {
                throw new Exception("Failed to add new student");
               
            }

            return student;


        }

        public async Task<Student> UpdateStudentAsync(int studentId, string fullName, string email, int age, decimal grade)
        {
            if (!IsValidFullName(fullName))
            {
                throw new ArgumentException("Invalid Full Name");
            }

            if (!IsValidEmail(email))
            {
                throw new ArgumentException("Invalid Email should contain @");
            }

            if (!IsValidAge(age))
            {
                throw new ArgumentException("Invalid Age it should be between 5 and 100");
            }

            if (!IsValidGrade(grade))
            {
                throw new ArgumentException("Invalid Grade it should be between 0 and 20");
            }

            Student? existingStudent = await _studentDAL.GetStudentByIDAsync(studentId);

            if (existingStudent == null)
            {
                throw new KeyNotFoundException($"Student with ID {studentId} was not found.");
            }

            bool emailChanged = !string.Equals(existingStudent.Email, email, StringComparison.OrdinalIgnoreCase);

            if (emailChanged && await CheckEmailAsync(email))
            {
                throw new InvalidOperationException("Email already exists");
            }

            Student? updatedStudent = await _studentDAL.UpdateStudentAsync(studentId, fullName, email, age, grade);

            if (updatedStudent == null)
            {
                throw new Exception("Failed to update student");
            }

            return updatedStudent;
        }

        public async Task<bool> DeleteStudentAsync(int StudentID)
        {
            Student? existingStudent = await _studentDAL.GetStudentByIDAsync(StudentID);
            if (existingStudent == null)
            {
                throw new KeyNotFoundException($"Student with ID {StudentID} was not found.");
            }
            bool isDeleted = await _studentDAL.DeleteStudentAsync(StudentID);
            if (!isDeleted)
            {
                throw new Exception("Failed to delete student");
            }
            return isDeleted;
        }




    }
}
