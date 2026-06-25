namespace PSManager.Core.Models;

/// <summary>نوع الجهاز.</summary>
public enum DeviceType
{
    PS4 = 0,
    PS5 = 1
}

/// <summary>نوع اللعب: فردي أو ملتي.</summary>
public enum PlayMode
{
    Single = 0,
    Multi = 1
}

/// <summary>حالة الجلسة.</summary>
public enum SessionStatus
{
    Active = 0,
    Finished = 1
}

/// <summary>صلاحية المستخدم.</summary>
public enum UserRole
{
    Owner = 0,
    Staff = 1
}
