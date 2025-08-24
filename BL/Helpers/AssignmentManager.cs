
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers;

internal static class AssignmentManager
{

    internal static ObserverManager Observers = new(); //stage 5

    private static DalApi.IDal s_dal = DalApi.Factory.Get; //stage 4

}
