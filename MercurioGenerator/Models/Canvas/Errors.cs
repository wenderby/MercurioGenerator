namespace Errors
{
    public class Errors
    {
        public Error[] sis_import_errors { get; set; }
        public Error[] errors { get; set; }
        public string message { get; set; }
    }

    public class Error
    {
        public string sis_import_id { get; set; }
        public string file { get; set; }
        public string message { get; set; }
        public string row_info { get; set; }
        public string row { get; set; }
        public string error_code { get; set; }
        public ErrorUser[] sis_user_id { get; set; }
        public ErrorUser[] unique_id { get; set; }
    }

    public class ErrorsUser
    {
        public Error errors { get; set; }
    }

    public class ErrorUser
    {
        public string attribute { get; set; }
        public string type { get; set; }
        public string message { get; set; }
    }
}