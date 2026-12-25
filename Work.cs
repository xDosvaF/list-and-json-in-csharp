namespace list_json
{
    public class Work
    {
        public int WorkId { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdateAt { get; set; }

        public enum StateItem
        {
            por_hacer,
            en_progreso,
            realizado,
        }

        public StateItem State { get; set; }

        public Work() { }

        public Work(int _WorkId, string? _Description)
        {
            WorkId = _WorkId;
            Description = _Description;
            State = StateItem.por_hacer;
            CreatedAt = DateTime.Now;
            UpdateAt = DateTime.Now;
        }

        public void ChangeState(string state)
        {
            if (
                Enum.TryParse(state, true, out StateItem newState)
                && Enum.IsDefined(typeof(StateItem), newState)
            )
            {
                State = newState;
                UpdateAt = DateTime.Now;
                Console.WriteLine("Estado actualizado correctamente!");
            }
            else
            {
                Console.WriteLine("Ingrese un estado válido (por_hacer, en_progreso, realizado");
            }
        }

        public bool FilterState(string filter)
        {
            if (
                Enum.TryParse(filter, true, out StateItem filterState)
                && Enum.IsDefined(typeof(StateItem), filterState)
            )
            {
                if (State == filterState)
                {
                    return true;
                }
                return false;
            }
            else
            {
                Console.WriteLine("Estados válidos: por_hacer, en_progreso, realizado");
                return false;
            }
        }

        public void Update(string? description)
        {
            Description = description;
            UpdateAt = DateTime.Now;
        }

        public void Show()
        {
            Console.WriteLine($"\nId: {WorkId}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Estado: {State}");
            Console.WriteLine($"Fecha de Creación: {CreatedAt}");
            Console.WriteLine($"Última modificación: {UpdateAt}\n");
        }
    }
}
