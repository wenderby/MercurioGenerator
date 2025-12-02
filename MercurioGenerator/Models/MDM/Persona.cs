using Newtonsoft.Json;

namespace Persona
{
    public class Persona
    {
        public Data data { get; set; }
        public Data[] included { get; set; } = new Data[0];
        public class Data
        {
            public string type { get; set; }
            public string id { get; set; }
            public Attributes attributes { get; set; }
            public Relationships relationships { get; set; }
        }
        public class Attributes
        {
            public string nombre { get; set; }
            public string apellidoPaterno { get; set; }
            public string apellidoMaterno { get; set; }
            public string fechaNacimiento { get; set; }
            public string idIdentidad { get; set; }
            public int claveIdentidad { get; set; }
            public string claveTituloTrato { get; set; }
            public string rfc { get; set; }
            public string curp { get; set; }
            public string numeroAfiliacionImss { get; set; }
            public string descripcionGenero { get; set; }
            public string claveTipoCorreoElectronico { get; set; }
            public string descripcionTipoCorreoElectronico { get; set; }
            public string comentario { get; set; }
            public string correoElectronico { get; set; }
            public bool indicadorEstatusActivo { get; set; }
            public bool indicadorDisponibleWeb { get; set; }
            public bool indicadorPreferido { get; set; }
            public string fechaUltimaModificacion { get; set; }
        }
        public class Relationships
        {
            [JsonProperty(PropertyName = "afiliacion-alumno")]
            public Identificador afiliacionAlumno { get; set; }
            [JsonProperty(PropertyName = "afiliacion-padre")]
            public Identificador afiliacionPadre { get; set; }
            [JsonProperty(PropertyName = "afiliacion-colaborador")]
            public Identificador afiliacionColaborador { get; set; }
            [JsonProperty(PropertyName = "afiliacion-persona-fisica-externa")]
            public Identificador afiliacionPersonaFisicaExterna { get; set; }
            [JsonProperty(PropertyName = "afiliacion-persona-fisica")]
            public Identificador afiliacionPersonaFisica { get; set; }
            public Identificador Genero { get; set; }
            [JsonProperty(PropertyName = "poblacion-nacimiento")]
            public Identificador PoblacionNacimiento { get; set; }
            [JsonProperty(PropertyName = "estado-nacimiento")]
            public Identificador EstadoNacimiento { get; set; }
            [JsonProperty(PropertyName = "pais-nacimiento")]
            public Identificador PaisNacimiento { get; set; }
            [JsonProperty(PropertyName = "pais-nacionalidad")]
            public Identificador PaisNacionalidad { get; set; }
            [JsonProperty(PropertyName = "correos-electronicos-relacionados")]
            public Identificadores CorreosElectronicosRelacionados { get; set; }
        }
        public class Identificadores
        {
            public Data[] data { get; set; }
        }
        public class Identificador
        {
            public Data data { get; set; }
        }
        public class ErroresPersona
        {
            public ErrorPersona[] errors { get; set; }
        }
        public class ErrorPersona
        {
            public string id { get; set; }
            public string title { get; set; }
            public string status { get; set; }
            public string detail { get; set; }
            public string source { get; set; }
        }
    }
}