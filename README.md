Um exercício em criação de API, com autenticação via JSON Web Token (C# Asp.Net Web API), sendo testes realizados pelo Swagger.

O projeto simula um sistema de registro de funcionários de uma empresa, onde apenas usuários cujo cargo seja "Administração" têm permissão para gerenciar os cadastros.



Outros detalhes:

    .Banco de dados SQL

    .Criação e contato com o banco de dados feitos com Entity Framework Core

    .Mapeamento do banco de dados feito com a interface IEntityTypeConfiguration

    .Armazenamento da senha feitas com Salt e Hash (SHA-256)
  
    .Algoritmo de assinatura usado em JSON Web Token: HMAC-SHA256



Atualização (commit "refactor: general codebase cleanup and reorganization"): Foram aplicadas uma série de aperfeiçoamentos:

    .A string de conexão é relativa, não mais sendo um caminho literal

    .Redução da quantidade de código

    .Uso de classes Helper e de métodos de extensão

    .Uso de apenas uma classe de resposta (Response) genérica para todos os serviços

    .Adição de sistema de criação de logs para armazenar mensagens de erros

