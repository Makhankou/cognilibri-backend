namespace LibraryApp.Api.Helpers
{
    public static class Isbn
    {
        // Returns the ISBN without hyphens and spaces (ISBN-10 may end in X), or
        // null when it isn't a valid ISBN-10 or ISBN-13 (wrong length or check digit).
        public static string? Normalize(string input)
        {
            var isbn = input.Replace("-", "").Replace(" ", "").ToUpperInvariant();

            return isbn.Length switch
            {
                10 when IsValidIsbn10(isbn) => isbn,
                13 when IsValidIsbn13(isbn) => isbn,
                _ => null
            };
        }

        // Weights 10 down to 1; the sum must divide by 11. X stands for 10 in the last place.
        private static bool IsValidIsbn10(string isbn)
        {
            var sum = 0;

            for (var i = 0; i < 10; i++)
            {
                int digit;

                if (i == 9 && isbn[i] == 'X')
                {
                    digit = 10;
                }
                else if (char.IsAsciiDigit(isbn[i]))
                {
                    digit = isbn[i] - '0';
                }
                else
                {
                    return false;
                }

                sum += digit * (10 - i);
            }

            return sum % 11 == 0;
        }

        // Weights alternate 1 and 3; the sum must divide by 10.
        private static bool IsValidIsbn13(string isbn)
        {
            if (!isbn.All(char.IsAsciiDigit))
            {
                return false;
            }

            var sum = 0;

            for (var i = 0; i < 13; i++)
            {
                sum += (isbn[i] - '0') * (i % 2 == 0 ? 1 : 3);
            }

            return sum % 10 == 0;
        }
    }
}
