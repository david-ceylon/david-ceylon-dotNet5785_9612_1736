///<summary>
///interface for the volunteer
/// </summary>
///
///



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BlApi;

public interface IVolunteer : IObservable //stage 5 
{
    //renvoie le Role de volunteer ou une erreur si non trouve ou mdp incorect 
    BO.Role ReadRole(string volunteerName,string password);


    //renvoie une (liste ?) de volunteerInList si le premier paremetre est null alors tout le monde 
    //sinon on revoie une liste selon le premier parametre (active ou pas) et trier selon le deuxieme 
    //si le deuxieme est nul on trie selon l'id 
    IEnumerable<BO.VolunteerInList>? ReadVolunteers(bool? active, BO.VolunteerInListData? dataToSort);
    
    
    //recois l'id d'un volunteer et renvoie un BO.Volunteer (on doit crer donc un BO.CallInProgress)
    //si pas trouver on a recu un throw de call qu'il faudra faire passer
    BO.Volunteer ReadVolunteerAndHisCall(int volunteerId);

    //verifier que c'est le manger ou le volunteer lui meme qui fait la demande 
    //verifier la justesse de tout le data (si il est au bon format)
    //verifier la validite de la tz et de l'adresse 
    //verifier quelles donnees essaie d'etre modifier en comparant avec dal et est ce que le demandeur est habilite
    //on cree un DO.Volunteer et on le passe a la DAL
    //si le volunteer n'existe pas on renvoie une erreur 
    //si dal nous envoie une erruer on la renvoie
    void UpdateVolunteer(BO.Volunteer volunteer,int volunteerId);


    //on verifie si on peut l'effacer (si il a des calls en cours ou pas)
    //si non on revoie une erreur 
    //si oui on dit a dal de le supprimer 
    //si dal revoie une erreur on la renvoie 
    void DeleteVolunteer(int volunteerId);

    //on verifie les formats 
    //on verifie la logique des donnees 
    //on cree un DO.Volunteer et on le passe a la DAL
    //si dal nous envoie une erreur on la renvoie
    //si le volunteer existe deja on renvoie une erreur
    void CreateVolunteer(BO.Volunteer volunteer);

    int GetVolunteerIdByName(string volunteerName);

}
