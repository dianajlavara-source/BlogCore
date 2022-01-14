using BlogCore.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogCore.AccesoDatos.Data.Repository
{
    /// <summary>
    /// Recordar que hereda de ITepository con la clase Categoria
    /// </summary>
    public interface IArticuloRepository: IRepository<Articulo>
    {
        void Update(Articulo articulo);
    }
}

