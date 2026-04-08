namespace WebApplicationLab2.Models
{
    public static class StudentRepository
    {
        public static List<StudentModel> Students { get; } = new List<StudentModel>
        {
            new StudentModel
            {
                Id = 1,
                FullName = "Иванов Иван Иванович",
                Email = "ivanov@example.com",
                GroupNumber = "ИС-21",
                EnrollmentYear = 2023,
                AverageScore = 4.6,
                HasExamAccess = true
            },
            new StudentModel
            {
                Id = 2,
                FullName = "Петрова Анна Сергеевна",
                Email = "petrova@example.com",
                GroupNumber = "ИС-22",
                EnrollmentYear = 2022,
                AverageScore = 4.2,
                HasExamAccess = true
            },
            new StudentModel
            {
                Id = 3,
                FullName = "Сидоров Максим Олегович",
                Email = "sidorov@example.com",
                GroupNumber = "ИС-23",
                EnrollmentYear = 2024,
                AverageScore = 3.7,
                HasExamAccess = false
            }
        };
    }
}
