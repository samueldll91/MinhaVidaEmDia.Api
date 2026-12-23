# Minha Vida em Dia

## Descrição do projeto

Plataforma web que transforma situações reais da vida (mudança de casa, viagem, contas do mês) em planos organizados. A pessoa responde a um questionário e recebe etapas, tarefas e prazos calculados, que acompanha até concluir.

## Tecnologias utilizadas

| Camada | Tecnologias |
| --- | --- |
| API | C#, .NET 10, ASP.NET Core, Entity Framework Core (provedor Npgsql), JWT, Swagger |
| Banco de dados | PostgreSQL (Supabase) |
| Front-end | Angular 20, TypeScript 5.9, Reactive Forms, Signals, Lucide, fonte Inter |

Arquitetura da API: Controller, Service, Repository e banco, com DTOs separados das entidades.

## Instruções de execução

### Pré-requisitos

- SDK do .NET 10
- Node.js 24 e Angular CLI 20
- Um banco PostgreSQL (por exemplo, um projeto no Supabase)

### 1. Configurar os segredos da API

Na pasta do arquivo `.csproj`:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=SEU_HOST;Port=5432;Database=postgres;Username=SEU_USUARIO;Password=SUA_SENHA;SSL Mode=Require"
dotnet user-secrets set "Jwt:Chave" "UMA_CHAVE_LONGA_E_ALEATORIA"
dotnet user-secrets set "Jwt:Emissor" "SEU_EMISSOR"
dotnet user-secrets set "Jwt:Audiencia" "SUA_AUDIENCIA"
dotnet user-secrets set "Jwt:MinutosAccessToken" "15"
dotnet user-secrets set "Jwt:DiasRefreshToken" "30"
```

### 2. Criar o banco

No Visual Studio, no Console do Gerenciador de Pacotes:

```powershell
Update-Database
```

O catálogo de situações (`Data/Catalogo/*.json`) é importado quando a API inicia.

### 3. Rodar a API

```powershell
dotnet run --launch-profile https
```

Endereço: `https://localhost:7075`

### 4. Rodar o front-end

Na pasta `minha-vida-em-dia-web`:

```powershell
npm install
ng serve --proxy-config proxy.conf.json
```

Acesse `http://localhost:4200` no Chrome ou Edge.

## Endpoints da API

Todos exigem login, exceto cadastro, login, refresh e logout.

| Método | Rota | Função |
| --- | --- | --- |
| POST | `/api/auth/cadastro` | Criar conta |
| POST | `/api/auth/login` | Entrar |
| POST | `/api/auth/refresh` | Renovar a sessão |
| POST | `/api/auth/logout` | Sair |
| GET | `/api/auth/me` | Dados do usuário logado |
| GET | `/api/categorias` | Listar categorias |
| GET | `/api/situacoes/{slug}` | Detalhar uma situação |
| GET | `/api/situacoes/{slug}/perguntas` | Perguntas da situação |
| POST | `/api/planejamentos` | Criar rascunho |
| GET | `/api/planejamentos/{id}` | Consultar plano |
| PUT | `/api/planejamentos/{id}/respostas` | Salvar respostas |
| POST | `/api/planejamentos/{id}/ativar` | Ativar plano |
| POST | `/api/planejamentos/{id}/proximo-mes` | Abrir o mês seguinte |
| DELETE | `/api/planejamentos/{id}` | Excluir rascunho |
| GET | `/api/tarefas?filtro=` | Listar tarefas (pendentes, atrasadas, hoje, semana, proximas, concluidas) |
| PUT | `/api/tarefas/{id}` | Editar tarefa |
| POST | `/api/tarefas/{id}/concluir` | Concluir tarefa |
| POST | `/api/tarefas/{id}/reabrir` | Reabrir tarefa |
| GET | `/api/dashboard` | Resumo do painel |
| GET | `/api/historico` | Histórico de planos |
| POST | `/api/conta/excluir` | Excluir conta (pede a senha) |

## Segurança

- Senhas guardadas com hash.
- Token de acesso de 15 minutos, mantido só na memória do navegador.
- Refresh token de 30 dias em cookie HttpOnly, Secure e SameSite Strict, trocado a cada uso.
- Cada consulta é filtrada pelo usuário autenticado.
