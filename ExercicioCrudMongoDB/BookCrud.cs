using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioCrudMongoDB
{
    public class BookCrud
    {
        public List<Book> Books { get; set; } = new List<Book>();

        public async Task InsertBookAsync(IMongoCollection<Book> booksCollection, IMongoCollection<Author> authorsCollection)
        {
            Console.Clear();
            Console.WriteLine("----- INSERIR LIVRO -----");

            Console.Write("Informe o título do livro: ");
            var title = Console.ReadLine()!;

            var authors = await authorsCollection.Find(_ => true).ToListAsync();
            if (authors.Count == 0)
            {
                Console.WriteLine("Nenhum autor cadastrado. Cadastre um autor primeiro.");
                Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Autores disponíveis:");
            foreach (var a in authors)
                Console.WriteLine($"{a.Id} - {a.Name}");

            Console.Write("Informe o Id do autor do livro: ");
            var authorId = Console.ReadLine()!;
            var authorExists = await authorsCollection.Find(a => a.Id == authorId).AnyAsync();
            if (!authorExists)
            {
                Console.WriteLine("Autor não encontrado!");
                return;
            }

            Console.Write("Informe o ano de publicação: ");
            var year = int.Parse(Console.ReadLine()!);

            var book = new Book(title, authorId, year);
            Books.Add(book);
            await booksCollection.InsertOneAsync(book);

            Console.WriteLine($"Livro '{title}' inserido com sucesso! Id: {book.Id}");
            Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
        }
        public async Task ListBooksAsync(IMongoCollection<Book> booksCollection, IMongoCollection<Author> authorsCollection)
        {
            var books = await booksCollection.Find(_ => true).ToListAsync();
            Console.WriteLine("----- LISTA DE LIVROS -----");

            if (books.Count > 0)
            {
                foreach (var book in books)
                {
                    var author = await authorsCollection.Find(a => a.Id == book.AuthorId).FirstOrDefaultAsync();
                    string authorName = author != null ? author.Name : "Autor não encontrado";
                    Console.WriteLine($"Id: {book.Id}\nTítulo: {book.Title}\nAutor: {authorName}\nAno: {book.Year}");
                    Console.WriteLine("-----------------------------");
                }
            }
            else
            {
                Console.WriteLine("Nenhum livro cadastrado");
            }

            Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
        }
        public async Task UpdateBookAsync(IMongoCollection<Book> booksCollection, IMongoCollection<Author> authorsCollection)
        {
            Console.Clear();
            Console.WriteLine("----- ATUALIZAR LIVRO -----");
            Console.Write("Informe o Id do livro que deseja alterar: ");
            var id = Console.ReadLine()!;

            var book = await booksCollection.Find(b => b.Id == id).FirstOrDefaultAsync();
            if (book == null)
            {
                Console.WriteLine("Livro não encontrado!");
            }
            else
            {
                Console.WriteLine($"Livro encontrado: {book.Title}");

                Console.Write("Informe o novo título do livro: ");
                var title = Console.ReadLine()!;

                var authors = await authorsCollection.Find(_ => true).ToListAsync();
                Console.WriteLine("Autores disponíveis:");
                foreach (var a in authors)
                    Console.WriteLine($"{a.Id} - {a.Name}");

                Console.Write("Informe o Id do novo autor do livro: ");
                var authorId = Console.ReadLine()!;
                var authorExists = await authorsCollection.Find(a => a.Id == authorId).AnyAsync();
                if (!authorExists)
                {
                    Console.WriteLine("Autor não encontrado!");
                    Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                    return;
                }

                Console.Write("Informe o novo ano de publicação: ");
                var year = int.Parse(Console.ReadLine()!);

                await booksCollection.UpdateOneAsync(b => b.Id == id, Builders<Book>.Update
                        .Set(b => b.Title, title)
                        .Set(b => b.AuthorId, authorId)
                        .Set(b => b.Year, year)
                );

                Console.WriteLine($"Livro '{title}' alterado com sucesso! Id: {book.Id}");
            }
            Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
        }
        public async Task DeleteBookAsync(IMongoCollection<Book> booksCollection)
        {
            Console.Clear();
            Console.WriteLine("----- REMOVER LIVRO -----");
            Console.Write("Informe o Id do livro que deseja deletar: ");
            var id = Console.ReadLine()!;

            var book = await booksCollection.Find(b => b.Id == id).FirstOrDefaultAsync();
            if (book == null)
            {
                Console.WriteLine("Livro não encontrado!");
            }
            else
            {
                await booksCollection.DeleteOneAsync(b => b.Id == id);
                Console.WriteLine($"Livro '{book.Title}' deletado com sucesso! Id: {book.Id}");
            }
            Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
        }
    }
}
