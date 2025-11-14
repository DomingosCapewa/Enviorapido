# Envio Rápido API

API para cálculo e gerenciamento de envios, cotação e integração com serviços externos.

## Visão geral

Projeto em .NET (TargetFramework: .NET 9 - `net9.0`) composto por três camadas principais:

- `EnvioRapido.API` - projeto Web/API (controllers, configuração, serviços de aplicação expostos).
- `EnvioRapido.Application` - lógica de aplicação, DTOs e interfaces de serviços.
- `EnvioRapido.Infrastructure` - persistência, migrations e integrações externas.
- `EnvioRapido.Domain` - modelos e regras de negócio.

Esta solução contém endpoints para autenticação, consulta de CEPs, criação de envios e cálculo de frete.

## Tecnologias

- .NET 9 (net9.0)
- Entity Framework Core (migrations no projeto `EnvioRapido.Infrastructure`)
- JWT para autenticação
- Swagger / OpenAPI para documentação

## Pré-requisitos

- .NET 9 SDK instalado: https://dotnet.microsoft.com/
- (Opcional) SQL Server ou outro provedor suportado configurado nas strings de conexão

## Como executar localmente (PowerShell)

1. Restaurar pacotes:

```powershell
cd "c:\..\Desafio-api"
dotnet restore
```

2. Aplicar migrações (se usar EF Core e quiser criar/atualizar o banco):

> As migrations estão no projeto `EnvioRapido.Infrastructure`. Ajuste a string de conexão em `appsettings.Development.json` ou use variáveis de ambiente antes de aplicar.

```powershell
cd "c:\..\EnvioRapido.Infrastructure"
# Exemplo: dotnet ef database update --project . --startup-project "..\EnvioRapido.API\EnvioRapido.API.csproj"
# Se tiver o dotnet-ef instalado globalmente, rode:
dotnet ef database update --project . --startup-project "..\EnvioRapido.API\EnvioRapido.API.csproj"
```

3. Executar a API (pelo projeto `EnvioRapido.API`):

```powershell
# Envio Rápido API

API para cálculo e gerenciamento de envios, cotação e integração com serviços externos.

## Visão geral

Projeto em .NET (TargetFramework: net9.0) organizado em camadas:

- `EnvioRapido.API` — Web API (controllers, Program.cs, configuração e exposição dos serviços).
- `EnvioRapido.Application` — lógica de aplicação, DTOs e serviços.
- `EnvioRapido.Domain` — modelos e entidades do domínio.
- `EnvioRapido.Infrastructure` — persistência, EF Core migrations e integrações externas.

A API oferece endpoints para autenticação (JWT), consulta de CEP, criação/consulta de envios e cálculo de frete.

## Tecnologias

- .NET 9 (net9.0)
- Entity Framework Core (migrations em `EnvioRapido.Infrastructure`)
- JWT para autenticação
- Swagger / OpenAPI para documentação e testes

## Requisitos

- .NET 9 SDK: https://dotnet.microsoft.com/
- SQL Server, PostgreSQL ou outro banco compatível (ou use um DB em memória para testes rápidos)
- (Opcional) `dotnet-ef` para executar/gerar migrations: `dotnet tool install --global dotnet-ef`

## Quickstart — executar localmente (PowerShell)

1) Restaurar pacotes:

```powershell
cd "c:\...\Desafio-api"
dotnet restore
```

2) Configurar a string de conexão e chaves JWT:

Edite `EnvioRapido.API/appsettings.Development.json` ou defina variáveis de ambiente no PowerShell antes de executar:

```powershell
#$env:ConnectionStrings__DefaultConnection = "Server=.;Database=EnvioRapidoDb;Trusted_Connection=True;"
#$env:Jwt__Secret = "sua-chave-secreta-aqui"
```

3) (Opcional) Aplicar migrations e criar/atualizar o banco de dados:

```powershell
cd "c:\...\EnvioRapido.Infrastructure"
dotnet ef database update --project . --startup-project "..\EnvioRapido.API\EnvioRapido.API.csproj"
```

4) Executar a API (modo desenvolvimento):

```powershell
cd "c:\...\EnvioRapido.API"
dotnet run
```

Por padrão, o Swagger estará disponível em `https://localhost:<porta>/swagger` (a porta é exibida ao executar `dotnet run`).

## Variáveis de ambiente / Principais configurações

- `ConnectionStrings:DefaultConnection` — string de conexão com o banco.
- `Jwt:Issuer`, `Jwt:Audience`, `Jwt:Secret` — configurações para JWT.
- Outros ajustes podem estar em `appsettings.json` e `appsettings.Development.json`.

Exemplo (PowerShell):

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=EnvioRapido;User Id=sa;Password=SuaSenha;"
$env:Jwt__Secret = "uma-chave-muito-secreta-e-complexa"
```

## Migrations (EF Core)

As migrations estão localizadas em `EnvioRapido.Infrastructure/Migrations`.

- Criar uma migration:

```powershell
cd "c:\...\EnvioRapido.Infrastructure"
dotnet ef migrations add NomeDaMigration --project . --startup-project "..\EnvioRapido.API\EnvioRapido.API.csproj"
```

- Aplicar migrations:

```powershell
dotnet ef database update --project . --startup-project "..\EnvioRapido.API\EnvioRapido.API.csproj"
```

> Dica: use `--verbose` se precisar de mais detalhes ao executar os comandos do EF.

## Endpoints principais (resumo)

As controllers expõem os endpoints principais; use o Swagger para a documentação completa e para testar interativamente.

- `POST /api/auth/login` — login e recebimento do token JWT.
- `POST /api/auth/register` — criar usuário (se implementado).
- `GET /api/cep/{cep}` — consulta CEP (integração com serviço externo).
- `POST /api/envios` — criar um envio / cotação de frete.
- `GET /api/envios` — listar envios do usuário (autenticado).

Exemplo rápido (PowerShell) — consultar Swagger local:

```powershell
Start-Process "https://localhost:5001/swagger"
```

Exemplo de request (curl) para cálculo de frete (ajuste payload conforme DTO esperado):

```powershell
curl -X POST "https://localhost:5001/api/envios" -H "Content-Type: application/json" -d '{ "cepOrigem": "01001000", "cepDestino": "20040030", "peso": 2.5, "altura": 10, "largura": 20, "comprimento": 30 }'
```

Obs.: se a API exigir autenticação, primeiro obtenha o token via `/api/auth/login` e inclua o header `Authorization: Bearer <token>`.

## Estrutura do repositório

```
EnvioRapido.API/            -> Web API (controllers, Program.cs, appsettings)
EnvioRapido.Application/    -> DTOs, interfaces e serviços de aplicação
EnvioRapido.Domain/         -> Models e entidades do domínio
EnvioRapido.Infrastructure/ -> Persistência, Migrations, integrações externas
```

## Contribuições

- Crie uma branch por feature/bugfix.
- Adicione testes quando pertinente.
- Abra um Pull Request com descrição do que foi alterado e como testar.

## Testes

No momento este repositório não contém projetos de teste automatizados. Considere adicionar testes de integração/unidade para validar regras críticas (autenticação, cálculo de frete, integração com CEP).

## Observações finais

- Verifique `appsettings.Development.json` antes de rodar localmente.


