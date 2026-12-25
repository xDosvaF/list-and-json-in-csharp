namespace list_json
{
    public class Program
    {
        public static readonly string path = "./myJson.json";
        public static int n1;
        public static string? description;

        public static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Ningún comando escrito");
                return;
            }

            if (!File.Exists(path))
                File.WriteAllText(path, "[]");

            string readJson = File.ReadAllText(path);
            WorkStorage.LoadData(readJson);

            switch (args[0])
            {
                case "add":
                    description = String.Join(" ", args.Skip(1));
                    WorkStorage.AddWork(description);
                    Console.WriteLine("Agregado correctamente");
                    break;
                case "list":
                    var filter = args.ElementAtOrDefault(1);
                    WorkStorage.List(filter);
                    break;
                case "update":
                    if (!int.TryParse(args[1], out int n1))
                    {
                        Console.WriteLine("Número no válido");
                        break;
                    }
                    else
                    {
                        description = String.Join(" ", args.Skip(2));
                        WorkStorage.Update(n1, description);
                        break;
                    }
                case "state":
                    if (!int.TryParse(args[1], out n1))
                    {
                        Console.WriteLine("Número no válido");
                    }
                    else
                    {
                        WorkStorage.ChangeState(n1, args[2]);
                    }
                    break;
                // case "update":
                //     if (!int.TryParse(args[1], out n1))
                //     {
                //         Console.WriteLine("Valor no válido");
                //         break;
                //     }
                //     if (ListString?.Count < (n1 + 1))
                //     {
                //         Console.WriteLine("Índice no válido");
                //         break;
                //     }
                //     ListString[n1] = args[2];
                //     Console.WriteLine("Se ha actualizado correctametne");
                //     break;
                default:
                    Console.WriteLine("Comando no encontrado");
                    break;
            }

            WorkStorage.SaveData(path);
        }
    }
}
