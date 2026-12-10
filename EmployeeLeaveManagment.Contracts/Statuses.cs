namespace EmployeeLeaveManagment.Contracts;

public static class LeaveRequestStatus
{
    public const string Submitted = "Submitted";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";
    public const string PendingClearance = "Pending Clearance";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
}

public static class ClearanceStatus
{
    public const string Pending = "Pending Clearance";
    public const string Completed = "Completed";
}

public static class ApprovalStatus
{
    public const string Pending = "Pending";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";
}

public static class EmployeeStatus
{
    public const string Active = "Active";
    public const string Deactivated = "Deactivated";
    public const string Suspended = "Suspended";
}
