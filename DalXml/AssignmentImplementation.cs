
namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal class AssignmentImplementation : IAssignment
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Assignment item)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        Assignment assignment = item with { id = Config.NextAssignmentId };//a aprondir pourquoi c'est exactement "Config.NextAssignmentId" comme dans dallist ?
        Assignments.Add(assignment);
        XMLTools.SaveListToXMLSerializer<Assignment>(Assignments, Config.s_assignments_xml);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        if (Assignments.RemoveAll(it => it.id == id) == 0)
            throw new DalDoesNotExistException("Can't delete a assignment that doesn't exist");
        XMLTools.SaveListToXMLSerializer<Assignment>(Assignments, Config.s_assignments_xml);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XMLTools.SaveListToXMLSerializer<Assignment>(new List<Assignment>(), Config.s_assignments_xml);

    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(int id)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        return Assignments.FirstOrDefault(it => it.id == id);

    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(Func<Assignment, bool> filter)
    {
        if (filter == null)
            throw new DalNoFilterException("No filter provided");
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        return Assignments.FirstOrDefault(filter);                                         //pas sur de celui la 
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Assignment> ReadAll(Func<Assignment, bool>? filter = null)
    {
        return XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Assignment item)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        var existingAssignment = Read(item.id);
        if (existingAssignment != null)
        {
            Assignments.Remove(existingAssignment);
            Assignments.Add(item);
            XMLTools.SaveListToXMLSerializer<Assignment>(Assignments, Config.s_assignments_xml);
        }
        else
        {
            throw new DalNoFilterException("No filter provided");
        }

    }
}
