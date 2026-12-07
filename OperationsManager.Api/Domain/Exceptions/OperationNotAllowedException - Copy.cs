namespace OperationsManager.Api.Domain.Exceptions;

public class OperationNotAllowedException : BusinessException
{
    public OperationNotAllowedException(string message) : base(message) 
    {
    }
}