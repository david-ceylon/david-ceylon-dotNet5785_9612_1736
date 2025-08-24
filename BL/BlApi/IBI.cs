///<summary>
///global interface 
/// </summary>
///
///



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi;

public interface IBl
{
    IAdmin Admin { get; }
    ICall Call { get; }
    IVolunteer Volunteer { get; }
}
