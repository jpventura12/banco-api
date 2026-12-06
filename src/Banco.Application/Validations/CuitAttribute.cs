using System.ComponentModel.DataAnnotations;

namespace Banco.Application.Validations;

/// <summary>
/// Valida que el valor sea un CUIT válido: compuesto únicamente por
/// dígitos numéricos y con una longitud de 11 caracteres.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.Field, AllowMultiple = false)]
public sealed class CuitAttribute : ValidationAttribute
{
    private const int LongitudCuit = 11;

    /// <summary>
    /// Indica si el campo es obligatorio. Si es <c>false</c>, un valor vacío se considera válido.
    /// </summary>
    public bool Requerido { get; set; } = true;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var nombreCampo = validationContext.DisplayName ?? nameof(value);
        var texto = value as string;

        if (string.IsNullOrWhiteSpace(texto))
        {
            return Requerido
                ? Error($"El campo {nombreCampo} es requerido.", validationContext)
                : ValidationResult.Success;
        }

        texto = texto.Trim();

        if (texto.Length != LongitudCuit)
            return Error($"El campo {nombreCampo} debe tener {LongitudCuit} dígitos.", validationContext);

        if (!texto.All(char.IsDigit))
            return Error($"El campo {nombreCampo} debe contener únicamente números.", validationContext);

        return ValidationResult.Success;
    }

    private static ValidationResult Error(string mensaje, ValidationContext validationContext) =>
        new(mensaje, validationContext.MemberName is null ? null : new[] { validationContext.MemberName });
}
