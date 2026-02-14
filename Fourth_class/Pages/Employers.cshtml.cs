using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Fourth_class.Pages.Module;
using Fourth_class.Pages.Service;
namespace Fourth_class.Pages
{
    public class EmployerModel : PageModel
    {
        private readonly EmployerService _employers;

        public List<Employer> Employers => _employers.GetAll();
        public List<MedicalExam> MedicalExams => MedicalExamsModel._exams;
        [BindProperty]
        public Employer CurrentEmployer { get; set; } = new Employer();
        public EmployerModel(EmployerService employers)
        {
            _employers = employers;
        }
        public void OnGet()
        {
        }
 
        public IActionResult OnPostAddOrUpdate()
        {
            string? errorMsg = null;
            bool success = true;

            try
            {
                if (
                    string.IsNullOrWhiteSpace(CurrentEmployer.First_Name) ||
                    string.IsNullOrWhiteSpace(CurrentEmployer.Last_Name) ||
                    string.IsNullOrWhiteSpace(CurrentEmployer.Middle_Name) ||
                    string.IsNullOrWhiteSpace(CurrentEmployer.Position) ||
                    string.IsNullOrWhiteSpace(CurrentEmployer.Department)
                    )
                {
                    success = false;
                    errorMsg = "Заповніть всі обов'язкові поля!";
                    return new JsonResult(new { success, error = errorMsg });
                }

                if (CurrentEmployer.Height < 0 || CurrentEmployer.Salary < 0 || CurrentEmployer.Children < 0)
                {
                    success = false;
                    errorMsg = "Числові поля не можуть бути від'ємними!";
                    return new JsonResult(new { success, error = errorMsg });
                }
                DateTime today = DateTime.Today;
                if (DateTime.Parse(CurrentEmployer.Birthday) > today)
                {
                    success = false;
                    errorMsg = "Дата народження не може бути у майбутньому!";
                    return new JsonResult(new { success, error = errorMsg });
                }

                if (DateTime.Parse(CurrentEmployer.Hired) > today)
                {
                    success = false;
                    errorMsg = "Дата приймання на роботу не може бути у майбутньому!";
                    return new JsonResult(new { success, error = errorMsg });
                }
                DateTime birthDate = DateTime.Parse(CurrentEmployer.Birthday);
                DateTime hireDate = DateTime.Parse(CurrentEmployer.Hired);

                if (birthDate.AddYears(18) > hireDate)
                {
                    success = false;
                    errorMsg = "Робітник повинен бути повнолітнім!";
                    return new JsonResult(new { success, error = errorMsg });
                }
                if (CurrentEmployer.Id == 0)
                {
                    _employers.Add(CurrentEmployer);
                }
                else
                {
                    _employers.Update(CurrentEmployer);
                }
            }
            catch (Exception ex)
            {
                success = false;
                errorMsg = ex.Message;
            }

            return new JsonResult(new
            {
                success = success,
                error = errorMsg
            });
        }
        public IActionResult OnPostDelete(int id)
        {
            _employers.Delete(id);
            return new JsonResult(new
            {
                success = true
            });
        }
    }
}
