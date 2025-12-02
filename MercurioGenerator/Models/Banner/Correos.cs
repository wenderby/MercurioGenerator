namespace Correos
{
    public class Correos
    {
        public Correo[] data { get; set; }
    }
    public class Correo
    {
        public string type { get; set; }
        public string id { get; set; }
        public AtributosCorreo attributes { get; set; }
    }

    public class AtributosCorreo
    {
        public string tipoCorreo { get; set; }
        public string comentario { get; set; }
        public string correo { get; set; }
        public bool activo { get; set; }
        public bool disponibleWeb { get; set; }
        public bool preferido { get; set; }
        public string fechaActividad { get; set; }
    }

    public class ErroresCorreo
    {
        public ErrorCorreo[] errors { get; set; }
    }

    public class ErrorCorreo
    {
        public string title { get; set; }
        public string code { get; set; }
        public string detail { get; set; }
    }
}
