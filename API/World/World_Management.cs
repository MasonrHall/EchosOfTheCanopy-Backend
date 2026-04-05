using Microsoft.EntityFrameworkCore;
using System.Linq;
using API_Management;
using DB_Management;
using System.Security.Principal;
using System.Text.Json;

namespace World_Management{
    public enum Tile_Type{
        Grass = 0,
        Water,
        Count
    }
 
    public class Tile{
        public required string Id { get; set; }
        public required int x { get; set; }
        public required int y { get; set; }
        public required string claimee { get; set; }

        public required Tile_Type Type { get; set; }
    }

    public static class Tile_Manager{
        public static Dictionary<string, Tile> _tiles = new();

        public static void Init(){
            // Generate a 10x10 grid of grass tiles
            for (int x = 0; x < 10; x++){
                for (int y = 0; y < 10; y++){
                    var tile = new Tile{
                        Id = $"tile_{x}_{y}",
                        x = x,
                        y = y,
                        Type = Tile_Type.Grass,
                        claimee = string.Empty
                    };
                    _tiles[tile.Id] = tile;
                }
            }
        }


        [MapEndPoint("Get/Tile_Management/Tiles", "GET", RequiresAuth = true)]
        public static object Out_Tiles(){
            return _tiles.Values;
        }
    }
   
    public static class World_Manager{     
        
    /*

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
    */
    }




    
    public static class World_API{
        [MapEndPoint("/World_Management", "GET", RequiresAuth = true)]
        public static object Root(){
            var json = File.ReadAllText("API/World/World_Management.json");
            return JsonSerializer.Deserialize<object>(json) ?? new { error = "Failed to load world data" };
        }
    }


/*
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
*/
}



