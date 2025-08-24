namespace Dal;
using DalApi;
using DO;
using System.Runtime.CompilerServices;

internal class AssignmentImplementation : IAssignment
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Assignment item)//on ne verifie pas l'id car il est creer 
    {
            int nextID = Config.NextAssignmentId;
            Assignment assignment = item with { id = nextID };//pas sur de cette ligne qui est cense remplace les 2 lignes du dessous 

            //Assignment temp = new Assignment(Config.NextAssignmentId, item.callId, item.volunteerId,
            //item.startTreatment, item.finishTreatment, item.finishType);

            DataSource.AssignmentsList.Add(assignment);

    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)//stage 2 
    {
        if (DataSource.VolunteersList.RemoveAll(x => x?.id == id) == 0)
            throw new DalDoesNotExistException("Can't delete a assignment that doesn't exist");
    }
    //public void Delete(int id)//stage 1
    //{
    //    if (!DataSource.AssignmentsList.Any(c => c.id == id))//copilot :do func to find if there is a assigment with this id
    //        throw new Exception($"There is no assigment with ID={id}");
    //    foreach (var assignment in DataSource.AssignmentsList)
    //        if (assignment.id == id)
    //        {
    //            DataSource.AssignmentsList.Remove(assignment);
    //            break;
    //        }

    //}
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.AssignmentsList.Clear();
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(int id)//stage 2 
    {
        //foreach (var assignment in DataSource.AssignmentsList)//stage 1
        //    if (assignment.id == id)//stage 1
        //        return assignment;//stage 1
        //return null;//stage 1
        return DataSource.AssignmentsList.FirstOrDefault(item=>item.id == id);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(Func<Assignment,bool> filter)//stage 2
        => filter == null ?
        throw new DalNoFilterException("No filter provided")
        : DataSource.AssignmentsList.FirstOrDefault(filter);

    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Assignment> ReadAll(Func<Assignment, bool>? filter = null)
        => filter == null ?
        DataSource.AssignmentsList.Select(item => item)
        : DataSource.AssignmentsList.Where(filter);


    //stage 1
    //public List<Assignment> ReadAll()
    //{
    //    return new List<Assignment>(DataSource.AssignmentsList);    
    //}
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Assignment item)//stage 2 
    {
        var existingAssignment = Read(item.id);
        if (existingAssignment != null)
        {
            DataSource.AssignmentsList.Remove(existingAssignment);
            DataSource.AssignmentsList.Add(item);
        }
        else
        {
            throw new DalDoesNotExistException($"Assignment with ID={item.id} does not exist");
        }
    }

    //public void Update(Assignment item)//stage 1
    //{
    //    foreach (var assignment in DataSource.AssignmentsList)
    //    {
    //        if (assignment.id == item.id)
    //        {
    //            Assignment temp = new Assignment(item.id, item.callId, item.volunteerId, item.startTreatment, item.finishTreatment, item.finishType);
    //            Delete(assignment.id);    
    //            DataSource.AssignmentsList.Add(temp);
    //            return;
    //        }

    //    }
    //    throw new Exception($"There is no assigment with ID={item.id}");
    //}
}
