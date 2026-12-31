# API de Produtos | CRUD com ASP.NET Core

Projeto de estudo em C# para gerenciar um catálogo de produtos. A API usa Entity Framework Core com SQLite para persistência, JWT para autenticação e Swagger UI para testar as rotas.

## Como executar

Instale o SDK do .NET 11. Na pasta que contém `ProdutosApi.csproj`, execute o comando abaixo para restaurar os pacotes e iniciar a API com o perfil de desenvolvimento.

```sh
dotnet run
```

Abra o [Swagger UI](http://localhost:5187/swagger). A aplicação cria o arquivo local `produtos.db` e aplica as migrações automaticamente.

## Primeiro acesso

Na primeira execução em `Development`, se não houver administrador nem uma senha definida em `ADMIN_SENHA`, o terminal exibe uma senha aleatória uma única vez. Guarde-a e não compartilhe a saída do terminal.

Para escolher sua própria senha (12 a 128 caracteres), execute `.\Iniciar.ps1` no PowerShell **antes da primeira inicialização**, no lugar de `dotnet run`. Fora de `Development`, defina `ADMIN_SENHA` para criar o administrador. O Swagger só fica disponível em desenvolvimento.

Nas próximas vezes use `dotnet run`. O login é admin. A senha fica armazenada como hash no SQLite. Alterar ADMIN_SENHA depois da criação não redefine a senha.

## Rotas e permissões

| Método | Rota | Acesso | Resultado |
| --- | --- | --- | --- |
| POST | `/api/auth/cadastro` | Público | 201 · Cria um leitor |
| POST | `/api/auth/login` | Público | 200 · Emite um token |
| GET | `/api/produtos` | Admin e Leitor | 200 · Lista os produtos |
| GET | `/api/produtos/{id}` | Admin e Leitor | 200 · Consulta um produto |
| POST | `/api/produtos` | Admin | 201 · Cria um produto |
| PUT | `/api/produtos/{id}` | Admin | 200 · Atualiza um produto |
| DELETE | `/api/produtos/{id}` | Admin | 204 · Exclui um produto |

## Testar pelo Swagger

1. Abra http://localhost:5187/swagger e expanda POST /api/auth/login. Clique em Try it out e envie o JSON abaixo com a senha escolhida.
   ```json
   {"login":"admin","senha":"substitua pela senha escolhida"}
   ```
2. Copie o valor de token sem aspas e cole em Authorize, sem o prefixo Bearer.
3. Em POST /api/produtos, envie um produto e anote o id retornado.
   ```json
   {"nome":"Caneta azul","preco":3.50,"estoque":20}
   ```
4. Use GET /api/produtos para listar e GET /api/produtos/{id} para consultar. PUT /api/produtos/{id} recebe o corpo completo atualizado. DELETE /api/produtos/{id} exclui o registro.
5. POST /api/auth/cadastro recebe login e senha e cria somente leitores. Use de 3 a 40 letras ASCII, números, pontos, hifens ou sublinhados para o login. Faça login novamente com a nova conta para testar leitura e bloqueio de alterações.

## Validações e erros

O nome precisa ter de 2 a 100 caracteres. Nomes repetidos ignorando maiúsculas e espaços externos geram 409. O preço deve estar entre 0,01 e 999999999,99 com até duas casas decimais. O estoque deve ser inteiro e não negativo. Dados inválidos retornam 400, token ausente ou inválido retorna 401, acesso insuficiente retorna 403 e produto inexistente retorna 404.

## Ambiente local

O perfil de desenvolvimento usa HTTP em localhost. Cada JWT vale por uma hora ou até o servidor reiniciar, pois a chave é gerada em memória. Para implantação, configure HTTPS e uma chave persistente em um gerenciador de segredos.

## Guia de estudo por seção do curso de ASP.NET Core do Macoratti

| Seção | Onde acompanhar |
| --- | --- |
| 4 | Controllers/ApiControllers.cs contém as rotas e os verbos HTTP. |
| 5 | Services/IProdutosService.cs define o contrato. Program.cs registra ProdutoService por requisição. |
| 6 | Data/Banco.cs configura as entidades. Migrations contém a criação das tabelas e dos índices únicos. |
| 7 | Services/ProdutoService.cs executa consultas e gravações com EF Core. |
| 8 | DadosProduto valida os campos. O serviço normaliza nomes e o índice único impede duplicatas. |
| 9 | AuthService valida a senha e emite o JWT. Authorize controla os perfis. Swagger/OperacoesSwagger.cs documenta as permissões. |

A inicialização aplica migrações pendentes automaticamente com MigrateAsync. Para estudar pelo terminal, use `dotnet tool restore` e `dotnet ef migrations list`. Após mudar o modelo, use `dotnet ef migrations add NomeDaAlteracao` e `dotnet ef database update`. A migração Inicial já está incluída.
