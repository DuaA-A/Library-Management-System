using LibraryManagment.Entitiies.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagment.Entitiies{
    public class Book{
        public string ISBN { get; private set; }// not an id, and don't let the user( business has a control on the data inputed in the database, may put duplicate, wrong isbn then this is not a a unique correct represent of the id
        public string Title { get; set; }
        public string Author { get; set; }
        public BookStatus Status { get; set; }// bool is enough

        public Book(string isbn, string title, string author){
            ISBN = isbn;
            Title = title;
            Author = author;
            Status = BookStatus.Available;
        }
    }
}
