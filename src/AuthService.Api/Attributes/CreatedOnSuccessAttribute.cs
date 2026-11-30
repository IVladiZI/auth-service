namespace AuthService.Api.Attributes;

// Marca una acción cuyo éxito debe responder 201 Created en lugar de 200 OK.
// Sin parámetros porque Auth todavía no tiene un GET al que apuntar con el header Location.
[AttributeUsage(AttributeTargets.Method)]
public sealed class CreatedOnSuccessAttribute : Attribute;