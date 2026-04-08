using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models
{
    public class CalculatorModel
    {
        [Display(Name = "Первый операнд")]
        [Required(ErrorMessage = "Введите первый операнд.")]
        public byte? Operand1 { get; set; }

        [Display(Name = "Второй операнд")]
        [Compare("Operand1", ErrorMessage = "Второй операнд должен быть равен первому.")]
        public byte? Operand2 { get; set; }

        [Display(Name = "Операция")]
        public string? Operation { get; set; }

        [Display(Name = "Результат")]
        public decimal Result { get; set; }
    }
}