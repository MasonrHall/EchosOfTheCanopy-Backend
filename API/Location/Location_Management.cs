using Microsoft.EntityFrameworkCore;
using System.Linq;
using API_Management;
using DB_Management;
using System.Security.Principal;

namespace Location_Management{
    public class Location{
        public required string Id { get; set; }
        public string? sku { get; set; }
        public int? count { get; set; }
    }
   
    public static class Location_API{
        public static void Initialize(AppDbContext db){
            if (!db.Locations.Any()){
                db.Locations.AddRange(
                    new Location{ Id = "loc1", sku = "item1", count = 10 },
                    new Location{ Id = "loc2", sku = "item2", count = 5 },
                    new Location{ Id = "loc3", sku = "item3", count = 20 }
                );
                db.SaveChanges();
            }
        }

        [MapEndPoint("/Location", "GET", RequiresAuth = false)]
        public static object Root(){
            return new { message = "Hello World!" };
        }

        [MapEndPoint("/get/location", "GET", RequiresAuth = true)]
        public static object Location_Out(AppDbContext db){
            return db.Locations.ToList();
        } 

        [MapEndPoint("/secure/location", "GET", RequiresAuth = true)]
        public static object SecureData(string? test = default){
            return new{ 
                Data = Do_Something(),
                TestParameter = test 
            };
        }

        public static object Do_Something(){
            return new { message = "This is secure data!" };
        }

    }
}


