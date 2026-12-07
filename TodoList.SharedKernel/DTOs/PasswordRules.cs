namespace TodoList.SharedKernel.DTOs
{
    public static class PasswordRules
    {
        public const string Pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$";
        public const string Message = "Password must be at least 8 characters and contain an uppercase letter, a lowercase letter and a digit.";
    }
}