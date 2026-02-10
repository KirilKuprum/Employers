using Fourth_class.Pages.Module;
namespace Fourth_class.Pages.Service
{
    public class EmployerService
    {
        private List<Employer> _employers = new();
        private int _lastId = 0;

        public List<Employer> GetAll() => _employers;
        public Employer? GetEmployerById(int id) =>
            _employers.FirstOrDefault(e =>e.Id == id);

        public int Add(Employer employer)
        {
            employer.Id = GetLastId();
            _employers.Add(employer);
            return employer.Id;
        }

        public int GetLastId() => ++_lastId;

        public bool Update(Employer employer)
        {
            Employer? foundEmployer = GetEmployerById(employer.Id);
            if (foundEmployer == null || foundEmployer.Id == 0 || foundEmployer.Height < 0 || foundEmployer.Salary < 8000)
                return false;
            foundEmployer.First_Name = employer.First_Name;
            foundEmployer.Last_Name = employer.Last_Name;
            foundEmployer.Middle_Name = employer.Middle_Name;
            foundEmployer.Brigade = employer.Brigade;
            foundEmployer.Gender = employer.Gender;
            foundEmployer.Birthday = employer.Birthday;
            foundEmployer.Height = employer.Height;
            foundEmployer.Position = employer.Position;
            foundEmployer.Department = employer.Department;
            foundEmployer.Hired = employer.Hired;
            foundEmployer.Salary = employer.Salary;
            foundEmployer.Children = employer.Children;
            return true;
        }

        public bool Delete(int id)
        {
            Employer? foundEmployer = GetEmployerById(id);
            if (foundEmployer == null || foundEmployer.Id == 0)
                return false;
            _employers.Remove(foundEmployer);
            return true;
        }
    }
}
