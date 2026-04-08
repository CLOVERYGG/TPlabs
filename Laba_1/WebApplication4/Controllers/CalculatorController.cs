using WebApplication4.Models;
using Microsoft.AspNetCore.Mvc;
using WebApplication4.Models;

namespace WebApplication4.Controllers
{
    public class CalculatorController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.CheckValue = 10;
            return View(new CalculatorModel());
        }

        [HttpPost]
        public IActionResult Index(CalculatorModel model, string actionType)
        {
            ViewBag.CheckValue = 10;

            if (actionType == "Очистить")
            {
                ModelState.Clear();
                HttpContext.Session.Remove("OperationInfo");
                ViewBag.Message = "Поля калькулятора очищены.";
                return View(new CalculatorModel());
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Исправьте ошибки ввода.";
                ModelState.Remove("Result");
                return View(model);
            }

            if (!model.Operand1.HasValue || !model.Operand2.HasValue)
            {
                ViewBag.Message = "Оба операнда должны быть заполнены.";
                return View(model);
            }

            switch (model.Operation)
            {
                case "+":
                    model.Result = model.Operand1.Value + model.Operand2.Value;
                    break;
                case "-":
                    model.Result = model.Operand1.Value - model.Operand2.Value;
                    break;
                case "*":
                    model.Result = model.Operand1.Value * model.Operand2.Value;
                    break;
                case "/":
                    if (model.Operand2.Value == 0)
                    {
                        ViewBag.Error = "Деление на ноль невозможно.";
                        model.Result = 0;
                    }
                    else
                    {
                        model.Result = (decimal)model.Operand1.Value / model.Operand2.Value;
                    }
                    break;
                default:
                    ViewBag.Error = "Выберите операцию.";
                    break;
            }

            if (ViewBag.Error == null && !string.IsNullOrEmpty(model.Operation))
            {
                HttpContext.Session.SetString(
                    "OperationInfo",
                    $"{model.Operand1} {model.Operation} {model.Operand2} = {model.Result}"
                );
            }

            ModelState.Clear();
            return View(model);
        }
    }
}