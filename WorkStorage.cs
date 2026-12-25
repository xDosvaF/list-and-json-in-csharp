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

        public static void List(string? filter)
        {
            if (ListWork.Count == 0)
            {
                Console.WriteLine("No hay ningún elemento en la lista");
                return;
            }

            if (filter != null)
            {
                var filterData = ListWork.Where(w => w.FilterState(filter) == true);
                foreach (var item in filterData)
                {
                    item.Show();
                }
                return;
            }

            foreach (var item in ListWork)
            {
                item.Show();
            }
        }

        public static void Update(int id, string? description)
        {
            var filterData = ListWork.FirstOrDefault(w => w.WorkId == id);

            if (filterData == null)
            {
                Console.WriteLine("La tarea no existe");
                return;
            }

            filterData.Update(description);
            Console.WriteLine("Se ha actualizado correctametne");
        }

        public static void ChangeState(int id, string state)
        {
            var filterData = ListWork.FirstOrDefault(w => w.WorkId == id);

            if (filterData == null)
            {
                Console.WriteLine("La tarea no existe");
                return;
            }

            filterData.ChangeState(state);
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
