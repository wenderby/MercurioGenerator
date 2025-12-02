namespace CourseCanvas
{
    public class CourseCanvas
    {
        public string id { get; set; }
        public string created_at { get; set; }
        public string name { get; set; }
        public string course_code { get; set; }
        public string start_at { get; set; }
        public string end_at { get; set; }
        public string sis_course_id { get; set; }
    }

    public class CoursesCanvas
    {
        public CourseCanvas[] results { get; set; }
    }
}