using BlogCore.Models;
using BlogCore.Utilidades;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BlogCore.AccesoDatos.Data.Inicializador
{
    public class InicializadorDB : IInicializadorDB
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public InicializadorDB(ApplicationDbContext db, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public void Inicializar()
        {
            try
            {
                if (_db.Database.GetPendingMigrations().Count()>0)
                {
                    _db.Database.Migrate();
                }
            }
            catch (Exception)
            {
 
            }

            if (_db.Roles.Any(ro => ro.Name == Constant.Admin)) return;
            _roleManager.CreateAsync(new IdentityRole(Constant.Admin)).GetAwaiter().GetResult();
            _roleManager.CreateAsync(new IdentityRole(Constant.Usuario)).GetAwaiter().GetResult();

            _userManager.CreateAsync(new ApplicationUser{
                UserName="ashuradayana@gmail.com",
                Email="ashuradayana@gmail.com",
                EmailConfirmed=true,
                Nombre="Ashura"
            }, "Admin@123").GetAwaiter().GetResult();

            ApplicationUser usuario = _db.ApplicationUser.Where(us => us.Email == "ashuradayana@gmail.com").FirstOrDefault();

            _userManager.AddToRoleAsync(usuario, Constant.Admin).GetAwaiter().GetResult();
        }
    }
}
