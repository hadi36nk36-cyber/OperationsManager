namespace OperationsManager.Api.Domain.Exceptions;

public class DuplicateException : BusinessException
{
    public DuplicateException(string message) : base(message) 
    { 
    }
}