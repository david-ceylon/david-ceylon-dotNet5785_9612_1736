namespace Dal;
using System.Xml.Linq;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

internal class VolunteerImplementation : IVolunteer
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Volunteer item)
    {
        XElement volunteersRootElem = XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml);

        if (volunteersRootElem.Elements().Any(v => (int?)v.Element("id") == item.id))
            throw new DalAlreadyExistsException($"Volunteer with ID={item.id} already exists");

        volunteersRootElem.Add(createVolunteerElement(item));

        XMLTools.SaveListToXMLElement(volunteersRootElem, Config.s_volunteers_xml);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        XElement volunteersRootElem = XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml);

        (volunteersRootElem.Elements().FirstOrDefault(v => (int?)v.Element("id") == id)
            ?? throw new DalDoesNotExistException("Can't delete a volunteer that doesn't exist"))
            .Remove();

        XMLTools.SaveListToXMLElement(volunteersRootElem, Config.s_volunteers_xml);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XElement volunteersRootElem = new XElement("Volunteers");
        XMLTools.SaveListToXMLElement(volunteersRootElem, Config.s_volunteers_xml);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(int id)
    {
        XElement volunteersRootElem = XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml);

        return (from v in volunteersRootElem.Elements()
                where (int?)v.Element("id") == id
                select createVolunteerFromElement(v)).FirstOrDefault();
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(Func<Volunteer, bool> filter)
    {
        XElement volunteersRootElem = XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml);

        return (from v in volunteersRootElem.Elements()
                let volunteer = createVolunteerFromElement(v)
                where filter(volunteer)
                select volunteer).FirstOrDefault();
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Volunteer> ReadAll(Func<Volunteer, bool>? filter = null)
    {
        XElement volunteersRootElem = XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml);

        var volunteers = from v in volunteersRootElem.Elements()
                         select createVolunteerFromElement(v);

        return filter == null ? volunteers : volunteers.Where(filter);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Volunteer item)
    {
        XElement volunteersRootElem = XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml);

        (volunteersRootElem.Elements().FirstOrDefault(v => (int?)v.Element("id") == item.id)
            ?? throw new DalDoesNotExistException($"Volunteer with ID={item.id} does not exist"))
            .Remove();

        volunteersRootElem.Add(createVolunteerElement(item));
        XMLTools.SaveListToXMLElement(volunteersRootElem, Config.s_volunteers_xml);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    private XElement createVolunteerElement(Volunteer volunteer)
    {
        return new XElement("Volunteer",
            new XElement("id", volunteer.id),
            new XElement("fullName", volunteer.fullName),
            new XElement("phoneNumber", volunteer.phoneNumber),
            new XElement("email", volunteer.email),
            new XElement("role", volunteer.role),
            new XElement("active", volunteer.active),
            new XElement("passWord", volunteer.passWord),
            new XElement("address", volunteer.address),
            new XElement("latitude", volunteer.latitude),
            new XElement("longitude", volunteer.longitude),
            new XElement("maximumDistanceToReceiveCall", volunteer.maximumDistanceToReceiveCall),
            new XElement("typeOfDistance", volunteer.typeOfDistance)
        );
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    private Volunteer createVolunteerFromElement(XElement element)
    {
        return new Volunteer(
            (int)element.Element("id"),
            (string)element.Element("fullName"),
            (string)element.Element("phoneNumber"),
            (string)element.Element("email"),
            (Role)Enum.Parse(typeof(Role), (string)element.Element("role")),
            (bool)element.Element("active"),
            (string?)element.Element("passWord"),
            (string?)element.Element("address"),
            (double?)element.Element("latitude"),
            (double?)element.Element("longitude"),
            (double?)element.Element("maximumDistanceToReceiveCall"),
            (TypeOfDistance)Enum.Parse(typeof(TypeOfDistance),
            (string)element.Element("typeOfDistance"))
        );
    }
}

