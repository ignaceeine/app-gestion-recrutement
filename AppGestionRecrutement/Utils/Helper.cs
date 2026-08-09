using BCrypt.Net;

namespace AppGestionRecrutement.Utils
{
    public class CryptApp
    {
        // Hacher un mot de passe (génère automatiquement un sel unique à chaque fois)
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Vérifier un mot de passe
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                // Le hash stocké n'est pas un hash BCrypt valide (ex: texte en clair, hash corrompu, ou hash généré par une autre implémentation)
                return false;
            }
        }
    }
}
