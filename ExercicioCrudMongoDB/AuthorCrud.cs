using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioCrudMongoDB
{
    public class AuthorCrud
    {
        public List<Author> Authors { get; set; } = new List<Author>();

        public async Task InsertAuthorAsync(IMongoCollection<Author> collection)
        {
            Console.Clear();
            Console.WriteLine("----- INSERIR AUTOR -----");
            Console.Write("Informe o nome do autor: ");
            var name = Console.ReadLine()!;
            Console.Write("Informe o país de origem do autor: ");
            var country = Console.ReadLine()!;

            var author = new Author(name, country);
            Authors.Add(author);

            await collection.InsertOneAsync(author);

            Console.WriteLine($"Autor '{name}' inserido com sucesso! Id: {author.Id}");
            Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
        }
        public async Task ListAuthorsAsync(IMongoCollection<Author> collection)
        {
            Console.WriteLine("----- LISTA DE AUTORES -----");

            var authors = await collection.Find(_ => true).ToListAsync();

            if (authors.Count > 0)
            {
                foreach (var author in authors)
                {
                    Console.WriteLine(author);
                    Console.WriteLine("-----------------------------");
                }
            }
            else
            {
                Console.WriteLine("Nenhum autor cadastrado.");
            }

            Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
        }
        public async Task UpdateAuthorAsync(IMongoCollection<Author> collection)
        {
            Console.Clear();
            Console.WriteLine("----- ATUALIZAR AUTOR -----");
            Console.Write("Informe o Id do autor que deseja alterar: ");
            var id = Console.ReadLine()!;

            var author = await collection.Find(a => a.Id == id).FirstOrDefaultAsync();

            if (author == null)
            {
                Console.WriteLine("Autor não encontrado!");
            }
            else
            {
                Console.WriteLine($"Autor encontrado: {author}");

                Console.Write("Informe o novo nome do autor: ");
                var name = Console.ReadLine()!;
                Console.Write("Informe o novo país de origem do autor: ");
                var country = Console.ReadLine()!;

                await collection.UpdateOneAsync(_ => _.Id == id, Builders<Author>.Update
                        .Set(_ => _.Name, name)
                        .Set(_ => _.Country, country)
                );

                Console.WriteLine($"Autor '{name}' alterado com sucesso! Id: {author.Id}");
            }
            Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
        }
        public async Task DeleteAuthorAsync(IMongoCollection<Author> collection)
        {
            Console.Clear();
            Console.WriteLine("----- REMOVER AUTOR -----");
            Console.Write("Informe o Id do autor que deseja deletar: ");
            var id = Console.ReadLine()!;

            var author = await collection.Find(a => a.Id == id).FirstOrDefaultAsync();

            if (author == null)
            {
                Console.WriteLine("Autor não encontrado!");
            }
            else
            {
                await collection.DeleteOneAsync(a => a.Id == id);
                Console.WriteLine($"Autor '{author.Name}' deletado com sucesso! Id: {author.Id}");
            }
            Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
        }
    }
}

