namespace Fourth_class.Pages.Module
{
    public class Employer
    {
        public int Id { get; set; } = 0;
        public string First_Name { get; set; } = "";
        public string Last_Name { get; set; } = "";
        public string Middle_Name { get; set; } = "";
        public string Brigade { get; set; } = "";
        public string Gender { get; set; } = "";
        public string Birthday { get; set; } = "";
        public int RealBirthday => string.IsNullOrWhiteSpace(Birthday) ? 0 :
            (DateTime.Now.Year - DateTime.Parse(Birthday).Year -
            (DateTime.Parse(Birthday) > DateTime.Now.AddYears(-(DateTime.Now.Year - DateTime.Parse(Birthday).Year)) ? 1 : 0));

        public int Height { get; set; } = 30;
        public string Position { get; set; } = "";
        public string Department { get; set; } = "";
        public string Hired { get; set; } = "";
        public int RealHired => string.IsNullOrWhiteSpace(Hired) ? 0 :
            (DateTime.Now.Year - DateTime.Parse(Hired).Year -
            (DateTime.Parse(Hired) > DateTime.Now.AddYears(-(DateTime.Now.Year - DateTime.Parse(Hired).Year)) ? 1 : 0));
        public int Salary { get; set; } = 8000;
        public int Children { get; set; } = 0;

    }
    public class MedicalExam
    {
        public int Id { get; set; }
        public int EmployerId { get; set; } 
        public string ExamDate { get; set; } 
    }
}
