using System;
using System.Collections.Generic;
using System.Text;
using System.Linq.Expressions;
using System.Linq;

namespace BlogCore.AccesoDatos.Data.Repository
{
    //es una interfaz que usa una clase para estandarizar la consulta y eliminación,
    //los update son diferentes de clase a clase por eso no se incluye
    public interface IRepository<T> where T:class
    {
        T Get(int id);

        IEnumerable<T> GetAll(
            Expression<Func<T,bool>>filter=null,//por defecto el filtro es nulo para que tenga todos los registros
            Func<IQueryable<T>,IOrderedQueryable<T>> orderBy=null,
            string includeProperties=null //cuando quieres incluir tablas que están unidas
            );

        T GetFirstOrDefault(
            Expression<Func<T, bool>> filter = null,//por defecto el filtro es nulo para que tenga todos los registros
            string includeProperties=null
            );

        void Add(T entity);//pasa toda la entidad

        void Remove(int id);//pasa el id de la entidad a remover

        void Remove(T entity);//pasa la entidad a remover
    }
}
