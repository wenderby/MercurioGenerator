namespace FacultyEnrollment
{
    public class FacultyEnrollmentBody
    {
        public string personTechId { get; set; }
        public string sectionId { get; set; }
    }

    public class FacultyEnrollment
    {
        public DataElumen.DataElumen data { get; set; }
        public MetaData.MetaData metadata { get; set; }
        //public ErrorElumen error { get; set; }    
    }
}