using System;
using System.Collections.Generic;
using System.Text;

namespace Korepetycje.Model
{
    public class TutoringSession : Activity
    {
        public enum PlaceOfLesson   //At who's house is the lesson to take place at
        {
            Tutor,
            Student
        }
    public decimal Price { get; set; }
    }
}
