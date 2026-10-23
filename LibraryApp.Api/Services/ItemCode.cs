using System.Security.Cryptography;

namespace LibraryApp.Api.Services
{
    // The code printed on a copy's label (PSF2F-71): 6 random characters plus a
    // check character, stored as "K7M2X9R" and shown as "K7M-2X9R".
    public static class ItemCode
    {
        // Crockford Base32: no I, L, O or U, so a code can't be misread or spell words.
        private const string Alphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
        private const int BodyLength = 6;

        public static string Generate()
        {
            var body = new string(RandomNumberGenerator.GetItems(Alphabet.AsSpan(), BodyLength));

            return body + CheckCharacter(body);
        }

        public static string Format(string code)
        {
            return $"{code[..3]}-{code[3..]}";
        }

        // Luhn mod 32: catches any single mistyped character and most swaps of
        // two neighbours. The migration AddBookItemCode computes the same in SQL.
        private static char CheckCharacter(string body)
        {
            var factor = 2;
            var sum = 0;

            for (var i = body.Length - 1; i >= 0; i--)
            {
                var addend = factor * Alphabet.IndexOf(body[i]);
                sum += addend / Alphabet.Length + addend % Alphabet.Length;
                factor = factor == 2 ? 1 : 2;
            }

            return Alphabet[(Alphabet.Length - sum % Alphabet.Length) % Alphabet.Length];
        }
    }
}
