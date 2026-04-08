using Microsoft.AspNetCore.Mvc;
using WebApplicationLab2.Models;

namespace WebApplicationLab2.Controllers
{
    public class StudentController : Controller
    {
        private const string CurrentIndexCookie = "CurrentStudentIndex";

        [HttpGet]
        public IActionResult Index()
        {
            if (StudentRepository.Students.Count == 0)
            {
                return View(new StudentModel());
            }

            int currentIndex = NormalizeIndex(GetCurrentIndex());
            WriteCurrentIndex(currentIndex);
            return View(StudentRepository.Students[currentIndex]);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new StudentModel());
        }

        [HttpPost]
        public IActionResult Create(StudentModel model)
        {
            model.Id = StudentRepository.Students.Count == 0
                ? 1
                : StudentRepository.Students.Max(s => s.Id) + 1;

            StudentRepository.Students.Add(model);
            WriteCurrentIndex(StudentRepository.Students.Count - 1);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit()
        {
            if (StudentRepository.Students.Count == 0)
            {
                return RedirectToAction("Create");
            }

            int currentIndex = NormalizeIndex(GetCurrentIndex());
            return View(StudentRepository.Students[currentIndex]);
        }

        [HttpPost]
        public IActionResult Edit(StudentModel model)
        {
            if (StudentRepository.Students.Count == 0)
            {
                return RedirectToAction("Create");
            }

            int currentIndex = NormalizeIndex(GetCurrentIndex());
            StudentRepository.Students[currentIndex] = model;
            WriteCurrentIndex(currentIndex);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Next()
        {
            if (StudentRepository.Students.Count == 0)
            {
                return RedirectToAction("Create");
            }

            int currentIndex = NormalizeIndex(GetCurrentIndex());
            currentIndex++;
            if (currentIndex >= StudentRepository.Students.Count)
            {
                currentIndex = 0;
            }

            WriteCurrentIndex(currentIndex);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Previous()
        {
            if (StudentRepository.Students.Count == 0)
            {
                return RedirectToAction("Create");
            }

            int currentIndex = NormalizeIndex(GetCurrentIndex());
            currentIndex--;
            if (currentIndex < 0)
            {
                currentIndex = StudentRepository.Students.Count - 1;
            }

            WriteCurrentIndex(currentIndex);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult List(bool useExternal = false)
        {
            TempData["UseExternalHelper"] = useExternal;
            return View(StudentRepository.Students);
        }

        private int GetCurrentIndex()
        {
            if (Request.Cookies.TryGetValue(CurrentIndexCookie, out string? value) && int.TryParse(value, out int index))
            {
                return index;
            }

            return 0;
        }

        private void WriteCurrentIndex(int index)
        {
            Response.Cookies.Append(CurrentIndexCookie, index.ToString());
        }

        private int NormalizeIndex(int index)
        {
            if (StudentRepository.Students.Count == 0)
            {
                return 0;
            }

            if (index < 0 || index >= StudentRepository.Students.Count)
            {
                return 0;
            }

            return index;
        }
    }
}
