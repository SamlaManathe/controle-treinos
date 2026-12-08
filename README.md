# Controle de Treinos de Academia

API REST desenvolvida em C# com .NET 10 para auxiliar mulheres que treinam sem acompanhamento profissional a organizar seus treinos, registrar cargas e repetições realizadas e acompanhar sua evolução.

## Tecnologias utilizadas

- **C#** — linguagem de programação.
- **.NET 10** — plataforma de desenvolvimento da API.
- **ASP.NET Core** — construção da API REST.
- **Entity Framework Core** — mapeamento objeto-relacional (ORM).
- **SQLite** — banco de dados relacional.
- **OpenAPI e Swagger** — documentação e interface para testar os endpoints da API.
- **JWT (JSON Web Token)** — autenticação e validação de tokens.
- **PasswordHasher** — geração e verificação de hashes de senhas.

## Modelagem de dados

O banco de dados possui seis entidades principais:

| Entidade | Responsabilidade |
|---|---|
| Usuaria | Armazena os dados das usuárias. |
| Exercicio | Armazena os exercícios cadastrados por cada usuária. |
| Treino | Armazena os treinos criados pelas usuárias. |
| SerieTreino | Armazena as séries planejadas em cada treino. |
| Sessao | Representa uma sessão de treino realizada. |
| RegistroSerie | Armazena as cargas e repetições efetivamente realizadas em cada série. |

Os relacionamentos entre as entidades são configurados no `AppDbContext`, utilizando o Entity Framework Core.

## Pré-requisitos

Para executar o projeto, é necessário ter instalado:

- .NET SDK 10.
- Entity Framework Core CLI (`dotnet-ef`) na versão 10.
- SQLite (opcional, para consultar o banco pelo terminal).

## Como executar o projeto

### 1. Clonar o repositório

```bash
git clone https://github.com/SamlaManathe/controle-treinos.git
```

Entre na pasta da API:

```bash
cd controle-treinos/api
```

### 2. Restaurar as dependências

```bash
dotnet restore
```

### 3. Configurar as variáveis de autenticação

A API utiliza JWT para autenticação. Para isso, é necessário criar localmente o arquivo `appsettings.Secrets.json` dentro da pasta `api`.

Gere uma chave aleatória com o comando:

```bash
openssl rand -base64 32
```

Copie o resultado e crie o arquivo `appsettings.Secrets.json` com o seguinte conteúdo:

```json
{
  "Jwt": {
    "Key": "COLE_A_CHAVE_GERADA_AQUI",
    "Issuer": "ControleTreinos",
    "Audience": "ControleTreinos"
  }
}
```

Substitua `COLE_A_CHAVE_GERADA_AQUI` pela chave gerada no terminal.

**Importante:** esse arquivo contém informações sensíveis e está incluído no `.gitignore`. Não deve ser enviado ao repositório.

### 4. Criar ou atualizar o banco de dados

Execute as migrações:

```bash
dotnet ef database update
```

Esse comando cria o banco SQLite e as tabelas definidas pelas migrações, caso ainda não existam.

### 5. Executar a API

```bash
dotnet run
```

A aplicação será iniciada nos endereços informados pelo terminal.

### 6. Acessar a documentação Swagger

Com a API em execução, acesse pelo navegador o endereço informado no terminal, acrescentando `/swagger/index.html`.

Exemplo:

```text
http://localhost:5235/swagger/index.html
```

A interface Swagger permite visualizar e testar os endpoints disponíveis, incluindo aqueles que exigem autenticação por token JWT.

## Banco de dados

O projeto utiliza SQLite, com a seguinte string de conexão configurada no `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=controle-treinos.db"
}
```

O arquivo `controle-treinos.db` é gerado localmente quando as migrações são aplicadas.

Para consultar as tabelas pelo terminal, com o SQLite instalado, execute dentro da pasta `api`:

```bash
sqlite3 controle-treinos.db ".tables"
```

## Migrações

O Entity Framework Core utiliza migrações para criar e atualizar a estrutura do banco de dados.

Para criar uma nova migração:

```bash
dotnet ef migrations add NomeDaMigracao
```

Para aplicar as migrações:

```bash
dotnet ef database update
```

## Autenticação

A API utiliza JWT (JSON Web Token) para autenticação das usuárias.

As funcionalidades de cadastro e login incluem:

- Cadastro de usuárias com nome, e-mail e senha.
- Verificação de e-mails duplicados.
- Validação de senha com no mínimo 8 caracteres.
- Armazenamento de senhas utilizando hash.
- Verificação das credenciais durante o login.
- Geração de token JWT após autenticação bem-sucedida.
- Configuração da autenticação e validação de tokens JWT nas requisições.
- Identificação da usuária autenticada a partir das informações do token JWT.
- Centralização da recuperação do ID da usuária por meio do `UsuariaAutenticadaService`.
- Proteção de endpoints utilizando o atributo `[Authorize]`.
- Configuração do Swagger para informar tokens JWT e testar endpoints autenticados.

## Status do desenvolvimento

- [x] Planejamento e ideação do projeto.
- [x] Levantamento de funcionalidades, histórias de usuário e critérios de aceitação.
- [x] Definição do MVP.
- [x] Modelagem de dados e relacionamentos.
- [x] Planejamento técnico da API.
- [x] Configuração do Entity Framework Core.
- [x] Configuração do banco de dados SQLite.
- [x] Criação das entidades e do contexto do banco de dados.
- [x] Criação e aplicação da migração inicial.
- [x] Implementação do cadastro e login de usuárias.
- [x] Implementação da geração e validação de tokens JWT.
- [x] Configuração do Swagger para documentação e testes manuais.
- [x] Implementação da identificação da usuária autenticada pelo token JWT.
- [x] Teste da proteção de endpoint com autenticação JWT.
- [ ] Proteção das demais rotas da API.
- [ ] Isolamento dos dados de exercícios, treinos, sessões e registros por usuária.
- [ ] Implementação das demais funcionalidades da API.
- [ ] Testes de acesso e isolamento dos dados entre diferentes usuárias.
- [ ] Implementação dos testes automatizados.
- [ ] Publicação da API.
## Publicação

Consulte [o guia de publicação e validação](docs/Documentacao/publicacao.md). O link público será informado após o deploy validado.

## API publicada

Swagger: https://controle-treinos.onrender.com/swagger/index.html

Hospedagem demonstrativa no Render Free. O banco SQLite utiliza armazenamento temporario.
