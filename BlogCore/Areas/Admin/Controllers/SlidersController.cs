using BlogCore.AccesoDatos.Data.Repository;
using BlogCore.Models;
using BlogCore.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace BlogCore.Areas.Admin.Controllers
{
    [Authorize]//Agrega la autorización para que solo los que son del Area lo puedan ver
    [Area("Admin")]// para autorización 
    public class SlidersController : Controller
    {
        private readonly IContenedorTrabajo _contenedorTrabajo;
        private readonly IWebHostEnvironment _hostEnvironment;//para los path de la aplicación

        public SlidersController(IContenedorTrabajo contenedorTrabajo, IWebHostEnvironment hostEnvironment)
        {
            _contenedorTrabajo = contenedorTrabajo;
            _hostEnvironment = hostEnvironment;
        }

        // GET: SlidersController
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
         

        // GET: SlidersController/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: SlidersController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Slider slider)
        {
            if (ModelState.IsValid)
            {
                string rutaPrincipal = _hostEnvironment.WebRootPath;
                var archivos = HttpContext.Request.Form.Files;
                if (slider.Id == 0)
                {
                    //nuevo imagen
                    string nombreArchivo = Guid.NewGuid().ToString();
                    var subidas = Path.Combine(rutaPrincipal, @"imagenes\sliders");

                    if (archivos.Count == 0)
                    {
                        TempData["pesan"] = "Imagen";
                        return View();
                    }
                    var extension = Path.GetExtension(archivos[0].FileName);//obteniendo la extension del archivo

                    using (var fileStreams = new FileStream(Path.Combine(subidas, nombreArchivo + extension), FileMode.Create))
                    {
                        archivos[0].CopyTo(fileStreams);
                    }
                    slider.UrlImagen = @"\imagenes\sliders\" + nombreArchivo + extension;
                    

                    _contenedorTrabajo.Slider.Add(slider);
                    _contenedorTrabajo.Save();

                    return RedirectToAction(nameof(Index));
                }
            }
            return View();
        }

        // GET: SlidersController/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var sliderDesdeDb = _contenedorTrabajo.Slider.Get(id);
            return View(sliderDesdeDb);
        }

        // POST: SlidersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Slider slider)
        {
            var sliderDesdeDB = _contenedorTrabajo.Slider.Get(slider.Id);
            
            if (ModelState.IsValid)
            {
                //nuevo imagen
                string rutaPrincipal = _hostEnvironment.WebRootPath;
                var archivos = HttpContext.Request.Form.Files;
                string nombreArchivo = Guid.NewGuid().ToString();
                var subidas = Path.Combine(rutaPrincipal, @"imagenes\sliders");
                if (archivos.Count() == 0)//vamos a mantener el archivo
                {
                    slider.UrlImagen = sliderDesdeDB.UrlImagen;
                   
                }
                else
                {

                var extension = Path.GetExtension(archivos[0].FileName);//obteniendo la extension del archivo

                using (var fileStreams = new FileStream(Path.Combine(subidas, nombreArchivo + extension), FileMode.Create))
                {
                    archivos[0].CopyTo(fileStreams);
                }
                slider.UrlImagen = @"\imagenes\sliders\" + nombreArchivo + extension;

                    var rutaImagen = Path.Combine(rutaPrincipal, sliderDesdeDB.UrlImagen.TrimStart('\\'));
                    if (System.IO.File.Exists(rutaImagen))
                    {
                        System.IO.File.Delete(rutaImagen);
                    }
                }
                _contenedorTrabajo.Slider.Update(slider);
                _contenedorTrabajo.Save();
                return RedirectToAction(nameof(Index));
            }

            slider.UrlImagen = sliderDesdeDB.UrlImagen;
            return View(slider);
        }

        // POST: SlidersController/Delete/5
        [HttpDelete]//cuidado con el tipo que no es un submit o post
        public IActionResult Delete(int id)
        {
            var objFromDb = _contenedorTrabajo.Slider.Get(id);
            string rutaDirectorioPrincipal = _hostEnvironment.WebRootPath;

            if (objFromDb == null)
            {
                return Json(new { success = false, message = "Error borrando slider" });
            }

            var imagen =Path.Combine(rutaDirectorioPrincipal, objFromDb.UrlImagen.TrimStart('\\'));
            if (System.IO.File.Exists(imagen))
            {
                System.IO.File.Delete(imagen);
            }
            _contenedorTrabajo.Slider.Remove(objFromDb);
            _contenedorTrabajo.Save();
            return Json(new { success = true, message = "Slider borrado" });
        }

        #region Llamadas a la API

        [HttpGet]
        public IActionResult GetAll()
        {
            var datosPrevio = _contenedorTrabajo.Slider.GetAll();
            List<SliderVM> datos = (datosPrevio.Where(x => x.Estado == true).
                                    Select(x => new SliderVM { Estado = "Activo", Id = x.Id, Nombre = x.Nombre })).
                                    Union(datosPrevio.Where(x => x.Estado == false).
                                    Select(x => new SliderVM { Estado = "Inactivo", Id = x.Id, Nombre = x.Nombre })).
                                    ToList();
            
            return Json(new { data =datos  });
        }

        
        #endregion
    }
}
