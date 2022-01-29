using BlogCore.AccesoDatos.Data.Repository;
using BlogCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BlogCore.AccesoDatos.Data
{
    class SliderRepository : Repository<Slider>, ISliderRepository
    {
        private readonly ApplicationDbContext _db; //para utilizar el dbContext

        public SliderRepository(ApplicationDbContext dbContext):base(dbContext)//el constructor necesita el contexto para conectar a la base
        {
            _db = dbContext;
        }
        /// <summary>
        /// Actualiza el registro en el modelo Slider 
        /// </summary>
        /// <param name="slider">modelo</param>
        public void Update(Slider slider)
        {
            var objDesdeDb = _db.Slider.FirstOrDefault(s => s.Id == slider.Id);
            objDesdeDb.Nombre = slider.Nombre;
            objDesdeDb.Estado = slider.Estado;
            objDesdeDb.UrlImagen = slider.UrlImagen;
            
        }
    }
}
