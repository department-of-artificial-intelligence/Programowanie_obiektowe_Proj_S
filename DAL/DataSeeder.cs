using System;
using System.Collections.Generic;
using System.Text;
using DAL;
using Model;
namespace DAL
{
    public class DataSeeder
    {
        public void Seed(AppDbContext context)
        {
            context.Movies.Add(new Movie
            {
                Id = 1,
                Title = "Intelstellar",
                YearOfRelease = 2014,
                Categories = { Model.Enums.Category.SciFi },
                Producent = "Emma Thomas"
            });
            context.Movies.Add(new Movie
                { 
                    Id = 2,
                    Title = "Inception",
                    YearOfRelease = 2010,
                    Categories = {Model.Enums.Category.Action},

                    
            
                }
                )
        } 
    }
}
