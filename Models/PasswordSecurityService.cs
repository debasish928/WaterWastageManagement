using BCrypt.Net;

namespace WaterWastageManagement
{
    public class PasswordSecurityService
    {
        /// <summary>
        /// Hashes a plain text password using BCrypt.
        /// Use this during User Registration or Password Reset.
        /// </summary>
        public string HashPassword(string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(plainPassword))
                throw new ArgumentNullException(nameof(plainPassword));

            // Automatically generates a secure salt and hashes the password
            return BCrypt.Net.BCrypt.HashPassword(plainPassword);
        }

        /// <summary>
        /// Verifies an entered plain text password against the hashed password stored in the database.
        /// Use this during Login.
        /// </summary>
        public bool VerifyPassword(string plainPassword, string hashedPassword)
        {
            if (string.IsNullOrWhiteSpace(plainPassword) || string.IsNullOrWhiteSpace(hashedPassword))
                return false;

            try
            {
                // Extracts the salt from the hash and validates the text
                return BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                // Gracefully handle any old, plain-text passwords left in your database
                return false;
            }
        }
    }
}