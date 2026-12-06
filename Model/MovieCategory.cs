using Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class MovieCategory
    {
        public int MovieId { get; set; }
        public Category Category { get; set; }
        public Movie Movie { get; set; } = null!;
    }
}
