using System.Runtime.Serialization;

namespace Banco.Application.Exceptions;

/// <summary>
/// Se lanza cuando un recurso pedido no existe en la base (cliente o cuenta).
/// El ExceptionFilter la traduce a HTTP 404 (Etapa 7).
/// </summary>
public class RecursoNoEncontradoException : Exception, ISerializable
{
    public RecursoNoEncontradoException() : base() { }
    public RecursoNoEncontradoException(string message) : base(message) { }
    public RecursoNoEncontradoException(string message, Exception innerException) : base(message, innerException) { }
}
