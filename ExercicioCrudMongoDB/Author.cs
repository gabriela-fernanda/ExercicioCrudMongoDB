using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioCrudMongoDB
{
    public class Author
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }

        public Author(string name, string country)
        {
            Name = name;
            Country = country;
        }

        public Author() { }
        public override string ToString()
        {
            return $"ID Autor = {Id}\nNome = {Name}\nPaís = {Country}";
        }
    }
}
