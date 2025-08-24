using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal;
using DalApi;
using System.Runtime.CompilerServices;

//sealed internal class DalList : IDal
//{
//    public static IDal Instance { get; } = new DalList();
//    private DalList() { }


//    public IAssignment Assignment { get; } = new AssignmentImplementation();

//    public ICall Call { get; } = new CallImplementation();

//    public IVolunteer Volunteer {  get; }  = new VolunteerImplementation();

//    public IConfig Config { get; } = new ConfigImplementation();

//    public void ResetDB()
//    {
//        Assignment.DeleteAll();
//        Call.DeleteAll();
//        Volunteer.DeleteAll();
//        Config.Reset();
//    }
//}


sealed internal class DalList : IDal
{
    // Utilisation de Lazy<T> pour une initialisation paresseuse et thread-safe
    // Déclaration d'un champ lazyInstance de type Lazy<T>
    // garantit que l'instance de DalList est créée de manière paresseuse
    // (lorsqu'elle est nécessaire pour la première fois) et de manière thread-safe.
    // Le délégué () => new DalList() est utilisé pour créer l'instance.
    private static readonly Lazy<IDal> lazyInstance = new Lazy<IDal>(() => new DalList());

    // Propriété pour accéder à l'instance unique
    public static IDal Instance => lazyInstance.Value;

    // Constructeur privé pour empêcher l'instanciation directe
    private DalList() { }

    public IAssignment Assignment { [MethodImpl(MethodImplOptions.Synchronized)] get; } = new AssignmentImplementation();
    public ICall Call { [MethodImpl(MethodImplOptions.Synchronized)] get; } = new CallImplementation();
    public IVolunteer Volunteer { [MethodImpl(MethodImplOptions.Synchronized)] get; } = new VolunteerImplementation();
    public IConfig Config { [MethodImpl(MethodImplOptions.Synchronized)] get; } = new ConfigImplementation();

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void ResetDB()
    {
        Assignment.DeleteAll();
        Call.DeleteAll();
        Volunteer.DeleteAll();
        Config.Reset();
    }
}

