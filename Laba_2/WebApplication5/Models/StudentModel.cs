using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationLab2.Models
{
    public class StudentModel
    {
        [DisplayName("Идентификатор")]
        public int Id { get; set; }

        [DisplayName("ФИО студента")]
        public string FullName { get; set; } = string.Empty;

        [DisplayName("Электронная почта")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;

        [DisplayName("Номер группы")]
        public string GroupNumber { get; set; } = string.Empty;

        [DisplayName("Год зачисления")]
        public int EnrollmentYear { get; set; }

        [DisplayName("Средний балл")]
        public double AverageScore { get; set; }

        [DisplayName("Допуск к экзамену")]
        public bool HasExamAccess { get; set; }
    }
}
