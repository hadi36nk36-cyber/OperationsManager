using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Domain.Exceptions;

public class NotFoundException : BusinessException
{
    public NotFoundException(string message) : base(message)
    {
    }
}
