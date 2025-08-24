namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

[Serializable]
internal class CallImplementation : ICall
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Call item)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml); 
        Call call = item with { id = Config.NextCallId };
        Calls.Add(call);
        XMLTools.SaveListToXMLSerializer<Call>(Calls, Config.s_calls_xml);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        if (Calls.RemoveAll(it => it.id == id) == 0)
            throw new DalDoesNotExistException("Can't delete a call that doesn't exist");
        XMLTools.SaveListToXMLSerializer<Call>(Calls, Config.s_calls_xml);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XMLTools.SaveListToXMLSerializer<Call>(new List<Call>(), Config.s_calls_xml);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(int id)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        return Calls.FirstOrDefault(it => it.id == id);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(Func<Call, bool> filter)
    {
        if (filter == null)
            throw new DalNoFilterException("No filter provided");
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        return Calls.FirstOrDefault(filter);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Call> ReadAll(Func<Call, bool>? filter = null)
    {
        return XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Call item)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        var existingCall = Read(item.id);
        if (existingCall != null)
        {
            Calls.Remove(existingCall);
            Calls.Add(item);
            XMLTools.SaveListToXMLSerializer<Call>(Calls, Config.s_calls_xml);
        }
        else
        {
            throw new DalDoesNotExistException("Can't update a call that doesn't exist");
        }

    }
}
