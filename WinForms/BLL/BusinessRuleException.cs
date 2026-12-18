namespace WinForms.BLL
{
    // Thrown when a rule is broken, so the form can show the message to the user
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message) { }
    }
}