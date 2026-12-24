namespace list_json
{
    public class Work
    {
        public int WorkId { get; set; }
        public string? Description { get; set; }

        public Work() { }

        public Work(int _WorkId, string? _Description)
        {
            WorkId = _WorkId;
            Description = _Description;
        }

        public void Show()
        {
            Console.WriteLine($"\nId: {WorkId}");
            Console.WriteLine($"Description: {Description}\n");
        }
    }
}
