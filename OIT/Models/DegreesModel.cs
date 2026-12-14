namespace OIT.Models
{
    public class DegreesModel
    {
        public List<Undergraduate> undergraduate { get; set; } = [];
        public List<Graduate> graduate { get; set; } = [];
        public class Graduate
        {
            public string degreeName { get; set; } = string.Empty;
            public string title { get; set; } = string.Empty;
            public string description { get; set; } = string.Empty;
            public List<string> concentrations { get; set; } = [];
            public List<string> availableCertificates { get; set; } = [];
        }


        public class Undergraduate
        {
            public string degreeName { get; set; } = string.Empty;
            public string title { get; set; } = string.Empty;
            public string description { get; set; } = string.Empty;
            public List<string> concentrations { get; set; } = [];
        }


    }
}
