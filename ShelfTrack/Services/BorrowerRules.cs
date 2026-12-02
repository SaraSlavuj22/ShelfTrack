namespace ShelfTrack.Services
{
    /// BorrowerRules - pravila validacije podataka o pozajmljivacu
    public static class BorrowerRules
    {
        /// Validate - vraca poruku o gresci ili null ako su podaci ispravni
        public static string Validate(string firstName, string phone, string email)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                return "Ime je obavezno.";
            }
            if (string.IsNullOrWhiteSpace(phone) && string.IsNullOrWhiteSpace(email))
            {
                return "Unesite bar telefon ili email.";
            }
            if (!string.IsNullOrWhiteSpace(phone) && !IsValidPhone(phone))
            {
                return "Telefon nije u ispravnom formatu.";
            }
            if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email))
            {
                return "Email nije u ispravnom formatu.";
            }
            return null;
        }

        /// IsValidPhone - dozvoljene su cifre, razmak, +, - i /, najmanje 6 cifara
        public static bool IsValidPhone(string phone)
        {
            int digits = 0;
            foreach (char c in phone.Trim())
            {
                if (char.IsDigit(c))
                {
                    digits++;
                }
                else if (c != ' ' && c != '+' && c != '-' && c != '/')
                {
                    return false;
                }
            }
            return digits >= 6;
        }

        /// IsValidEmail - tacno jedan @, i tacka u delu posle @
        public static bool IsValidEmail(string email)
        {
            email = email.Trim();
            int at = email.IndexOf('@');
            if (at <= 0 || at != email.LastIndexOf('@'))
            {
                return false;
            }
            string domain = email.Substring(at + 1);
            int dot = domain.LastIndexOf('.');
            return dot > 0 && dot < domain.Length - 1 && !email.Contains(" ");
        }
    }
}