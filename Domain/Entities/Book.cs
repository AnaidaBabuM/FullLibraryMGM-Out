using System;

namespace Fulllibraryapp.Domain.Entities
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime PublishedDate { get; set; }
        public string Category { get; set; }
    }
}