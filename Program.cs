using System.Text.Json;

namespace list_json
{
    public class Program
    {
        public static readonly string path = "./myJson.json";
        public static List<string> ListString { get; set; } = new List<string>();

        public static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Ningún comando escrito");
                return;
            }

            if (!File.Exists(path))
                File.Create(path);

            string readJson = File.ReadAllText(path);
            ListString = JsonSerializer.Deserialize<List<string>>(readJson) ?? new List<string>();

            switch (args[0])
            {
                case "add":
                    ListString.Add(args[1]);
                    Console.WriteLine("Agregado correctamente");
                    break;
                case "list":
                    if (ListString.Count == 0)
                    {
                        Console.WriteLine("Aún no se ha agregado nada a la lista");
                        break;
                    }
                    foreach (var item in ListString)
                    {
                        Console.WriteLine(item);
                    }
                    break;
                case "delete":
                    if (!int.TryParse(args[1], out int n1))
                    {
                        Console.WriteLine("Valor no válido");
                    }
                    if (ListString?.Count < (n1 + 1))
                    {
                        Console.WriteLine("Ïndice no válido");
                        break;
                    }
                    ListString?.RemoveAt(n1);
                    Console.WriteLine("Se ha eliminado correctametne");
                    break;
                default:
                    Console.WriteLine("Comando no encontrado");
                    break;
            }

            var option = new JsonSerializerOptions { WriteIndented = true };
            string data = JsonSerializer.Serialize(ListString, option);
            File.WriteAllText(path, data);
        }
    }
}
