INSERT INTO authors (name, biography, created_at)
VALUES
    ('Robert C. Martin', 'Engenheiro de software conhecido por livros sobre codigo limpo e arquitetura de software.', NOW()),
    ('Andrew Hunt e David Thomas', 'Autores de The Pragmatic Programmer, obra classica sobre boas praticas de desenvolvimento.', NOW()),
    ('Martin Fowler', 'Autor e consultor conhecido por obras sobre refatoracao, arquitetura e design de software.', NOW()),
    ('Eric Evans', 'Autor de Domain-Driven Design e referencia em modelagem de software orientada ao dominio.', NOW()),
    ('Jon Skeet', 'Desenvolvedor conhecido pela obra C# in Depth e por sua atuacao na comunidade .NET.', NOW()),
    ('Erich Gamma, Richard Helm, Ralph Johnson e John Vlissides', 'Autores do livro Design Patterns, conhecido como Gang of Four.', NOW()),
    ('Steve McConnell', 'Autor de Code Complete e referencia em construcao profissional de software.', NOW()),
    ('George Orwell', 'Escritor britanico conhecido por obras classicas como Nineteen Eighty-Four e Animal Farm.', NOW()),
    ('J.R.R. Tolkien', 'Autor britanico de fantasia, criador de The Hobbit e The Lord of the Rings.', NOW()),
    ('J.K. Rowling', 'Autora britanica conhecida pela serie Harry Potter.', NOW()),
    ('Yuval Noah Harari', 'Historiador e autor de obras de divulgacao historica e cientifica.', NOW()),
    ('James Clear', 'Autor conhecido pelo livro Atomic Habits.', NOW()),
    ('Daniel Kahneman', 'Psicologo e economista, vencedor do Nobel de Economia.', NOW()),
    ('Eric Ries', 'Autor e empreendedor conhecido pelo metodo Lean Startup.', NOW()),
    ('Paulo Coelho', 'Escritor brasileiro conhecido internacionalmente por The Alchemist.', NOW()),
    ('Gabriel Garcia Marquez', 'Escritor colombiano, vencedor do Nobel de Literatura.', NOW()),
    ('Antoine de Saint-Exupery', 'Escritor e aviador frances, autor de The Little Prince.', NOW())
ON CONFLICT (name) DO NOTHING;

INSERT INTO categories (name, description, created_at)
VALUES
    ('Tecnologia', 'Livros sobre programacao, arquitetura, engenharia de software e tecnologia.', NOW()),
    ('Literatura Classica', 'Obras classicas da literatura mundial.', NOW()),
    ('Fantasia', 'Livros de fantasia, aventura e mundos imaginarios.', NOW()),
    ('Historia', 'Livros de historia, sociedade e divulgacao cientifica.', NOW()),
    ('Desenvolvimento Pessoal', 'Livros sobre habitos, tomada de decisao e melhoria pessoal.', NOW()),
    ('Negocios', 'Livros sobre empreendedorismo, gestao e modelos de negocio.', NOW())
ON CONFLICT (name) DO NOTHING;

WITH seed_books (title, isbn, description, price, stock_quantity, author_name, category_name) AS (
    VALUES
        ('Clean Code', '9780132350884', 'Livro sobre escrita de codigo limpo, legivel e sustentavel.', 169.90, 12, 'Robert C. Martin', 'Tecnologia'),
        ('The Pragmatic Programmer', '9780201616224', 'Obra classica sobre postura profissional e boas praticas para desenvolvimento de software.', 189.90, 10, 'Andrew Hunt e David Thomas', 'Tecnologia'),
        ('Refactoring', '9780134757599', 'Livro sobre melhoria de codigo existente sem alterar seu comportamento externo.', 219.90, 8, 'Martin Fowler', 'Tecnologia'),
        ('Domain-Driven Design', '9780321125217', 'Referencia sobre modelagem de software baseada no dominio do negocio.', 239.90, 6, 'Eric Evans', 'Tecnologia'),
        ('C# in Depth', '9781617294532', 'Livro aprofundado sobre a linguagem C# e seus recursos modernos.', 199.90, 9, 'Jon Skeet', 'Tecnologia'),
        ('Design Patterns', '9780201633610', 'Livro classico sobre padroes de projeto orientados a objetos.', 199.90, 7, 'Erich Gamma, Richard Helm, Ralph Johnson e John Vlissides', 'Tecnologia'),
        ('Code Complete', '9780735619678', 'Guia pratico sobre construcao de software com qualidade.', 229.90, 5, 'Steve McConnell', 'Tecnologia'),
        ('Nineteen Eighty-Four', '9780451524935', 'Romance distopico sobre poder, vigilancia e controle social.', 39.90, 15, 'George Orwell', 'Literatura Classica'),
        ('Animal Farm', '9780451526342', 'Fabula politica sobre poder e corrupcao.', 34.90, 18, 'George Orwell', 'Literatura Classica'),
        ('The Hobbit', '9780547928227', 'Aventura de fantasia no universo da Terra-media.', 59.90, 14, 'J.R.R. Tolkien', 'Fantasia'),
        ('Harry Potter and the Philosopher''s Stone', '9780747532743', 'Primeiro livro da serie Harry Potter.', 64.90, 16, 'J.K. Rowling', 'Fantasia'),
        ('Sapiens: A Brief History of Humankind', '9780062316097', 'Obra de divulgacao sobre a historia da humanidade.', 74.90, 11, 'Yuval Noah Harari', 'Historia'),
        ('Atomic Habits', '9780735211292', 'Livro sobre criacao de bons habitos e melhoria continua.', 54.90, 20, 'James Clear', 'Desenvolvimento Pessoal'),
        ('Thinking, Fast and Slow', '9780374533557', 'Livro sobre vieses cognitivos e tomada de decisao.', 69.90, 10, 'Daniel Kahneman', 'Desenvolvimento Pessoal'),
        ('The Lean Startup', '9780307887894', 'Livro sobre validacao de ideias e criacao de negocios enxutos.', 59.90, 13, 'Eric Ries', 'Negocios'),
        ('The Alchemist', '9780061122415', 'Romance de Paulo Coelho sobre jornada, sonho e autoconhecimento.', 44.90, 17, 'Paulo Coelho', 'Literatura Classica'),
        ('One Hundred Years of Solitude', '9780060883287', 'Romance classico do realismo magico latino-americano.', 64.90, 8, 'Gabriel Garcia Marquez', 'Literatura Classica'),
        ('The Little Prince', '9780156012195', 'Classico literario sobre infancia, afeto e imaginacao.', 29.90, 22, 'Antoine de Saint-Exupery', 'Literatura Classica')
)
INSERT INTO books (
    title,
    isbn,
    description,
    price,
    stock_quantity,
    author_id,
    category_id,
    created_at
)
SELECT
    seed_books.title,
    seed_books.isbn,
    seed_books.description,
    seed_books.price,
    seed_books.stock_quantity,
    authors.id,
    categories.id,
    NOW()
FROM seed_books
INNER JOIN authors ON authors.name = seed_books.author_name
INNER JOIN categories ON categories.name = seed_books.category_name
ON CONFLICT (isbn) DO UPDATE SET
    title = EXCLUDED.title,
    description = EXCLUDED.description,
    price = EXCLUDED.price,
    stock_quantity = GREATEST(books.stock_quantity, EXCLUDED.stock_quantity),
    author_id = EXCLUDED.author_id,
    category_id = EXCLUDED.category_id,
    updated_at = NOW();
