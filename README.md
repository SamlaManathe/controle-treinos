# Controle de Treinos de Academia

API REST desenvolvida em C# com .NET 10 para auxiliar mulheres que treinam sem acompanhamento profissional a organizar seus treinos, registrar cargas e repetições realizadas e acompanhar sua evolução.

## Tecnologias utilizadas

- **C#** — linguagem de programação.
- **.NET 10** — plataforma de desenvolvimento da API.
- **ASP.NET Core** — construção da API REST.
- **Entity Framework Core** — mapeamento objeto-relacional (ORM).
- **SQLite** — banco de dados relacional.
- **OpenAPI** — documentação dos endpoints da API.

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
- SQLite (opcional para consultar o banco pelo terminal).

## Como executar o projeto

### 1. Clonar o repositório

```bash
git clone https://github.com/SamlaManathe/controle-treinos.git
```

Entre na pasta do projeto:

```bash
cd controle-treinos/api
```

### 2. Restaurar as dependências

```bash
dotnet restore
```

### 3. Criar ou atualizar o banco de dados

Execute as migrações:

```bash
dotnet ef database update
```

Esse comando cria o banco SQLite e as tabelas definidas pelas migrações, caso ainda não existam.

### 4. Executar a API

```bash
dotnet run
```

A aplicação será iniciada nos endereços informados pelo terminal.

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
- [ ] Implementação das funcionalidades da API.
- [ ] Implementação da autenticação.
- [ ] Implementação dos testes automatizados.
- [ ] Publicação da API.