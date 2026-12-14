using System.Diagnostics;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using OIT.Models;
using OIT.Utils;

namespace OIT.Controllers;

public class HomeController(DataRetrieval data) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await data.GetAsync<AboutModel>("about/", cancellationToken));

    public async Task<IActionResult> People(CancellationToken cancellationToken)
    {
        var people = await data.GetAsync<PeopleModel>("people/", cancellationToken);
        people.pageTitle = "Our People";
        return View(people);
    }

    public async Task<IActionResult> Degrees(CancellationToken cancellationToken) =>
        View(await data.GetAsync<DegreesModel>("degrees/", cancellationToken));

    public async Task<IActionResult> Minors(CancellationToken cancellationToken)
    {
        var minors = await data.GetAsync<MinorsModel>("minors/", cancellationToken);
        var courses = await LoadCourses(cancellationToken);
        var catalog = courses.ToLookup(course => course.courseID, StringComparer.OrdinalIgnoreCase);
        return View(new MinorsPageModel(minors, catalog));
    }

    public async Task<IActionResult> Employment(CancellationToken cancellationToken) =>
        View(await data.GetAsync<EmploymentModel>("employment/", cancellationToken));

    public async Task<IActionResult> Courses(CancellationToken cancellationToken) =>
        View(await LoadCourses(cancellationToken));

    public async Task<IActionResult> dynTest(CancellationToken cancellationToken)
    {
        var about = await data.GetAsync<AboutModel>("about/", cancellationToken);
        var course = await data.GetAsync<CourseModel>("course/courseID=ISTE-340", cancellationToken);
        return View(new CourseAndOverview(about, course));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    private async Task<List<CourseModel>> LoadCourses(CancellationToken cancellationToken)
    {
        var courses = await data.GetAsync<List<CourseModel>>("course/", cancellationToken);
        foreach (var course in courses)
        {
            course.title = WebUtility.HtmlDecode(course.title);
            course.description = WebUtility.HtmlDecode(course.description);
        }
        return courses;
    }
}
