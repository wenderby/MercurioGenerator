namespace Data
{
    public class Data
    {
        public string import_type { get; set; }
        public int[] downloadable_attachment_ids { get; set; }
        public string[] supplied_batches { get; set; }
        public Counts.Counts counts { get; set; }
        public bool running_immediately { get; set; }
        public string[] completed_importers { get; set; }
        public Statistics.Statistics statistics { get; set; }
    }
}