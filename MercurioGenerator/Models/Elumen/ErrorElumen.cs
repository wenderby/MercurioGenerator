namespace ErrorElumen
{
    public class ErrorElumen1
    {
        public DatosError1 error { get; set; }
        public MetaData.MetaData metadata { get; set; }
    }

    public class ErrorElumen2
    {
        public DatosError2 error { get; set; }
        public MetaData.MetaData metadata { get; set; }
    }

    public class DatosError1
    {
        public string code { get; set; }
        public DescripcionError[] description { get; set; }
    }

    public class DescripcionError
    {
        public string path { get; set; }
        public string message { get; set; }
    }

    public class DatosError2
    {
        public string code { get; set; }
        public string description { get; set; }
    }
}

