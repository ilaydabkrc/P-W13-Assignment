using Week_13.Interfaces;

namespace Week_13.Models
{
    public class Teacher : ITeacher
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Teacher()
        {
            FirstName = "Ahmet";
            LastName = "Yılmaz";
        }

        public string GetInfo()
        {
            return $"Öğretmen: {FirstName} {LastName}";
        }
    }
}
