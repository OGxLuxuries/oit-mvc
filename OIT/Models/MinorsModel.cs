namespace OIT.Models
{
    public class MinorsModel
    {
        public List<UgMinor> UgMinors { get; set; } = [];
        public class UgMinor
        {
            public string name { get; set; } = string.Empty;
            public string title { get; set; } = string.Empty;
            public string description { get; set; } = string.Empty;
            public List<string> courses { get; set; } = [];
            public string note { get; set; } = string.Empty;
        }
    }
}
