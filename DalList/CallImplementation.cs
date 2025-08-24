
namespace Dal;
using DalApi;
using DO;
using System.Runtime.CompilerServices;

internal class CallImplementation : ICall
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Call item)//on ne verifie pas l'id car il est creer 
    {
            Call call = item with { id = Config.NextCallId };//pas sur de cette ligne qui est cense remplace les 2 lignes du dessous 

            //Call temp = new Call(Config.NextCallId, item.callType, item.address, item.latitude,
            //item.longitude, item.startTime, item.Description, item.maxTime);

            DataSource.CallsList.Add(call);
        
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)//stage 2 
    {
        if (DataSource.VolunteersList.RemoveAll(x => x?.id == id) == 0)
            throw new DalDoesNotExistException("Can't delete a call that doesn't exist");
    }

    //public void Delete(int id)//stage 1 
    //{
    //    if (!DataSource.CallsList.Any(c => c.id == id))//copilot :do func to find if there is a call with this id
    //        throw new Exception($"There is no Call with ID={id}");
    //    foreach (var call in DataSource.CallsList)
    //        if (call.id == id)
    //        {
    //            DataSource.CallsList.Remove(call);
    //            break;
    //        }

    //}
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.CallsList.Clear();
    }

    public Call? Read(int id)//stage 2 
    {
        //foreach (var call in DataSource.CallsList)//stage 1
        //    if (call.id == id)//stage 1
        //        return call;//stage 1
        //return null;//stage 1
        return DataSource.CallsList.FirstOrDefault(c => c.id == id);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(Func<Call, bool> filter)//stage 2
        => filter == null ?
        throw new DalNoFilterException("No filter provided")
        : DataSource.CallsList.FirstOrDefault(filter);

    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Call> ReadAll(Func<Call, bool>? filter = null)
        => filter == null ?
        DataSource.CallsList.Select(item => item)
        : DataSource.CallsList.Where(filter);


    //stage 1
    //public List<Call> ReadAll()
    //{
    //    return new List<Call>(DataSource.CallsList);
    //}

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Call item)//stage 2 
    {
        var existingCall = Read(item.id);
        if (existingCall != null)
        {
            DataSource.CallsList.Remove(existingCall);
            DataSource.CallsList.Add(item);
        }
        else
        {
            throw new DalDoesNotExistException($"Call with ID={item.id} does not exist");
        }
    }
    //public void Update(Call item)//stage 1
    //{
    //    foreach (var call in DataSource.CallsList)
    //    {
    //        if (call.id == item.id)
    //        {
    //            Call temp = new Call(item.id, item.callType, item.address, item.latitude, item.longitude,
    //                item.startTime, item.Description, item.maxTime);

    //            Delete(item.id);
    //            DataSource.CallsList.Add(temp);
    //            return;
    //        }
    //        throw new Exception($"There is no Call with ID={item.id}");
    //    }
    //}
}
