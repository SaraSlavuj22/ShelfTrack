using ShelfTrack.Models;

namespace ShelfTrack.Services
{
    public static class Helpers
    {
        public static string Status(CopyStatus status)
        {
            if (status == CopyStatus.Lent)
            {
                return "Pozajmljena";
            }
            if (status == CopyStatus.Lost)
            {
                return "Izgubljena";
            }
            return "Dostupna";
        }

        public static string Condition(BookCondition condition)
        {
            if (condition == BookCondition.New)
            {
                return "Nova";
            }
            if (condition == BookCondition.Worn)
            {
                return "Pohabana";
            }
            if (condition == BookCondition.Damaged)
            {
                return "Oštećena";
            }
            return "Dobra";
        }

        public static string CleanIsbn(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                return null;
            }
            string digits = isbn.Replace("-", "").Replace(" ", "");
            if (digits.Length != 13)
            {
                return null;
            }
            foreach (char c in digits)
            {
                if (!char.IsDigit(c))
                {
                    return null;
                }
            }
            return digits;
        }
    }
}
