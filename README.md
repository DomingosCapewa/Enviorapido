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
cd "c:\Users\dscw\My Private Documents\Desafio-api"
dotnet restore
```

2. Aplicar migrações (se usar EF Core e quiser criar/atualizar o banco):

> As migrations estão no projeto `EnvioRapido.Infrastructure`. Ajuste a string de conexão em `appsettings.Development.json` ou use variáveis de ambiente antes de aplicar.

```powershell
cd "c:\Users\dscw\My Private Documents\Desafio-api\EnvioRapido.Infrastructure"
# Exemplo: dotnet ef database update --project . --startup-project "..\EnvioRapido.API\EnvioRapido.API.csproj"
# Se tiver o dotnet-ef instalado globalmente, rode:
dotnet ef database update --project . --startup-project "..\EnvioRapido.API\EnvioRapido.API.csproj"
```

3. Executar a API (pelo projeto `EnvioRapido.API`):

```powershell
cd "c:\Users\dscw\My Private Documents\Desafio-api\EnvioRapido.API"
dotnet run
```

Por padrão a API expõe Swagger em `/swagger` quando executada em ambiente de desenvolvimento.

## Variáveis de ambiente e configuração

- `appsettings.json` e `appsettings.Development.json` contêm configurações padrão.
- Segredos do usuário para desenvolvimento podem estar configurados via User Secrets (veja o `UserSecretsId` no .csproj).
- As principais chaves a revisar:
  - `ConnectionStrings:DefaultConnection` — string de conexão com o banco
  - `Jwt:Issuer`, `Jwt:Audience`, `Jwt:Secret` — para emissão/validação de tokens JWT

Se preferir, defina as variáveis no PowerShell antes de executar:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=...;Database=...;User Id=...;Password=...;"
$env:Jwt__Secret = "sua-chave-secreta-aqui"
```

## Migrations

As migrations estão em `EnvioRapido.Infrastructure/Migrations`. Para adicionar uma nova migration:

```powershell
cd "c:\Users\dscw\My Private Documents\Desafio-api\EnvioRapido.Infrastructure"
# Exemplo de criação de migration
dotnet ef migrations add NomeDaMigration --project . --startup-project "..\EnvioRapido.API\EnvioRapido.API.csproj"
```

Para aplicar:

```powershell
dotnet ef database update --project . --startup-project "..\EnvioRapido.API\EnvioRapido.API.csproj"
```

## Endpoints principais

Controllers presentes (resumo):

- `AuthController` — endpoints para registro/login e emissão de token JWT.
- `CepController` — consulta de CEP (integração com serviço de CEP externo através de `IcepApiService`).
- `EnvioController` — criação/listagem/consulta de envios, cálculo de frete e geração de cotações.

Abra o Swagger (`/swagger`) para ver a documentação completa e testar os endpoints.

## Estrutura do projeto (resumo)

```
EnvioRapido.API/            -> Web API (controllers, Program.cs, appsettings)
EnvioRapido.Application/    -> DTOs, interfaces e serviços de aplicação
EnvioRapido.Domain/         -> Models, ValueObjects, entidades do domínio
EnvioRapido.Infrastructure/ -> Persistência, Migrations, integrações externas
```

## Como contribuir

1. Fork do repositório (ou clone local se privado)
2. Crie uma branch com uma descrição clara do que será alterado
3. Abra um Pull Request com descrição do que foi implementado e como testar

Siga as convenções de código do projeto e adicione testes quando fizer mudanças relevantes.

## Testes

Este repositório não possui projetos de teste incluídos (no momento).

## Observações e dicas

- Verifique `appsettings.Development.json` antes de executar para ajustar a string de conexão e chaves JWT.
- Caso utilize Docker, considere adicionar um `docker-compose` com um container do SQL Server/Postgres para facilitar o desenvolvimento.
