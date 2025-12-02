namespace UserCanvas
{
    public class UserCanvas
    {
        public string id { get; set; }
        public string name { get; set; }
        public string created_at { get; set; }
        public string sortable_name { get; set; }
        public string short_name { get; set; }
        public string sis_user_id { get; set; }
        public string integration_id { get; set; }
        public string sis_import_id { get; set; }
        public string login_id { get; set; }
        public string avatar_url { get; set; }
        public string email { get; set; }
        public string locale { get; set; }
        public Permissions.Permissions permissions { get; set; }
    }
}