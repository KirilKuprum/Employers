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
        [BindProperty]
        public Employer CurrentEmployer { get; set; } = new Employer();
        public EmployerModel(EmployerService employers)
        {
            _employers = employers;
        }
        public void OnGet()
        {
        }
        public void OnPostAddOrUpdate()
        {
            if (CurrentEmployer.Id == 0)
                _employers.Add(CurrentEmployer);
            else
                _employers.Update(CurrentEmployer);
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
