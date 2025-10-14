using Reservacion.Repository.IRepository;
using Reservacion.Utils;
using System.Net;
using static Reservacion.Models.Enums.ErrorMessagesEnum;
using Reservacion.Models.Dto;

namespace Reservacion.Helpers
{
    public class ErrorGenerator
    {
        private readonly IErrorMessageRepository _errorMessageRepository;

        public ErrorGenerator(IErrorMessageRepository errorMessageRepository)
        {
            _errorMessageRepository = errorMessageRepository;
        }

        public GenericErrorException GenerateGenericErrorException(ErrorMessageValues key, HttpStatusCode statusCode)
        {
            var message = _errorMessageRepository.GetErrorMessageByName(EnumActions.GetEnumValue(key));

            ErrorMessageDto messageDto = null;

            messageDto = new ErrorMessageDto
            {
                ErrorMessageId = message.ErrorMessageId,
                ErrorName = message.ErrorName,
                Description = message.Description,
            };
            return new GenericErrorException(messageDto, statusCode);
        }
    }
}