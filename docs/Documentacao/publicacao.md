# Publicação da API — Task 18

Plataforma proposta: Render, Web Service Docker com disco persistente (plano pago). O SQLite permanece no mesmo serviço, com uma única instância. Não usar disco efêmero para dados reais.

1. Após aprovação e merge das Tasks 13 e 15 e dos arquivos de publicação, conectar o repositório no https://dashboard.render.com/ e criar Web Service Docker.
2. Escolher branch main, Root Directory `api`, Dockerfile `./Dockerfile` relativo à raiz `api`, contexto Docker `.` relativo à raiz. Manter uma instância e adicionar disco persistente com mount `/var/data`.
3. Configurar as variáveis no painel (não no Git):

| Variável | Valor |
|---|---|
| ASPNETCORE_ENVIRONMENT | Production |
| PORT | 10000 |
| ConnectionStrings__DefaultConnection | Data Source=/var/data/controle-treinos.db |
| Jwt__Issuer | ControleTreinos |
| Jwt__Audience | ControleTreinos |
| Jwt__Key | Gerar chave aleatória Base64 de 32 bytes (ver abaixo) |
| Swagger__Enabled | true |
| Hosting__BehindTlsProxy | true |

Gerar chave no PowerShell (não copiar para o repositório):

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
[Convert]::ToBase64String($bytes)
$rng.Dispose()
```

4. Fazer deploy, conferir logs de migrations e inicialização. A aplicação aplica migrations ao iniciar em Production, pois o disco está disponível nessa fase. Definir health check `/swagger/v1/swagger.json`. Usar exclusivamente a URL HTTPS pública fornecida pelo Render.
5. Abrir `/swagger/index.html`, executar a matriz abaixo usando contas fictícias e registrar os resultados reais. Não publicar tokens, chaves ou senhas.

| Teste | Esperado | Resultado real |
|---|---|---|
| Cadastro válido / repetido | 201 / 409 | Pendente |
| Login válido / inválido | 200 com token / 401 | Pendente |
| GET exercícios sem token | 401 | Pendente |
| Criar exercício e treino | 201 | Pendente |
| Criar sessão parcial e completar série | 201 / 200 | Pendente |
| Maior carga | 200 e carga realizada | Pendente |
| Histórico por semana e mês | 200 e dados da usuária | Pendente |
| Outra usuária consulta recurso alheio | 404 | Pendente |
| Reiniciar serviço e consultar dados novamente | Dados preservados | Pendente |

Link público: pendente de publicação. Após validação, substituir esta linha e incluir a URL real no README (na mesma branch/PR, se a equipe aprovar). Não marcar a Task 18 como concluída antes dos testes reais.

Referências: https://render.com/docs/docker ; https://render.com/docs/disks ; https://render.com/docs/configure-environment-variables

## Resultado da publicacao

URL: https://controle-treinos.onrender.com/swagger/index.html
Cadastro: 201
Login: 200
Consulta autenticada do historico: executada sem erros.
Banco de dados temporario no Render Free. Persistencia definitiva pendente.
