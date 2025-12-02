namespace Identificadores
{
    public class Identificadores
    {
        public Identificador[] data { get; set; }
    }
    public class Identificador
    {
        public string type { get; set; }
        public string id { get; set; }
        public AtributosIdentificador attributes { get; set; }
    }

    public class AtributosIdentificador
    {
        public string arroba { get; set; }
        public string matricula { get; set; }
        public string nomina { get; set; }
        public string nombre { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public string fechaNacimiento { get; set; }
    }

    public class ErroresIdentificador
    {
        public ErrorIdentificador errors { get; set; }
    }

    public class ErrorIdentificador
    {
        public Item item { get; set; }
    }

    public class Item
    {
        public string title { get; set; }
        public string code { get; set; }
        public string datail { get; set; }
    }
}