using System.Runtime.CompilerServices;

namespace Dal;

internal static class DataSource
{
    internal static List<DO.Volunteer> VolunteersList { [MethodImpl(MethodImplOptions.Synchronized)] get; } = new ();
    internal static List<DO.Call> CallsList { [MethodImpl(MethodImplOptions.Synchronized)] get; } = new ();
    internal static List<DO.Assignment> AssignmentsList { [MethodImpl(MethodImplOptions.Synchronized)] get; } = new ();
    
}
