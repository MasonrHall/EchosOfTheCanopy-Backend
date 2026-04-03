using System;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using System.Threading.Tasks;

using DB_Management;
using Auth_Management;

namespace API_Management{

    [AttributeUsage(AttributeTargets.Method)]
    public class MapEndPointAttribute : Attribute{
        public string Path { get; }
        public string Method { get; }
        public string[] Parameters { get; }

        // Future-proofing
        public bool RequiresAuth { get; set; } = false;
        public string? Policy { get; set; }

        public MapEndPointAttribute(string path, string method = "GET", params string[] parameters){
            Path = path;
            Method = method.ToUpper();
            Parameters = parameters;
        }
    }

    public static class EndPointMapper{
        private static bool _initialized = false;
        private static List<(MethodInfo method, MapEndPointAttribute attr)> _cache = new();

        public static void MapAll(WebApplication app){
            if (!_initialized){
                BuildCache();
                _initialized = true;
            }

            foreach (var (method, attr) in _cache){
                MapMethod(app, method, attr);
            }
        }

        //this can have 2 methods use the same path TBD: FIX
        private static void BuildCache(){
            _cache = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(a => {
                    try { return a.GetTypes();}
                    catch { return Array.Empty<Type>(); } 
                })
                .SelectMany(t => t.GetMethods(BindingFlags.Static |
                                             BindingFlags.Public |
                                             BindingFlags.NonPublic))
                .Select(m => (
                    method: m,
                    attr: m.GetCustomAttributes(typeof(MapEndPointAttribute), false)
                           .FirstOrDefault() as MapEndPointAttribute
                ))
                .Where(x => x.attr != null)
                .Select(x => (x.method, x.attr!))
                .ToList();
        }

        private static void MapMethod(WebApplication app, MethodInfo method, MapEndPointAttribute attr){
            switch (attr.Method){
                case "GET":
                    app.MapGet(attr.Path, async (HttpContext context) =>{
                        var db = context.RequestServices.GetRequiredService<AppDbContext>();
                        
                        if (!await Auth_Manager.Handle_Auth(context, attr)) return;

                        var parameters = await ResolveParameters(method, context);
                        var result = method.Invoke(null, parameters);

                        await context.Response.WriteAsJsonAsync(result);
                    });
                    break;

                case "POST":
                    app.MapPost(attr.Path, async (HttpContext context) =>{
                        if (!await Auth_Manager.Handle_Auth(context, attr)) return;

                        var parameters = await ResolveParameters(method, context);
                        var result = method.Invoke(null, parameters);

                        await context.Response.WriteAsJsonAsync(result);
                    });
                    break;
                // Expandable for PUT, DELETE, etc.
            }
        }

        private static async Task<object?[]> ResolveParameters(MethodInfo method, HttpContext context){
            var parameters = method.GetParameters();
            var results = new object?[parameters.Length];

            object? bodyObject = null;

            if (context.Request.Method == "POST" || context.Request.Method == "PUT"){
                bodyObject = await context.Request.ReadFromJsonAsync<object>();
            }

            for (int i = 0; i < parameters.Length; i++){
                var p = parameters[i];

                var service = context.RequestServices.GetService(p.ParameterType);
                if (service != null){
                    results[i] = service;
                    continue;
                }

                // Query binding
                if (p.Name != null && context.Request.Query.TryGetValue(p.Name, out StringValues value)){
                    results[i] = Convert.ChangeType(value.ToString(), p.ParameterType);
                    continue;
                }

                // Body binding
                if (bodyObject != null){
                    results[i] = bodyObject;
                    continue;
                }

                results[i] = p.HasDefaultValue ? p.DefaultValue : null;
            }

            return results;
        }
    }
}


