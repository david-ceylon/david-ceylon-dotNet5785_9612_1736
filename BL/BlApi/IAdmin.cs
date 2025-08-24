///<summary>
///interface for the admin
/// </summary>
///



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi;

public interface IAdmin
{
    #region Stage 5
    void AddConfigObserver(Action configObserver);
    void RemoveConfigObserver(Action configObserver);
    void AddClockObserver(Action clockObserver);
    void RemoveClockObserver(Action clockObserver);
    #endregion Stage 5

    TimeSpan GetRiskRange(); 
    void SetRiskRange(TimeSpan riskRange); 
    void InitializeDB();
    void ResetDB(); 
    DateTime GetClock(); 
    void ForwardClock(BO.TimeUnit unit);

    void StartSimulator(int interval); //stage 7 
    void StopSimulator(); //stage 7
}
