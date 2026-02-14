using Fourth_class.Pages.Module;
using Fourth_class.Pages.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Fourth_class.Pages
{
    public class MedicalExamsModel : PageModel
    {
        private readonly EmployerService _employerService;
        public List<Employer> Employers => _employerService.GetAll();
        public List<MedicalExam> Exams => _exams;

        public static List<MedicalExam> _exams = new List<MedicalExam>();


        [BindProperty]
        public MedicalExam NewExam { get; set; }

        public MedicalExamsModel(EmployerService employerService)
        {
            _employerService = employerService;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            string? errorMsg = null;
            bool success = true;
            if (NewExam.EmployerId == 0 || string.IsNullOrEmpty(NewExam.ExamDate))
            {
                return Page();
            }
            var employer = _employerService.GetAll().FirstOrDefault(e => e.Id == NewExam.EmployerId);

            if (employer != null)
            {
                DateTime hireDate = DateTime.Parse(employer.Hired);
                DateTime examDate = DateTime.Parse(NewExam.ExamDate);

                if (examDate < hireDate)
                {
                    success = false;
                    errorMsg = $"Помилка: Дата огляду ({examDate:dd.MM.yyyy}) не може бути раніше дати найму ({hireDate:dd.MM.yyyy})!";
                    return new JsonResult(new { success, error = errorMsg });
                }
            }
            NewExam.Id = _exams.Count + 1;
            _exams.Add(NewExam);

            return new JsonResult(new
            {
                success = success,
                error = errorMsg
            });
        }
    }
}