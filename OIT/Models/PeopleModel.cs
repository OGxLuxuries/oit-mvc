namespace OIT.Models
{
    public class PeopleModel
    {
        public string pageTitle { get; set; } = string.Empty;

        public string title { get; set; } = string.Empty;

        public string pageUrl { get; set; } = string.Empty;

        public string subTitle { get; set; } = string.Empty;
        public List<Faculty> faculty { get; set; } = [];

        public List<Staff> staff { get; set; } = [];

        public class Faculty
        {
            public string username { get; set; } = string.Empty;
            public string name { get; set; } = string.Empty;
            public string tagline { get; set; } = string.Empty;
            public string imagePath { get; set; } = string.Empty;
            public string title { get; set; } = string.Empty;
            public string interestArea { get; set; } = string.Empty;
            public string office { get; set; } = string.Empty;
            public string website { get; set; } = string.Empty;
            public string phone { get; set; } = string.Empty;
            public string email { get; set; } = string.Empty;
            public string twitter { get; set; } = string.Empty;
            public string facebook { get; set; } = string.Empty;
        }

        public class Staff
        {
            public string username { get; set; } = string.Empty;
            public string name { get; set; } = string.Empty;
            public string tagline { get; set; } = string.Empty;
            public string imagePath { get; set; } = string.Empty;
            public string title { get; set; } = string.Empty;
            public string interestArea { get; set; } = string.Empty;
            public string office { get; set; } = string.Empty;
            public string website { get; set; } = string.Empty;
            public string phone { get; set; } = string.Empty;
            public string email { get; set; } = string.Empty;
            public string twitter { get; set; } = string.Empty;
            public string facebook { get; set; } = string.Empty;
        }


    }
}
