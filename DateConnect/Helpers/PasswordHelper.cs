using System;
using System.Security.Cryptography;


namespace DateConnect.Helpers
{
    // Hashes and checks passwords securely using PBKDF2 with SHA-256
    internal class PasswordHelper
    {
        // Number of times the hashing algorithm runs
        private const int Iterations = 600000;

        // Create a secure hash for a password
        public static string HashPassword(string password)
        {
            // Generate a random salt
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            // Hash the password using PBKDF2 with SHA-256
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                32
            );

            // Store the algorithm, iterations, salt and hash together
            return "PBKDF2-SHA256:" + Iterations + ":" +
                   Convert.ToBase64String(salt) + ":" +
                   Convert.ToBase64String(hash);
        }

        // Check whether an entered password matches a saved hash
        public static bool VerifyPassword(string password, string storedPassword)
        {
            try
            {
                // Separate the saved password information
                string[] parts = storedPassword.Split(':');

                if (parts.Length != 4 || parts[0] != "PBKDF2-SHA256")
                    return false;

                int iterations = int.Parse(parts[1]);

                // Reject invalid iteration counts
                if (iterations < 1 || iterations > 1000000)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] savedHash = Convert.FromBase64String(parts[3]);

                if (salt.Length != 16 || savedHash.Length != 32)
                    return false;

                // Hash the password entered by the user
                byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    32
                );

                // Compare both hashes securely
                return CryptographicOperations.FixedTimeEquals(
                    enteredHash,
                    savedHash
                );
            }
            catch
            {
                // Invalid saved password format
                return false;
            }
        }
    }
}