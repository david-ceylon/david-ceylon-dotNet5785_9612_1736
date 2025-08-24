namespace Dal;
using DalApi;
using DO;
using System.Runtime.CompilerServices;

internal class VolunteerImplementation : IVolunteer
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Volunteer item)
    {
        // Check if any volunteer has the same ID
        if (Read(item.id) is not null)
        {
            throw new DalAlreadyExistsException($"Volunteer with ID={item.id} already exists");
        }
        else
        {

            DataSource.VolunteersList.Add(item);
        }
    }

    //j'ai supprime l'ancienne version de cette fonction (Delete)
    //on peut voir a quoi elle ressemblait dans les autres implementation
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id) //stage 2
    {
        if (DataSource.VolunteersList.RemoveAll(x => x?.id == id)==0)
            throw new DalDoesNotExistException("Can't delete a volunteer that doesn't exist");
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.VolunteersList.Clear();
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(int id)//stage 2 
    {
        //foreach (var volunteer in DataSource.VolunteersList)//stage 1
        //    if (volunteer.id == id)//stage 1
        //        return volunteer;//stage 1
        //return null;//stage 1
        return DataSource.VolunteersList.FirstOrDefault(item => item.id == id);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(Func<Volunteer,bool> filter)//stage 2 
        =>filter ==null ?
        throw new DalNoFilterException("No filter provided")
        : DataSource.VolunteersList.FirstOrDefault(filter);

    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Volunteer> ReadAll(Func<Volunteer, bool>? filter = null)
        => filter == null ?
        DataSource.VolunteersList.Select(item => item)
        : DataSource.VolunteersList.Where(filter);

    //stage 1
    //public List<Volunteer> ReadAll()
    //{
    //    return new List<Volunteer>(DataSource.VolunteersList);
    //}
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Volunteer item)//stage 2 
    {
        var existingVolunteer = Read(item.id);//renvoie null si le volontaire n'existe pas
        if (existingVolunteer is not null)
        {
            DataSource.VolunteersList.Remove(existingVolunteer);
            DataSource.VolunteersList.Add(item);
        }
        else
        {
            throw new DalDoesNotExistException($"Volunteer with ID={item.id} does not exist");
        }
    }
    //public void Update(Volunteer item)//stage 1
    //{
    //    foreach (var volunteer in DataSource.VolunteersList)
    //    {
    //        if (volunteer.id == item.id)
    //        {
    //            Delete(volunteer.id);
    //            Create(item);
    //            return;
    //        }
    //    }
    //    throw new Exception($"Volunteer with ID={item.id} not exists");
    //}
}
