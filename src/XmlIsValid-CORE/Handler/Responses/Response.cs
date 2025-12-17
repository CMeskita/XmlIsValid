using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XmlIsValid_CORE.Handler.Responses
{
    public class Response
    {
        public string Message { get; set; }
        public int StatusCode { get; set; }
    }
    public class ResponseResultin
    {
        public bool Valido { get; set; }
        public List<string> Erros { get; set; } = new List<string>();

        public static ResponseResultin Sucesso() =>
            new() { Valido = true };

        public static ResponseResultin Invalido(List<string> erros) =>
            new() { Valido = false, Erros = erros };
    }
}
