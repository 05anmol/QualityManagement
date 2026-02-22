using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using QualityManagement.Application.Interfaces;

namespace QualityManagement.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16; // 128 bit
    private const int KeySize = 32; // 256 bit
    private const int Iterations = 10000;

    public string Hash(string password)
    {
        using var rng = RandomNumberGenerator.Create();
        var salt = new byte[SaltSize];
        // A salt is a random value added to the password before hashing.
        // It is:
        // Random
        // Unique per user
        // Stored in the database
        // NOT secret

        rng.GetBytes(salt);

        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            // Iterations mean: hash the password MANY times, not once.
            HashAlgorithmName.SHA256,
            KeySize);

        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    //  Password
    //  + Salt (uniqueness)
    //  + Iterations (slowness)
    //  → Secure Hash

    // “Salt is a random per-user value added to passwords before hashing to prevent rainbow table attacks. 
    //Iterations make hashing intentionally slow to mitigate brute-force attacks. 
    //The stored format includes iterations, salt, and hash so passwords can be verified securely and upgraded over time.”


    // public string Hash(string password)
    // {
    //     using var sha256 = SHA256.Create();
    //     var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
    //     return Convert.ToBase64String(bytes);
    // }

    public bool Verify(string password, string storedHash)
    {
        var parts = storedHash.Split('.');
        if (parts.Length != 3)
            return false;

        var iterations = int.Parse(parts[0]);
        var salt = Convert.FromBase64String(parts[1]);
        var expectedHash = Convert.FromBase64String(parts[2]);

        var actualHash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            expectedHash.Length
        );

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        // FixedTimeEquals prevents timing attacks
    }
    // Password verification should use constant-time comparison to avoid timing attacks.
    // Passwords are verified by re-deriving the hash using the stored salt and iteration count and then comparing the result using constant-time comparison 
    // to prevent timing attacks.
}