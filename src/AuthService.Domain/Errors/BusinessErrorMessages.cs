namespace AuthService.Domain.Errors;

public static class BusinessErrorMessages
{
    public static readonly Dictionary<BusinessErrorCode, string> Messages = new()
    {
        { BusinessErrorCode.InvalidUserId, "El ID de usuario no es válido: {0}" },
        { BusinessErrorCode.InvalidEmail, "El correo electrónico no es válido: {0}" },
        { BusinessErrorCode.InvalidPasswordHash, "La contraseña no es válida: {0}" },
    };
}