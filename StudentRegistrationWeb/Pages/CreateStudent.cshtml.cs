using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;

namespace StudentRegistrationWeb.Pages
{
    public class CreateStudentModel : PageModel
    {
        private readonly IConfiguration _configuration; 
        public CreateStudentModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        // Initialize properties to avoid null errors
        [BindProperty]
        public Student NewStudent { get; set; } = new Student();

        public List<SelectListItem> GenderOptions { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> CourseOptions { get; set; } = new List<SelectListItem>();
        public string? Message { get; set; } // Nullable string

        public void OnGet()
        {
            // Populate dropdown options
            GenderOptions = new List<SelectListItem>
            {
                new SelectListItem { Value = "Male", Text = "Male" },
                new SelectListItem { Value = "Female", Text = "Female" },
                new SelectListItem { Value = "Other", Text = "Other" }
            };

            CourseOptions = new List<SelectListItem>
            {
                new SelectListItem { Value = "Computer Science", Text = "Computer Science" },
                new SelectListItem { Value = "Mathematics", Text = "Mathematics" },
                new SelectListItem { Value = "Physics", Text = "Physics" }
            };
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                // Repopulate dropdowns if validation fails
                OnGet();
                return Page();
            }

            string connectionString = _configuration.GetConnectionString("StudentDBConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Students (StudentID, FullName, Gender, Course, ContactNumber) " +
                                   "VALUES (@id, @name, @gender, @course, @contact)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", NewStudent.StudentID ?? "");
                        cmd.Parameters.AddWithValue("@name", NewStudent.FullName ?? "");
                        cmd.Parameters.AddWithValue("@gender", NewStudent.Gender ?? "");
                        cmd.Parameters.AddWithValue("@course", NewStudent.Course ?? "");
                        cmd.Parameters.AddWithValue("@contact", NewStudent.ContactNumber ?? "");

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                Message = "Student Registered Successfully!";
                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                Message = $"Error: {ex.Message}";
                OnGet(); // Reload dropdowns
                return Page();
            }
        }
    }

    public class Student
    {
        [Required(ErrorMessage = "Student ID is required")]
        public string? StudentID { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "Please select a gender")]
        public string? Gender { get; set; }

        [Required(ErrorMessage = "Please select a course")]
        public string? Course { get; set; }

        [Required(ErrorMessage = "Contact Number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        public string? ContactNumber { get; set; }
    }
}   