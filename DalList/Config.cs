using System.Runtime.CompilerServices;

namespace Dal;

internal static class Config
{
    // for the running ID number  of Call
    internal const int startCallId = 0;
    private static int nextCallId = startCallId;

    internal static int NextCallId { [MethodImpl(MethodImplOptions.Synchronized)] 
        get => nextCallId++; }

    // for the running ID number  of Assignment
    internal const int startAssignmentId = 9990000;
    private static int nextAssignmentId = startAssignmentId;
    internal static int NextAssignmentId { [MethodImpl(MethodImplOptions.Synchronized)]
        get => nextAssignmentId++; }

    // the system clock
    internal static DateTime Clock { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)]  set; }/* = DateTime.Now*/

    // Time range from which onwards reading is considered at risk.
    internal static TimeSpan RiskRange { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } /*= TimeSpan.FromDays(1);*/

    [MethodImpl(MethodImplOptions.Synchronized)]
    internal static void Reset()
    {
        nextCallId = startCallId;
        nextAssignmentId = startAssignmentId;
        Clock = DateTime.Now;
        RiskRange = TimeSpan.FromDays(1);
    }
}

