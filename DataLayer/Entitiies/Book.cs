using DataAccessLayer.Entitiies.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Entitiies{
    public class Book{
        public Guid BookId { get; private set; }
        public string ISBN { get; set; }// not an id, and don't let the user( business has a control on the data inputed in the database, may put duplicate, wrong isbn then this is not a a unique correct represent of the id
        public string Title { get; set; }
        public string Author { get; set; }
        //public bool IsAvailable { get; set; }// bool was enough
        public int AvailableCopies { get; set; } // available copies of the book, if 0 then not available so we don't need the bool isavailable
        private Book()
        {
            ISBN = null!;
            Title = null!;
            Author = null!;
        }

        public Book(string isbn, string title, string author){
            BookId = Guid.NewGuid();
            ISBN = isbn;
            Title = title;
            Author = author;
            //IsAvailable = true; // Available
        }
    }
}
