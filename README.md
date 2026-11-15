# RetroGames

Estrutura inicial em .NET 10 conforme as seções 2, 3.1 e 3.2 da especificação.

| Projeto | Tipo | Referências diretas |
| --- | --- | --- |
| RetroGames.Model | Biblioteca de classes | Nenhuma |
| RetroGames.Repository | Biblioteca de classes | Model |
| RetroGames.Services | Biblioteca de classes | Model, Repository, WebApi.ApiModels |
| RetroGames.WebApi.ApiModels | Biblioteca de classes | Nenhuma |
| RetroGames.WebApi | API com controllers | Model, Repository, Services, WebApi.ApiModels |
| RetroGames.WebApi.UnitTests | xUnit v3 | WebApi, Services |
| retrogames.web | React 19, Vite 8 e JavaScript | API via HTTP |

O fluxo da aplicação será Controller → Service → Repository → banco. As referências de projetos seguem a tabela da seção 3.2; controllers não devem acessar repositórios diretamente.

Com o .NET SDK 10 instalado, execute nesta pasta:

```bash
dotnet restore RetroGames.sln
dotnet build RetroGames.sln
dotnet test RetroGames.sln
dotnet run --project RetroGames.WebApi
```

A API usa `http://localhost:5080`. Em desenvolvimento, o Swagger fica em `/swagger` e o documento OpenAPI em `/openapi/v1.json`.

Antes de iniciar, forneça `ConnectionStrings:Default` pela configuração do ASP.NET (por exemplo, a variável de ambiente `ConnectionStrings__Default`). A API recusa a inicialização se esse valor estiver ausente. O `.env` local continua ignorado pelo Git, mas seu carregamento automático ainda não foi ligado, pois a escolha entre `.env` e `user-secrets` está pendente.

As consultas disponíveis são `GET /api/Plataforma` e `GET /api/Plataforma/{id}`. Ambas devolvem `responseCode: 0`, `errorMessage: null` e o ApiModel em `data`. O `GlobalExceptionHandler`, registrado no início do pipeline, converte os erros de negócio usando o catálogo do PDF: um id de plataforma inexistente retorna HTTP 404, `responseCode: 7` e a mensagem "Plataforma não encontrada.". Falhas inesperadas retornam HTTP 500, `responseCode: 1` e uma mensagem genérica; a exceção completa fica no log da API. Os envelopes de erro não incluem `data`.

As bibliotecas e o projeto de testes começam vazios. Entidades, regras e testes serão acrescentados nas etapas seguintes.

## Banco de dados

Os scripts para MySQL 8 ficam em `database/`. Execute `000_criar_banco.sql`, `001_criar_tabelas.sql` e `002_conferir_estrutura.sql`, nessa ordem, para criar o banco `retrogames`, criar as sete tabelas e conferir a estrutura. Veja as instruções de conexão e execução em [database/README.md](database/README.md).

Logo depois, execute `003_inserir_dados_iniciais.sql` e `004_conferir_dados_iniciais.sql` para carregar e conferir condições, perfis, 6 plataformas, 8 gêneros e 20 jogos. Usuários serão criados pela API na etapa de autenticação.

## Front-end

Com Node.js 22 LTS instalado, execute em outro terminal:

```bash
cd retrogames.web
npm install
npm run dev
```

A aplicação usa `http://localhost:5173`. O arquivo `vite.config.js` encaminha as requisições com prefixo `/api` para `http://localhost:5080`, mantendo a mesma origem no navegador.

`src/main.jsx` monta a aplicação React e `src/App.jsx` contém a página inicial. O front-end é um projeto independente da solução .NET.

Para verificar o build de produção, execute `npm run build` em `retrogames.web`. O resultado fica em `dist/`, ignorado pelo Git.

## Listas de gêneros e condições

`GET /api/Genero` devolve `id` e `nome`; `GET /api/CondicaoJogo` devolve `id` e `descricao`. Ambas são listas somente de leitura, dentro de `data`, com `responseCode: 0` e `errorMessage: null`.

As rotas derivam dos nomes `GeneroController` e `CondicaoJogoController` por `api/[controller]`, conforme a tabela da Etapa 4. Esta etapa pede `/api/CondicaoJogo`, enquanto a seção 5.2 do PDF usava `/api/TabelaTipo/condicoes-jogo`.

Os controllers chamam `IGeneroService` e `ICondicaoJogoService`; os services consultam o `IRepositorySet`. A conversão para os ApiModels fica nos mappers, com `ParaResponse()`. No Swagger em `/swagger`, use **Try it out → Execute** nas duas operações GET para conferir o envelope.

## Catálogo de jogos

`GET /api/Jogo` recebe `busca`, `idPlataforma`, `idGenero`, `pagina` (padrão 1) e `tamanhoPagina` (padrão 12) pela query string. A propriedade `data` do envelope contém `itens`, `pagina`, `tamanhoPagina`, `totalItens` e `totalPaginas`. A listagem mantém apenas os jogos ativos, sem expor o parâmetro `incluirInativos` nesta aula.

Exemplos para executar no Swagger:

- `/api/Jogo`
- `/api/Jogo?busca=zelda`
- `/api/Jogo?idPlataforma=2`
- `/api/Jogo?idGenero=3`
- `/api/Jogo?busca=zelda&idPlataforma=2&idGenero=3`
- `/api/Jogo?pagina=2&tamanhoPagina=5`

A listagem inclui os nomes da plataforma, da condição e dos gêneros. `GET /api/Jogo/{id}` acrescenta a descrição do jogo, `idPlataforma`, `idCondicaoJogo` e os gêneros como objetos com `id` e `nome`. Um id inexistente responde HTTP 404 com `responseCode: 10`, seguindo o PDF adotado para o catálogo de erros.

O mapper adapta os filtros aos parâmetros existentes de `IJogoService`, converte os ServiceModels nos ApiModels e mantém o controller sem SQL ou tratamento de exceções. A paginação e a contagem continuam no Repository; o filtro por gênero continua no Service.
