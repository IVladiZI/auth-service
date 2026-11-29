namespace AuthService.Domain.Errors;

public static class BusinessErrorMessages
{
    public static readonly Dictionary<BusinessErrorCode, string> Messages = new()
    {
        { BusinessErrorCode.InvalidUserId, "El ID de usuario no es válido: {0}" },
        { BusinessErrorCode.InvalidEmail, "El correo electrónico no es válido: {0}" },
        { BusinessErrorCode.InvalidPasswordHash, "La contraseña no es válida: {0}" },
        { BusinessErrorCode.UserNotFound, "El usuario no fue encontrado: {0}" },
        { BusinessErrorCode.UserInactive, "El usuario está inactivo: {0}" },
        { BusinessErrorCode.UserServiceUnavailable, "El servicio de gestión de usuarios no está disponible: {0}" },
        { BusinessErrorCode.WeakPassword, "La contraseña es débil: {0}" },
        { BusinessErrorCode.CredentialAlreadyExists, "Las credenciales ya existen: {0}" },
    };
}