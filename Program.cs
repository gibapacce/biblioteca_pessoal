using System;

namespace BibliotecaPessoal
{
    class Livro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Categoria { get; set; }
        public int AnoPublicacao { get; set; }
        public int NumeroPaginas { get; set; }
        public bool EstaDisponivel { get; set; }

        public Livro()
        {
            EstaDisponivel = true; // Por padrão, o livro está disponível
        }

        public void ExibirDetalhes()
        {
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Categoria: {Categoria}");
            Console.WriteLine($"Ano de Publicação: {AnoPublicacao}");
            Console.WriteLine($"Número de Páginas: {NumeroPaginas}");
            Console.WriteLine($"Disponível: {(EstaDisponivel ? "Sim" : "Não")}");
            Console.WriteLine(new string('-', 30));
        }
    }

    class Autor
    {
        public string Nome { get; set; }
        public string Nacionalidade { get; set; }
        public DateTime DataNascimento { get; set; }
    }

    class Categoria
    {
        public string Nome { get; set; }
        public string Descricao { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("**************Sistema de Biblioteca Pessoal**************\n");

            var livro1 = new Livro
            {
                Titulo = "Dom Casmurro",
                Autor = "Machado de Assis",
                Categoria = "Romance",
                AnoPublicacao = 1899,
                NumeroPaginas = 256
            };

            var livro2 = new Livro
            {
                Titulo = "O Guarani",
                Autor = "José de Alencar",
                Categoria = "Romance",
                AnoPublicacao = 1857,
                NumeroPaginas = 320
            };

            var livro3 = new Livro
            {
                Titulo = "Memórias Póstumas de Brás Cubas",
                Autor = "Machado de Assis",
                Categoria = "Romance",
                AnoPublicacao = 1881,
                NumeroPaginas = 200
            };

            var livros = new Livro[] { livro1, livro2, livro3 };

            Console.WriteLine("Lista de Livros Disponíveis:\n");

            foreach (var livro in livros)
            {
                livro.ExibirDetalhes();
            }

            Console.WriteLine("Digite o título do livro que deseja buscar:");
            Console.ReadKey();
        }
    }
}
