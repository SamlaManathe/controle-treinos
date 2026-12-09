# Controle de Treinos de Academia 🏋🏻‍♀️

![Status do Projeto](https://img.shields.io/badge/status-em%20desenvolvimento-brightgreen)
![Linguagem](https://img.shields.io/badge/linguagem-C%23-blue)
![Tecnologia](https://img.shields.io/badge/.NET-10.0-purple)
![Banco de Dados](https://img.shields.io/badge/banco%20de%20dados-SQLite-blue)

API REST desenvolvida com **C#, .NET 10 e Entity Framework Core**, que permite às usuárias organizar seus treinos de academia, registrar as sessões realizadas e acompanhar seu desempenho.

---

## 📌 Sobre o Projeto

### 🎯 Problema

Mulheres que treinam sem acompanhamento profissional muitas vezes têm dificuldade para organizar seus treinos e acompanhar a própria evolução. Sem registros organizados de cargas e repetições, fica difícil consultar o desempenho anterior, identificar a maior carga utilizada em cada exercício e perceber a evolução ao longo do tempo.

### 👥 Público-alvo

Mulheres que frequentam academias e treinam sem acompanhamento profissional, principalmente iniciantes e intermediárias, que desejam organizar seus treinos e acompanhar seu desempenho.

### 💡 Objetivo

Desenvolver uma API REST que permita cadastrar exercícios, montar treinos, registrar sessões realizadas e consultar informações sobre o desempenho da usuária.

A API não possui interface gráfica própria. Sua utilização e demonstração são realizadas por meio do Swagger ou de ferramentas como Postman.

---

## ⚙️ Funcionalidades

### 🚀 MVP

O MVP contempla o fluxo principal do sistema, desde o cadastro da usuária até a consulta de seu desempenho.

- **Cadastro e autenticação:** criação de conta e login com e-mail e senha, utilizando token JWT.
- **Gerenciamento de exercícios:** cadastro, consulta, alteração e exclusão dos próprios exercícios.
- **Gerenciamento de treinos:** criação, consulta, alteração e exclusão de treinos com suas respectivas séries.
- **Registro de sessões:** criação de sessões a partir de um treino, registrando a carga e as repetições realmente executadas em cada série.
- **Consulta da maior carga:** identificação da maior carga registrada para determinado exercício, acompanhada da data do registro.

### ✨ Funcionalidades Extras

Além do MVP, foram implementadas:

- **Histórico por período:** consulta das sessões realizadas entre uma data inicial e uma data final.
- **Agrupamento semanal:** organização dos resultados por semana, considerando a segunda-feira como primeiro dia.
- **Agrupamento mensal:** organização dos resultados por mês.
- **Atualização dos registros:** possibilidade de preencher ou atualizar os dados reais de uma série após a criação da sessão.

---

## 📝 Planejamento do MVP

O planejamento do MVP foi elaborado antes do desenvolvimento, definindo as funcionalidades essenciais e o escopo inicial do projeto.

### 🔗 [Visualizar planejamento do MVP](docs/Planejamento/planejamento-controle-treinos-mvp.png)

---

## 📋 Regras de Negócio

O sistema aplica as seguintes regras:

1. O e-mail de cada usuária deve ser único.
2. A senha deve possuir pelo menos 8 caracteres e é armazenada somente como hash.
3. Cada usuária pode visualizar e gerenciar apenas seus próprios dados.
4. O nome de um exercício deve possuir entre 2 e 60 caracteres.
5. O grupo muscular deve ser um dos seguintes valores: Peito, Costas, Pernas, Ombros, Braços, Abdômen ou Outro.
6. Um exercício vinculado a um treino não pode ser excluído.
7. Um treino precisa possuir pelo menos uma série.
8. A ordem das séries deve ser única dentro de cada treino.
9. A carga real não pode ser negativa, e as repetições devem estar entre 1 e 100.
10. Uma sessão só pode utilizar séries pertencentes ao treino selecionado.
11. Séries não preenchidas não entram no cálculo da maior carga.
12. A maior carga considera somente os registros reais, nunca a carga sugerida no planejamento.
13. Alterações no planejamento de um treino não devem modificar os registros históricos das sessões realizadas.
14. A exclusão de um treino preserva os registros das sessões anteriores.
15. As semanas do histórico começam na segunda-feira, e os meses começam no primeiro dia.

---

## 🛠️ Tecnologias Utilizadas

| Tecnologia | Utilização |
| --- | --- |
| C# | Linguagem de programação |
| .NET 10 | Plataforma de desenvolvimento |
| ASP.NET Core Web API | Construção da API REST |
| Entity Framework Core | Mapeamento objeto-relacional e persistência |
| SQLite | Banco de dados |
| Migrations | Controle de alterações no banco de dados |
| JWT | Autenticação por token |
| PasswordHasher | Hash das senhas |
| Swagger / OpenAPI | Documentação e teste dos endpoints |
| xUnit | Testes automatizados |
| WebApplicationFactory | Testes de integração da API |
| Docker | Containerização da aplicação |
| Git e GitHub | Versionamento e gerenciamento do projeto |

---

## 📂 Arquitetura e Estrutura de Pastas

O projeto utiliza uma arquitetura em camadas, separando as responsabilidades da aplicação.

- **`Controllers/`:** recebem as requisições HTTP, acionam os serviços e retornam as respostas.
- **`Services/`:** concentram as regras de negócio e validações.
- **`Repositories/`:** realizam as operações de acesso e persistência dos dados.
- **`Models/`:** representam as entidades do sistema.
- **`DTOs/`:** definem os dados recebidos e retornados pelos endpoints.
- **`Data/`:** contém a configuração do contexto do banco de dados.
- **`Migrations/`:** armazenam as alterações versionadas do banco.

### 🌳 Estrutura Geral

```text
controle-treinos/
│
├── api/
│   ├── Controllers/
│   ├── Data/
│   ├── Dtos/
│   ├── Migrations/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   ├── Properties/
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Dockerfile
│   ├── .gitignore
│   ├── .dockerignore
│   └── api.csproj
│
├── docs/
|   ├── Documentacao/
│   ├── Ideacao/
│   ├── Modelagem/
│   ├── Planejamento/
│   └── Documentacao/
|
├── tests/
│   ├── ApiTests.cs
│   ├── .gitignore
│   └── ...
│
├── ControleTreinos.slnx
└── README.md
```

---

## 🗃️ Modelo de Dados

O sistema utiliza relacionamentos entre as entidades para organizar os dados das usuárias, dos exercícios, dos treinos e das sessões realizadas.

### 📊 Diagrama de Entidades, Atributos e Relacionamentos

### 🔗 [Visualizar diagrama de entidades](docs/Modelagem/entidades-atributos-relacionamentos.png)

**Observação:** `SerieTreino` representa o planejamento de cada série, enquanto `RegistroSessao` armazena o que foi realmente executado. Essa separação permite preservar o histórico mesmo quando o planejamento do treino é alterado.

---

## 🔗 Endpoints da API

A API utiliza o padrão REST e organiza suas rotas por recursos.

As rotas podem ser consultadas e testadas diretamente pelo Swagger.

### 🔐 Autenticação — `/api/usuaria`

| Método | Endpoint | Descrição | Respostas principais |
| --- | --- | --- | --- |
| POST | `/api/usuaria/cadastro` | Cadastra uma nova usuária. | 201, 400, 409 |
| POST | `/api/usuaria/login` | Autentica a usuária e retorna um token JWT. | 200, 401, 400 |

Essas são as rotas públicas da API. As demais exigem autenticação.

### 🏋️ Exercícios — `/api/exercicios`

| Método | Endpoint | Descrição | Respostas principais |
| --- | --- | --- | --- |
| POST | `/api/exercicios` | Cadastra um exercício. | 201, 400, 401 |
| GET | `/api/exercicios` | Lista os exercícios da usuária autenticada. | 200, 401 |
| GET | `/api/exercicios/{id}` | Consulta um exercício pelo ID. | 200, 401, 404 |
| PUT | `/api/exercicios/{id}` | Altera um exercício. | 200, 400, 401, 404 |
| DELETE | `/api/exercicios/{id}` | Exclui um exercício, desde que não esteja em uso. | 204, 401, 404, 409 |
| GET | `/api/exercicios/{id}/maior-carga` | Consulta a maior carga registrada para um exercício. | 200, 401, 404 |

### 📋 Treinos — `/api/treinos`

| Método | Endpoint | Descrição | Respostas principais |
| --- | --- | --- | --- |
| POST | `/api/treinos` | Cria um treino com suas séries. | 201, 400, 401 |
| GET | `/api/treinos` | Lista os treinos da usuária. | 200, 401 |
| GET | `/api/treinos/{id}` | Consulta um treino e suas séries. | 200, 401, 404 |
| PUT | `/api/treinos/{id}` | Altera o planejamento de um treino. | 200, 400, 401, 404 |
| DELETE | `/api/treinos/{id}` | Desativa um treino sem apagar seu histórico. | 204, 401, 404 |

### 📅 Sessões — `/api/sessoes`

| Método | Endpoint | Descrição | Respostas principais |
| --- | --- | --- | --- |
| POST | `/api/sessoes` | Cria uma sessão a partir de um treino. | 201, 400, 401, 404 |
| GET | `/api/sessoes` | Lista as sessões realizadas pela usuária. | 200, 401 |
| GET | `/api/sessoes/{id}` | Consulta uma sessão e seus registros. | 200, 401, 404 |
| PUT | `/api/sessoes/{sessaoId}/registros/{registroId}` | Atualiza a carga e as repetições reais de um registro. | 200, 400, 401, 404 |

### 📈 Histórico — `/api/historico`

| Método | Endpoint | Descrição | Respostas principais |
| --- | --- | --- | --- |
| GET | `/api/historico` | Consulta o histórico por período, com agrupamento semanal ou mensal. | 200, 400, 401 |

A consulta recebe os parâmetros:

- `DataInicio`: data inicial do período.
- `DataFim`: data final do período.
- `Agrupamento`: agrupamento desejado (`semana` ou `mes`).

**Exemplo de consulta:**

```http
GET /api/historico?DataInicio=2026-12-01&DataFim=2026-12-31&Agrupamento=mes
```

> **Importante:** os códigos apresentados são os principais resultados esperados de cada operação. A documentação interativa do Swagger apresenta os detalhes das requisições e respostas.

---

## 💻 Exemplos de Requisições

### Cadastro de Usuária

```json
{
  "nome": "Maria",
  "email": "maria@email.com",
  "senha": "Senha123"
}
```

### Login

```json
{
  "email": "maria@email.com",
  "senha": "Senha123"
}
```

O login retorna um token JWT, que deve ser utilizado nas rotas protegidas.

### Cadastro de Exercício

```json
{
  "nome": "Agachamento",
  "grupoMuscular": "Pernas"
}
```

### Criação de Treino

```json
{
  "nome": "Treino A",
  "observacoes": "Treino de pernas",
  "series": [
    {
      "exercicioId": 1,
      "ordem": 1,
      "repeticoesAlvo": 12,
      "cargaSugerida": 30
    },
    {
      "exercicioId": 1,
      "ordem": 2,
      "repeticoesAlvo": 12,
      "cargaSugerida": 35
    },
    {
      "exercicioId": 2,
      "ordem": 3,
      "repeticoesAlvo": 10,
      "cargaSugerida": 20
    }
  ]
}
```

### Criação de Sessão

```json
{
  "treinoId": 1,
  "registros": [
    {
      "serieTreinoId": 1
    },
    {
      "serieTreinoId": 2
    },
    {
      "serieTreinoId": 3
    }
  ]
}
```

Os registros podem ser criados sem carga e repetições reais preenchidas. Esses valores podem ser informados posteriormente.

### Atualização de Registro

```json
{
  "cargaReal": 40,
  "repeticoesReal": 12
}
```

### Consulta da Maior Carga

```http
GET /api/exercicios/1/maior-carga
```

**Exemplo de resposta:**

```json
{
  "exercicioId": 1,
  "nomeExercicio": "Agachamento",
  "maiorCarga": 40,
  "dataRegistro": "2026-12-09T13:37:53.968011Z"
}
```

### Consulta do Histórico

```http
GET /api/historico?DataInicio=2026-12-01&DataFim=2026-12-31&Agrupamento=mes
```

**Exemplo de resposta:**

```json
[
  {
    "dataInicio": "2026-12-01T00:00:00",
    "dataFim": "2026-12-31T00:00:00",
    "quantidadeSessoes": 2,
    "maiorCarga": 40
  }
]
```

---

## 🔒 Autenticação

A API utiliza autenticação baseada em JWT (JSON Web Token).

Para acessar os endpoints protegidos:

1. Realize o cadastro de uma usuária.
2. Faça login utilizando o e-mail e a senha cadastrados.
3. Copie o token retornado.
4. No Swagger, clique em **Authorize**.
5. Informe o token no campo de autenticação.
6. Execute as operações protegidas.

O token permite identificar a usuária autenticada. As consultas e operações são limitadas aos dados pertencentes a essa usuária.

As senhas são armazenadas como hash, e a chave de assinatura do JWT deve ser mantida em configuração local protegida ou variável de ambiente.

---

## 🚀 Como Executar Localmente

### 📌 Pré-requisitos

- .NET SDK 10.
- Git.
- Visual Studio Code ou outra IDE de sua preferência.

### 1. Clonar o Repositório

```bash
git clone https://github.com/SamlaManathe/controle-treinos.git
cd controle-treinos
```

### 2. Configurar a Chave JWT

A chave de assinatura do token não deve ser publicada no repositório.

Na pasta `api`, crie o arquivo `appsettings.Secrets.json`:

```json
{
  "Jwt": {
    "Key": "SUA_CHAVE_SECRETA"
  }
}
```

Gere uma chave segura pelo terminal:

```bash
openssl rand -base64 32
```

Copie o resultado e utilize-o no campo `Key`.

O arquivo `appsettings.Secrets.json` é destinado à configuração local e não deve ser enviado ao GitHub.

A aplicação também permite utilizar variáveis de ambiente para fornecer configurações, com prioridade sobre os arquivos locais.

### 3. Restaurar as Dependências

Acesse a pasta da API:

```bash
cd api
```

Execute:

```bash
dotnet restore
```

### 4. Aplicar as Migrations

Para criar ou atualizar o banco de dados SQLite conforme as migrations do projeto:

```bash
dotnet ef database update
```

Caso o comando `dotnet ef` não esteja disponível, instale a ferramenta:

```bash
dotnet tool install --global dotnet-ef
```

Se ela já estiver instalada, atualize:

```bash
dotnet tool update --global dotnet-ef
```

### 5. Executar a API

Ainda dentro da pasta `api`, execute:

```bash
dotnet run
```

O terminal exibirá o endereço local em que a API está sendo executada.

Acesse a rota `/swagger` nesse endereço para visualizar e testar os endpoints.

---

## 🗄️ Migrations

O projeto utiliza Entity Framework Core Migrations para controlar as alterações no banco de dados.

Sempre que houver uma alteração no modelo de dados, uma nova migration deve ser criada.

Dentro da pasta `api`, utilize:

**Criar uma migration:**

```bash
dotnet ef migrations add NomeDaMigration
```

**Aplicar as migrations:**

```bash
dotnet ef database update
```

As migrations ficam armazenadas na pasta `api/Migrations`.

---

## 🧪 Testes Automatizados

O projeto possui testes automatizados utilizando **xUnit e WebApplicationFactory**.

Os testes verificam funcionalidades como:

- Cadastro e login de usuárias.
- Validação de dados e autenticação.
- Cadastro e gerenciamento de exercícios.
- Criação e alteração de treinos.
- Criação e atualização de sessões.
- Validação de séries pertencentes ao treino.
- Consulta da maior carga.
- Consulta do histórico semanal e mensal.
- Isolamento dos dados entre usuárias.
- Códigos HTTP e respostas dos endpoints.

Para executar os testes, volte à pasta raiz do repositório:

```bash
cd ..
```

Execute:

```bash
dotnet test
```

Os testes são executados localmente e não dependem do banco de dados publicado.

---

## ☁️ Publicação

A API está publicada na plataforma Render e pode ser acessada pelo Swagger:

### 🔗 [Acessar Swagger publicado](https://controle-treinos.onrender.com/swagger/index.html)

A publicação utiliza Docker para construir e executar a aplicação.

> **Observação sobre o banco de dados:** a versão publicada utiliza SQLite sem armazenamento persistente configurado. Portanto, os dados locais do banco não têm garantia de permanência após a substituição da instância ou uma nova publicação. Para uma utilização em produção, é necessário configurar armazenamento persistente ou utilizar um banco de dados gerenciado.

---

## 👩🏻‍💻 Autoras

Projeto acadêmico desenvolvido como prática de desenvolvimento de APIs REST com C# e .NET, envolvendo modelagem de dados, autenticação, persistência, testes automatizados, documentação e publicação.

| Foto | Integrante | Função | GitHub | LinkedIn |
| --- | --- | --- | --- | --- |
| <img src="https://github.com/espinola2007.png" width="50" style="border-radius: 50%;"> | **Maria Vitória** | Desenvolvedora Backend | [<img src="https://img.shields.io/badge/GitHub-181717?style=flat&logo=github&logoColor=white" height="22">](https://github.com/espinola2007) | [<img src="https://img.shields.io/badge/LinkedIn-0077B5?style=flat&logo=linkedin&logoColor=white" height="22">](https://www.linkedin.com/in/vit%C3%B3ria-carneiro-823600398/) |
| <img src="https://github.com/renataaires.png" width="50" style="border-radius: 50%;"> | **Renata Aires** | Desenvolvedora Backend | [<img src="https://img.shields.io/badge/GitHub-181717?style=flat&logo=github&logoColor=white" height="22">](https://github.com/RenataAires)  | [<img src="https://img.shields.io/badge/LinkedIn-0077B5?style=flat&logo=linkedin&logoColor=white" height="22">](https://www.linkedin.com/in/renata-aires-saraiva/) |
| <img src="https://github.com/SamlaManathe.png" width="50" style="border-radius: 50%;"> | **Samla Manathe** | Desenvolvedora Backend | [<img src="https://img.shields.io/badge/GitHub-181717?style=flat&logo=github&logoColor=white" height="22">](https://github.com/SamlaManathe) | [<img src="https://img.shields.io/badge/LinkedIn-0077B5?style=flat&logo=linkedin&logoColor=white" height="22">](https://www.linkedin.com/in/samla-manathe/) |
