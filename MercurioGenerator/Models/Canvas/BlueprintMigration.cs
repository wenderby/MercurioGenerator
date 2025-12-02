namespace BlueprintMigration
{
    public class BlueprintMigration
    {
        public string id { get; set; }
        public string user_id { get; set; }
        public string exports_started_at { get; set; }
        public string imports_queued_at { get; set; }
        public string workflow_state { get; set; }
        public string created_at { get; set; }
        public string imports_completed_at { get; set; }
        public string comment { get; set; }
        public string template_id { get; set; }
    }
}