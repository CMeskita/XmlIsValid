using Microsoft.AspNetCore.Mvc;
using System.Text;
using XmlIsValid_CORE.Handler.Commands;
using XmlIsValid_CORE.Handler.Core;
using XmlIsValid_CORE.Handler.Responses;

namespace XmlIsValid__API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ValidXmlController : ControllerBase
    {
        private readonly MediatorService _mediator;

        public ValidXmlController(MediatorService mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("upload-schema")]
        public async Task<IActionResult> Upload(IFormFile file, string version)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("Arquivo inválido.");

                if (!file.FileName.EndsWith(".xsd"))
                    return BadRequest("Somente arquivos XSD são permitidos.");

                using var reader = new StreamReader(file.OpenReadStream());
                var conteudo = await reader.ReadToEndAsync();

                XsdCommand request = new XsdCommand();
                request.Name = file.FileName;
                request.Version = version;
                request.Content = Encoding.UTF8.GetBytes(conteudo);


                var response = await _mediator.SendAsync<XsdCommand, Response>(request);
                return Ok(response);

            }
            catch (Exception)
            {

                throw new InvalidOperationException("Ocorreu um erro inesperado durante o processamento.");
            }
        
        }

        [HttpPost("nfe")]
        public async Task<IActionResult> ValidateNfe(IFormFile file, string version)
        {
            if (file == null || file.Length == 0) return BadRequest("Arquivo não enviado");
            
            using var stream = file.OpenReadStream(); 

            XsdCommandFile request = new XsdCommandFile();

            request.Version = version;
            request.Content = stream;

            var response = await _mediator.SendAsync<XsdCommandFile, ResponseResultin>(request);
            return Ok(response);
        }
    }
}
