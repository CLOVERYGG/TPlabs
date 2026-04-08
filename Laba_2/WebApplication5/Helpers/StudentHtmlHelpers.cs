using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplicationLab2.Models;

namespace WebApplicationLab2.Helpers
{
    public static class StudentHtmlHelpers
    {
        public static IHtmlContent RenderStudentsExternal(this IHtmlHelper html, List<StudentModel> students, string title)
        {
            var container = new HtmlContentBuilder();
            container.AppendHtml($"<h3>{title}</h3>");
            container.AppendHtml("<div class='students-list'>");

            int i = 0;
            while (i < students.Count)
            {
                var student = students[i];
                container.AppendHtml($@"
<div class='student-card'>
    <p><strong>Идентификатор:</strong> {student.Id}</p>
    <p><strong>ФИО студента:</strong> {student.FullName}</p>
    <p><strong>Электронная почта:</strong> {student.Email}</p>
    <p><strong>Номер группы:</strong> {student.GroupNumber}</p>
    <p><strong>Год зачисления:</strong> {student.EnrollmentYear}</p>
    <p><strong>Средний балл:</strong> {student.AverageScore}</p>
    <p><strong>Допуск к экзамену:</strong> {(student.HasExamAccess ? "Да" : "Нет")}</p>
</div>");
                i++;
            }

            container.AppendHtml("</div>");
            return container;
        }
    }
}
