using ExercicioCrudMongoDB;
using MongoDB.Driver;

var connectionString = Environment.GetEnvironmentVariable("MONGO_URI");

if (string.IsNullOrEmpty(connectionString))
{
    Console.WriteLine("Erro: variável de ambiente MONGO_URI não encontrada!");
    return;
}

var client = new MongoClient(connectionString);
var database = client.GetDatabase("LibraryDb");

var authorsCollection = database.GetCollection<Author>("Authors");
var booksCollection = database.GetCollection<Book>("Books");

Console.WriteLine("Conexão com MongoDB feita com sucesso");

var authorCrud = new AuthorCrud();
var booksCrud = new BookCrud();

await MainAsync();

async Task MainAsync()
{
    int mainOption;
    do
    {
        Console.Clear();
        Console.WriteLine("===== MENU PRINCIPAL =====");
        Console.WriteLine("1 - Gerenciar Autores");
        Console.WriteLine("2 - Gerenciar Livros");
        Console.WriteLine("0 - Sair");
        Console.Write("Escolha uma opção: ");

        if (!int.TryParse(Console.ReadLine(), out mainOption))
        {
            Console.WriteLine("Opção inválida! Pressione qualquer tecla para continuar...");
            Console.ReadKey();
            continue;
        }

        switch (mainOption)
        {
            case 1:
                await ShowAuthorMenu();
                break;
            case 2:
                await ShowBookMenu();
                break;
            case 0:
                Console.WriteLine("Tchau tchau!");
                break;
            default:
                Console.WriteLine("Opção inválida! Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                break;
        }

    } while (mainOption != 0);
}

async Task ShowAuthorMenu()
{
    int option;
    do
    {
        Console.Clear();
        Console.WriteLine("===== MENU AUTORES =====");
        Console.WriteLine("1 - Inserir Autor");
        Console.WriteLine("2 - Listar Autores");
        Console.WriteLine("3 - Atualizar Autor");
        Console.WriteLine("4 - Deletar Autor");
        Console.WriteLine("0 - Voltar");
        Console.Write("Escolha uma opção: ");

        if (!int.TryParse(Console.ReadLine(), out option))
        {
            Console.WriteLine("Opção inválida! Pressione qualquer tecla...");
            Console.ReadKey();
            continue;
        }

        switch (option)
        {
            case 1:
                await authorCrud.InsertAuthorAsync(authorsCollection);
                break;
            case 2:
                await authorCrud.ListAuthorsAsync(authorsCollection);
                break;
            case 3:
                await authorCrud.UpdateAuthorAsync(authorsCollection);
                break;
            case 4:
                await authorCrud.DeleteAuthorAsync(authorsCollection);
                break;
            case 0:
                break;
            default:
                Console.WriteLine("Opção inválida! Pressione qualquer tecla...");
                Console.ReadKey();
                break;
        }

    } while (option != 0);
}

async Task ShowBookMenu()
{
    int option;
    do
    {
        Console.Clear();
        Console.WriteLine("===== MENU LIVROS =====");
        Console.WriteLine("1 - Inserir Livro");
        Console.WriteLine("2 - Listar Livros");
        Console.WriteLine("3 - Atualizar Livro");
        Console.WriteLine("4 - Deletar Livro");
        Console.WriteLine("0 - Voltar");
        Console.Write("Escolha uma opção: ");

        if (!int.TryParse(Console.ReadLine(), out option))
        {
            Console.WriteLine("Opção inválida! Pressione qualquer tecla...");
            Console.ReadKey();
            continue;
        }

        switch (option)
        {
            case 1:
                await booksCrud.InsertBookAsync(booksCollection, authorsCollection);
                break;
            case 2:
                await booksCrud.ListBooksAsync(booksCollection, authorsCollection);
                break;
            case 3:
                await booksCrud.UpdateBookAsync(booksCollection, authorsCollection);
                break;
            case 4:
                await booksCrud.DeleteBookAsync(booksCollection);
                break;
            case 0:
                break;
            default:
                Console.WriteLine("Opção inválida! Pressione qualquer tecla...");
                Console.ReadKey();
                break;
        }
    } while (option != 0);
}