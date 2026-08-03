//================================= Mostafa Salah ==============================
//================================     Lab ID = 26      ==============================

/*
 Lab ID = 26

26 mod 4 = 2
MAX_YEAR = 2 + 1 = 3

26 mod 3 = 2
MIN_GPA = 2.5 + (2 × 0.5) = 3.5

26 mod 3 = 2
INTAKE_CODE = itiC
*/

// LAB 16 — Lab ID: 26 | MAX_YEAR = 3 | MIN_GPA = 3.5 | INTAKE_CODE = itiC
//
// The default route is placed at the bottom because it is the most general route.
// It should be matched only after the more specific routes have been checked.

using Microsoft.EntityFrameworkCore;
using iti_lab16.Models;
using iti_lab16.Constraints;

namespace iti_lab16
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddRouting(options =>
            {
                options.ConstraintMap.Add("honourband", typeof(HonourBandConstraint));
                options.ConstraintMap.Add("intakecode", typeof(IntakeCodeConstraint));
            });

            builder.Services.AddDbContext<StudentPortalContext>(options =>
            {
                options.UseSqlServer("Data Source=.;Initial Catalog=ITI_StudentPortalDB_EF;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            });

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.Use(async (context, next) =>
            {
                Console.WriteLine($"[START] Request path : {context.Request.Path}");
                await next.Invoke();
                Console.WriteLine($"[END] Request path : {context.Request.Path}");
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "studentsList",
                pattern: "students",
                defaults: new { controller = "Students", action = "Index" });

            // Part C
            // MAX_YEAR is accepted because the range constraint is inclusive.
            app.MapControllerRoute(
                name: "topStudents",
                pattern: "students/top/{count:int:range(1,2)}",
                defaults: new { controller = "Students", action = "Top" });

            app.MapControllerRoute(
                name: "studentDetails",
                pattern: "students/{id:int}",
                defaults: new { controller = "Students", action = "Details" });

            app.MapControllerRoute(
                name: "studentsByYear",
                pattern: "students/year/{year:int:range(1,3)}",
                defaults: new { controller = "Students", action = "ByYear" });

            app.MapControllerRoute(
                name: "studentHonours",
                pattern: "students/honours/{band:honourband}",
                defaults: new { controller = "Students", action = "Honours" });

            app.MapControllerRoute(
                name: "roster",
                pattern: "roster",
                defaults: new { controller = "Students", action = "Index" });

            app.MapControllerRoute(
                name: "studentsIntake",
                pattern: "students/intake/{code:intakecode}",
                defaults: new
                {
                    controller = "Students",
                    action = "Intake"
                });

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
