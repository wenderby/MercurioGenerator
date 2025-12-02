namespace Import
{
    public class Import
    {
        public string id { get; set; }
        public string created_at { get; set; }
        public string started_at { get; set; }
        public string ended_at { get; set; }
        public string updated_at { get; set; }
        public int progress { get; set; }
        public string workflow_state { get; set; }
        public Data.Data data { get; set; }
    }
}