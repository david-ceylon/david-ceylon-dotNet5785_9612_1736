using System;
using System.Collections;

namespace PL
{
    internal class VolunteerCollection : IEnumerable
    {
        static readonly IEnumerable<BO.VolunteerInListData> s_enums =
            (Enum.GetValues(typeof(BO.VolunteerInListData)) as IEnumerable<BO.VolunteerInListData>)!;

        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
    }
    internal class RoleCollection : IEnumerable
    {
        static readonly IEnumerable<BO.Role> s_enums =
            (Enum.GetValues(typeof(BO.Role)) as IEnumerable<BO.Role>)!;
        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
    }

    internal class DistanceTypeCollection : IEnumerable
    {
        static readonly IEnumerable<BO.TypeOfDistance> s_enums =
            (Enum.GetValues(typeof(BO.TypeOfDistance)) as IEnumerable<BO.TypeOfDistance>)!;
        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
    }

    internal class CallInListCollection : IEnumerable
    {
        static readonly IEnumerable<BO.CallInListData> s_enums =
            (Enum.GetValues(typeof(BO.CallInListData)) as IEnumerable<BO.CallInListData>)!;
        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
    }

    internal class DataToFilterClosedCallCollection : IEnumerable
    {
        static readonly IEnumerable<BO.CallType> s_enums =
            (Enum.GetValues(typeof(BO.CallType)) as IEnumerable<BO.CallType>)!;
        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
    }

    internal class DataToSortClosedCallCollection : IEnumerable
    {
        static readonly IEnumerable<BO.ClosedCallInListData> s_enums =
            (Enum.GetValues(typeof(BO.ClosedCallInListData)) as IEnumerable<BO.ClosedCallInListData>)!;
        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
    }

    internal class DataToSortOpenCallCollection : IEnumerable
    {
        static readonly IEnumerable<BO.OpenCallInListData> s_enums =
            (Enum.GetValues(typeof(BO.OpenCallInListData)) as IEnumerable<BO.OpenCallInListData>)!;
        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
    }
}