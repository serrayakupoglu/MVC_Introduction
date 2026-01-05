//Model View Controller
//Controller: istekleri ilk karþýlayan mekanizma
//View: Sayfalarýn ait olduðu alan. (html)
//Model: model classlarýn barýndýrýldýðý alan.


using Microsoft.EntityFrameworkCore;
using MVC_Introduction.Contexts;

var builder=WebApplication.CreateBuilder(args);

//services
builder.Services.AddMvc();
builder.Services.AddDbContext<MyContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("MyConnection")));

var app=builder.Build();

//    /contact => Ýletiþim Sayfasý
//    /about=> hakkýmýzda sayfasý


//Minimal Request
//app.MapGet("/contact", () =>"Ýletiþim");
//app.MapGet("/about", ()=>"Hakkýmýzda");

//Routing (Rota)
app.UseRouting();


app.UseEndpoints(endpoints =>
{
    //proje ayaða kaldýrýldýðýnda varsayýlan olarak Home adýnda bir controller ve bu controller içerisinde Index adýnda bir metot'a istek yönlendirilecek.

    endpoints.MapDefaultControllerRoute();
    //Home/Index/id

});

//pipeline
app.Run();