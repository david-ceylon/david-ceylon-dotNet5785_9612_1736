namespace BlImplementation;

using BlApi;
using DalTest;
using Helpers;

internal class AdminImplementation : IAdmin
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    #region Stage 5
    public void AddClockObserver(Action clockObserver) =>
   AdminManager.ClockUpdatedObservers += clockObserver;
    public void RemoveClockObserver(Action clockObserver) =>
   AdminManager.ClockUpdatedObservers -= clockObserver;
    public void AddConfigObserver(Action configObserver) =>
   AdminManager.ConfigUpdatedObservers += configObserver;
    public void RemoveConfigObserver(Action configObserver) =>
   AdminManager.ConfigUpdatedObservers -= configObserver;

    #endregion Stage 5
    public void ForwardClock(BO.TimeUnit unit)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        switch (unit)
        {
            case BO.TimeUnit.Minute:
                AdminManager.UpdateClock(AdminManager.Now.AddMinutes(1));
                break;
            case BO.TimeUnit.Hour:
                AdminManager.UpdateClock(AdminManager.Now.AddHours(1));
                break;
            case BO.TimeUnit.Day:
                AdminManager.UpdateClock(AdminManager.Now.AddDays(1));
                break;
            case BO.TimeUnit.Month:
                AdminManager.UpdateClock(AdminManager.Now.AddMonths(1));
                break;
            case BO.TimeUnit.Year:
                AdminManager.UpdateClock(AdminManager.Now.AddYears(1));
                break;
        }

    }

    public DateTime GetClock() => AdminManager.Now;

    public TimeSpan GetRiskRange() => AdminManager.RiskRange;

    public void InitializeDB()
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        ResetDB();
        Initialization.DO();
        AdminManager.UpdateClock(AdminManager.Now);//ces 2 lignes changent rien mais servent a peler les observateur de admin manager 
        AdminManager.RiskRange = AdminManager.RiskRange;
    }

    public void ResetDB()
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        _dal.ResetDB();
        AdminManager.UpdateClock(AdminManager.Now);//ces 2 lignes changent rien mais servent a peler les observateur de admin manager 
        AdminManager.RiskRange = AdminManager.RiskRange;
    }

    public void SetRiskRange(TimeSpan riskRange) { 
        AdminManager.ThrowOnSimulatorIsRunning();
        AdminManager.RiskRange = riskRange; }

    public void StartSimulator(int interval)  //stage 7 
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7 
        AdminManager.Start(interval); //stage 7 
    }

    public void StopSimulator()
 => AdminManager.Stop(); //stage 7
}
