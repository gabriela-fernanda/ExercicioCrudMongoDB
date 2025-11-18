using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioCrudMongoDB
{
    public class Book
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Title { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string AuthorId { get; set; }
        public int Year { get; set; }

        public Book(string title, string authorId, int year)
        {
            Title = title;
            AuthorId = authorId;
            Year = year;
        }

        public Book() { }

        public override string ToString()
        {
            return $"ID Livro = {Id}\nTitulo = {Title}\nID Autor = {AuthorId}\nAno = {Year}";
        }
    }
}
