
using DalApi;
using System.Runtime.CompilerServices;

namespace Helpers;

/// <summary>
/// Internal BL manager for all Application's Clock logic policies
/// </summary>
internal static class AdminManager //stage 4
{
    #region Stage 4
    private static readonly DalApi.IDal s_dal = DalApi.Factory.Get; //stage 4
    #endregion Stage 4

    #region Stage 5
    internal static event Action? ConfigUpdatedObservers; //prepared for stage 5 - for config update observers
    internal static event Action? ClockUpdatedObservers; //prepared for stage 5 - for clock update observers
    #endregion Stage 5

    #region Stage 4
    /// <summary>
    /// Property for providing/setting current configuration variable value for any BL class that may need it
    /// </summary>
    internal static TimeSpan RiskRange
    {
        get => s_dal.Config.RiskRange;
        set
        {
            s_dal.Config.RiskRange = value;
            ConfigUpdatedObservers?.Invoke(); // stage 5
        }
    }

    /// <summary>
    /// Property for providing current application's clock value for any BL class that may need it
    /// </summary>
    internal static DateTime Now { get => s_dal.Config.Clock; } //stage 4

    internal static void ResetDB() //stage 4
    {
        lock (BlMutex) //stage 7
        {
            s_dal.ResetDB();
            AdminManager.UpdateClock(AdminManager.Now); //stage 5 - needed since we want the label on Pl to be updated
            AdminManager.RiskRange = AdminManager.RiskRange; // stage 5 - needed to update PL 
        }
    }

    internal static void InitializeDB() //stage 4
    {
        lock (BlMutex) //stage 7
        {
            DalTest.Initialization.DO();
            AdminManager.UpdateClock(AdminManager.Now);  //stage 5 - needed since we want the label on Pl to be updated
            AdminManager.RiskRange = AdminManager.RiskRange; // stage 5 - needed for update the PL 
        }
    }

    private static Task? _periodicTask = null;

    /// <summary>
    /// Method to perform application's clock from any BL class as may be required
    /// </summary>
    /// <param name="newClock">updated clock value</param>
    internal static void UpdateClock(DateTime newClock) // Stage 4-7
    {
        var oldClock = s_dal.Config.Clock; // Stage 4
        s_dal.Config.Clock = newClock; // Stage 4

        // TODO:
        // Add calls here to any logic method that should be called periodically,
        // after each clock update.
        // For example, periodic students' updates:
        // Go through all students to update properties that are affected by the clock update
        // (students become inactive after 5 years, etc.).

        // StudentManager.PeriodicStudentsUpdates(oldClock, newClock); // Stage 4

        // Check if the periodic task is null or already completed
        if (_periodicTask is null || _periodicTask.IsCompleted) // Stage 7
        {
            IEnumerable<DO.Call> calls;
            IEnumerable<DO.Assignment> assignments;
            IEnumerable<DO.Volunteer> volunteers;
            DateTime dalClock; //stage 7
            TimeSpan dalRiskRang;

            // Charger toutes les appels depuis le DAL
            lock (AdminManager.BlMutex)//stage 7
            {
                calls = s_dal.Call.ReadAll();
                assignments = s_dal.Assignment.ReadAll();
                dalClock = s_dal.Config.Clock;
                dalRiskRang = s_dal.Config.RiskRange;
                volunteers = s_dal.Volunteer.ReadAll();
            }
            _periodicTask = Task.Run(() =>
            {
                foreach (var assignment in assignments)
                {
                    if (assignment.finishType == null)
                    {
                        try
                        {
                            DO.Call call = calls.FirstOrDefault(x=>x.id==assignment.callId);

                            if (call.maxTime < newClock)
                            {
                                // Update the assignment with an expired status
                                var updatedAssignment = new DO.Assignment(
                                    id: assignment.id,
                                    callId: assignment.callId,
                                    volunteerId: assignment.volunteerId,
                                    startTreatment: assignment.startTreatment,
                                    finishTreatment: call.maxTime,
                                    finishType: DO.FinishType.expired
                                );
                                lock (AdminManager.BlMutex)
                                s_dal.Assignment.Update(updatedAssignment); // Ensure correct object passed for update
                            }
                        }
                        catch (DO.DalDoesNotExistException ex)
                        {
                            // Log or rethrow the exception as needed
                            Console.WriteLine($"Error: {ex.Message}");
                            throw;
                        }
                    }
                }
            });
        }

        //Calling all the observers of clock update
        ClockUpdatedObservers?.Invoke(); //prepared for stage 5
    }

    
#endregion Stage 4


    #region Stage 7 base

    /// <summary>    
    /// Mutex to use from BL methods to get mutual exclusion while the simulator is running
    /// </summary>
    internal static readonly object BlMutex = new(); // BlMutex = s_dal; // This field is actually the same as s_dal - it is defined for readability of locks
    /// <summary>
    /// The thread of the simulator
    /// </summary>
    private static volatile Thread? s_thread;
    /// <summary>
    /// The Interval for clock updating
    /// in minutes by second (default value is 1, will be set on Start())    
    /// </summary>
    private static int s_interval = 1;
    /// <summary>
    /// The flag that signs whether simulator is running
    /// 
    private static volatile bool s_stop = false;


    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7                                                 
    public static void ThrowOnSimulatorIsRunning()
    {
        if (s_thread is not null)
            throw new BO.BLTemporaryNotAvailableException("Cannot perform the operation since Simulator is running");
    }

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7                                                 
    internal static void Start(int interval)
    {
        if (s_thread is null)
        {
            s_interval = interval;
            s_stop = false;
            s_thread = new(clockRunner) { Name = "ClockRunner" };
            s_thread.Start();
        }
    }

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7                                                 
    internal static void Stop()
    {
        if (s_thread is not null)
        {
            s_stop = true;
            s_thread.Interrupt(); //awake a sleeping thread
            s_thread.Name = "ClockRunner stopped";
            s_thread = null;
        }
    }

    private static Task? _simulateTask = null;

    private static void clockRunner()
    {
        while (!s_stop)
        {
            UpdateClock(Now.AddMinutes(s_interval));

            //TO_DO:
            //Add calls here to any logic simulation that was required in stage 7
            //for example: course registration simulation
            if (_simulateTask is null || _simulateTask.IsCompleted)//stage 7
                _simulateTask = Task.Run(() => VolunteerManager.SimulateVolunteerCallHandling());

            //etc...

            try
            {
                Thread.Sleep(1000); // 1 second
            }
            catch (ThreadInterruptedException) { }
        }
    }
    #endregion Stage 7 base
}