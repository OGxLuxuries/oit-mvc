namespace OIT.Models;

public record MinorsPageModel(MinorsModel Minors, ILookup<string, CourseModel> Catalog);
public record CourseAndOverview(AboutModel About, CourseModel Course)
{
    public string PageTitle => "Client Programming Course Overview";
}
