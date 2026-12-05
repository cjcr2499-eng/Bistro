using System;
using System.Security.Cryptography;

namespace Bistro.Web.Security;

public static class PasswordService
{
    public const int Iteraciones = 600_000;
    private const int Longitud = 32;

    public static (byte[] Hash, byte[] Salt, int Iteraciones) Crear(string password)
    {
        ArgumentNullException.ThrowIfNull(password);
        byte[] salt = RandomNumberGenerator.GetBytes(Longitud);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt,
            Iteraciones, HashAlgorithmName.SHA256, Longitud);
        return (hash, salt, Iteraciones);
    }

    public static bool Verificar(string password, byte[] salt, byte[] hash, int iteraciones)
    {
        if (password is null || salt is null || hash is null ||
            salt.Length != Longitud || hash.Length != Longitud ||
            iteraciones < Iteraciones || iteraciones > 5_000_000)
            return false;
        byte[] calculado = Rfc2898DeriveBytes.Pbkdf2(password, salt,
            iteraciones, HashAlgorithmName.SHA256, Longitud);
        return CryptographicOperations.FixedTimeEquals(calculado, hash);
    }
}
