using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalApi
{
    public interface ICrud<T> where T : class
    {
        void Create(T item); 
        T? Read(int id);//stage 1 
        //List<T> ReadAll();//stage 1

        T? Read(Func<T, bool> filter);//stage 2 
        IEnumerable<T> ReadAll(Func <T ,bool>? filter = null); //stage 2
        void Update(T item); 
        void Delete(int id); 
        void DeleteAll(); 
    }
}
