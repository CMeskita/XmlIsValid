using XmlIsValid_CORE.Domain.Entities;
using XmlIsValid_CORE.Domain.Interfaces;
using XmlIsValid_CORE.Handler.Commands;
using XmlIsValid_CORE.Handler.Core;
using XmlIsValid_CORE.Handler.Responses;

namespace XmlIsValid_CORE.Handler.Features.XsdValid
{
    public class SaveXsdHandler : IHandler<XsdCommand, Response>
    {
        private readonly IUnitofWork _wow;

        public SaveXsdHandler(IUnitofWork wow)
        {
            _wow = wow;
        }

        public async Task<Response> ExecuteAsync(XsdCommand request)
        {
            try
            {
                XmlSchemaDefinition data = request;

                _wow.BeginTransaction();
                await _wow.XmlRepository.SaveAsync(data);

                return new Response
                {
                    StatusCode = 201,
                    Message = "Contato criado com sucesso vinculado ao usuario:.",
                   
                };

            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
