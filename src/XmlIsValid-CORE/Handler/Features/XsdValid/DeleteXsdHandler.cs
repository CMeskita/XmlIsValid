using XmlIsValid_CORE.Domain.Interfaces;
using XmlIsValid_CORE.Handler.Commands;
using XmlIsValid_CORE.Handler.Core;
using XmlIsValid_CORE.Handler.Responses;

namespace XmlIsValid_CORE.Handler.Features.XsdValid
{
    public class DeleteXsdHandler : IHandler<XsdCommandId, Response>
    {
        private readonly IUnitofWork _wow;

        public DeleteXsdHandler(IUnitofWork wow)
        {
            _wow = wow;
        }

        public async Task<Response> ExecuteAsync(XsdCommandId request)
        {
            try
            {

                _wow.BeginTransaction();
                await _wow.XmlRepository.DeleteAsync(request.Id);

                return new Response
                {
                    StatusCode = 200,
                    Message = "Delete realizado com sucesso",

                };

            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
