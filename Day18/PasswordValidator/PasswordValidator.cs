public static class PasswordValidator
{
    public static bool IsValid(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        bool hasUppercase = false;
        bool hasDigit = false;

        foreach (char character in password)
        {
            if (char.IsUpper(character))
            {
                hasUppercase = true;
            }

            if (char.IsDigit(character))
            {
                hasDigit = true;
            }
        }

        return password.Length >= 8 &&
               hasUppercase &&
               hasDigit;
    }
}