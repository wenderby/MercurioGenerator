namespace ContentMigration
{
    public class ContentMigration
    {
        public int id { get; set; }
        public int user_id { get; set; }
        public string workflow_state { get; set; }
        public string started_at { get; set; }
        public string finished_at { get; set; }
        public string migration_type { get; set; }
        public string created_at { get; set; }
        public string migration_issues_url { get; set; }
        public int migration_issues_count { get; set; }
        public Settings.Settings settings { get; set; }
        public string progress_url { get; set; }
        public string migration_type_title { get; set; }
    }
}