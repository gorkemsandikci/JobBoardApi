namespace Web.Models;

public class CreateJobDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Location { get; set; }
    public string Type { get; set; }
    public int CompanyId { get; set; }
}