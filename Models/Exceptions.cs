namespace EmployeeManagementSystem.Models
{
    public class InvalidLeaveDateException : Exception
    {
        public InvalidLeaveDateException(string message) : base(message) { }
    }

    public class UnauthorizedLeaveActionException : Exception
    {
        public UnauthorizedLeaveActionException(string message) : base(message) { }
    }

    public class EmployeeNotFoundException : Exception
    {
        public EmployeeNotFoundException(string message) : base(message) { }
    }
}
