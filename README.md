# Exercício Aula 08 - ASP.NET Core MVC

Este repositório contém a resolução do exercício da Aula 08, focado na criação de páginas de perfil de aluno, passagem de dados via `ViewBag` e estruturação de rotas de navegação no ASP.NET MVC.

## Como os arquivos foram organizados:
- **Controllers/AlunoController.cs**: Contém as actions `Index()` (passando os dados do aluno) e `Detalhes(int id)`.
- **Controllers/HomeController.cs**: Atualizado com a action `Sobre()`.
- **Views/Aluno/Index.cshtml**: Exibe os dados do aluno usando `@ViewBag`.
- **Views/Aluno/Detalhes.cshtml**: Exibe os detalhes baseados no ID da rota.
- **Views/Home/Sobre.cshtml**: Página informativa sobre o projeto.
- **Views/Shared/_Layout.cshtml**: Menu superior atualizado com os links utilizando Tag Helpers.
