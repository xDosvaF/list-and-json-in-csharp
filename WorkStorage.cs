using System.Text.Json;

namespace list_json
{
    public class WorkStorage
    {
        public static List<Work> ListWork { get; set; } = new List<Work>();

        public static void AddWork(string? description)
        {
            int workId = ListWork.Count + 1;

            var newWork = new Work(workId, description);

            ListWork.Add(newWork);
        }

        public static void List()
        {
            if (ListWork.Count == 0)
            {
                Console.WriteLine("No hay ningún elemento en la lista");
                return;
            }

            foreach (var item in ListWork)
            {
                item.Show();
            }
        }

        public static void LoadData(string json)
        {
            ListWork = JsonSerializer.Deserialize<List<Work>>(json) ?? new List<Work>();
        }

        public static void SaveData(string path)
        {
            var option = new JsonSerializerOptions { WriteIndented = true };
            var data = JsonSerializer.Serialize(ListWork, option);
            File.WriteAllText(path, data);
        }
    }
}
