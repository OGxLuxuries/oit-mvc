namespace OIT.Models
{
    public class EmploymentModel
    {
        public Introduction introduction { get; set; } = new();
        public DegreeStatistics degreeStatistics { get; set; } = new();
        public Employers employers { get; set; } = new();
        public Careers careers { get; set; } = new();
        public CoopTable coopTable { get; set; } = new();
        public EmploymentTable employmentTable { get; set; } = new();
        public class Careers
        {
            public string title { get; set; } = string.Empty;
            public List<string> careerNames { get; set; } = [];
        }

        public class Content
        {
            public string title { get; set; } = string.Empty;
            public string description { get; set; } = string.Empty;
        }

        public class CoopInformation
        {
            public string employer { get; set; } = string.Empty;
            public string degree { get; set; } = string.Empty;
            public string city { get; set; } = string.Empty;
            public int term { get; set; }
        }

        public class CoopTable
        {
            public string title { get; set; } = string.Empty;
            public List<CoopInformation> coopInformation { get; set; } = [];
        }

        public class DegreeStatistics
        {
            public string title { get; set; } = string.Empty;
            public List<Statistic> statistics { get; set; } = [];
        }

        public class Employers
        {
            public string title { get; set; } = string.Empty;
            public List<string> employerNames { get; set; } = [];
        }

        public class EmploymentTable
        {
            public string title { get; set; } = string.Empty;
            public List<ProfessionalEmploymentInformation> professionalEmploymentInformation { get; set; } = [];
        }

        public class Introduction
        {
            public string title { get; set; } = string.Empty;
            public List<Content> content { get; set; } = [];
        }

        public class ProfessionalEmploymentInformation
        {
            public string employer { get; set; } = string.Empty;
            public string degree { get; set; } = string.Empty;
            public string city { get; set; } = string.Empty;
            public string title { get; set; } = string.Empty;
            public string startDate { get; set; } = string.Empty;
        }


        public class Statistic
        {
            public string value { get; set; } = string.Empty;
            public string description { get; set; } = string.Empty;
        }
    }
}
