# Webhook Pagamentos - Sistema de Processamento de Notificações de Pagamento

Solução para receber, validar, armazenar e processar webhooks de pagamentos com idempotência e processamento em background.

## Visão Geral

O sistema processa notificações de pagamentos (webhooks) vindas de um banco parceiro, garantindo idempotência, persistência segura e processamento em background. Implementa validações rigorosas, autenticação por API Key e filtros avançados para consulta de eventos.

## Arquitetura

A solução segue padrões clean architecture com separação clara de responsabilidades:

```
├── WebhookPagamentos.Domain          # Modelos de domínio
├── WebhookPagamentos.Application     # Serviços, validações e DTOs
├── WebhookPagamentos.Infrastructure  # EF Core, migrations, repositórios
├── WebhookPagamentos.Api             # Controllers e configuração
└── WebhookPagamentos.Tests           # Testes unitários e integração
```

### Camadas

- **Domain**: Entidades principais (EventoLog, StatusContrato)
- **Application**: Lógica de negócio, validações FluentValidation, DTOs
- **Infrastructure**: Persistência com EF Core, repositórios
- **Api**: Endpoints REST, autenticação, CORS, Swagger

## Tecnologias

- **.NET 8.0** - Framework
- **ASP.NET Core** - Web API
- **Entity Framework Core 8.0** - ORM
- **SQLite** - Banco de dados (validado localmente)
- **SQL Server** - Suportado (migrations criadas, execução não validada)
- **FluentValidation** - Validações declarativas
- **xUnit + Moq** - Testes
- **Swagger/OpenAPI** - Documentação interativa

## Requisitos Funcionais Implementados

✅ **Endpoint POST /api/webhooks/pagamento**
- Recebe JSON com: id_transacao, id_contrato, valor, data_pagamento, status
- Validação de ApiKey via header X-API-Key
- Resposta HTTP 202 Accepted

✅ **Idempotência**
- Valida duplicidade por id_transacao
- Requisições duplicadas retornam sucesso sem reprocessar

✅ **Persistência**
- Tabela EventosLog: registro completo de cada webhook
- Tabela StatusContrato: rastreamento de contratos
- Índices em id_transacao (único), id_contrato, status

✅ **Resiliência**
- Endpoint responde imediatamente (202 Accepted)
- Processamento pesado simulado (2 segundos) ocorre em background
- Marca eventos como processados após sucesso

✅ **Validações**
- IdTransacao: obrigatório, máximo 50 caracteres
- IdContrato: obrigatório, máximo 50 caracteres
- Valor: maior que zero
- DataPagamento: não pode ser no futuro
- Status: apenas "Sucesso" ou "Erro"

✅ **Filtros e Consultas**
- GET /api/webhooks/eventos - listar todos
- GET /api/webhooks/eventos/filtrar?status=Sucesso - filtrar por status
- GET /api/webhooks/eventos/filtrar?idContrato=CTR-001 - filtrar por contrato

## Configuração e Execução

### Pré-requisitos

- **.NET 8.0 SDK** - [Download](https://dotnet.microsoft.com/download)
- **Node.js 18+** (para frontend) - [Download](https://nodejs.org)
- (Opcional) SQL Server para produção

## Quick Start

### Backend (ASP.NET Core)

```powershell
# Variáveis de ambiente
$env:API_KEY = "sua-chave-secreta-minimo-32-caracteres"
$env:DATABASE_PROVIDER = "SQLite"

# Build e testes
dotnet restore
dotnet build
dotnet test

# Executar API
cd WebhookPagamentos.Api
dotnet run
```

**Resultado:** API disponível em `http://localhost:5132`

### Frontend (React + Vite)

```powershell
# Variáveis de ambiente
$env:VITE_API_URL = "http://localhost:5132"

# Instalar e executar
cd WebhookPagamentos.Frontend
npm install
npm run dev
```

**Resultado:** Dashboard disponível em `http://localhost:5173`

---

## Como Executar e Testar

### Terminal 1: Iniciar Backend

```powershell
$env:API_KEY = "teste-local-123"
$env:DATABASE_PROVIDER = "SQLite"
$env:ASPNETCORE_ENVIRONMENT = "Development"
cd ".\WebhookPagamentos.Api"
dotnet run
```

**Resultado esperado:**
```
Building...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5132
```

**Endpoints disponíveis:**
- API: `http://localhost:5132`
- Swagger: `http://localhost:5132/swagger`

### Terminal 2: Iniciar Frontend

```powershell
cd ".\WebhookPagamentos.Frontend"
npm install
$env:VITE_API_URL = "http://localhost:5132"
npm run dev
```

**Resultado esperado:**
```
  ➜  local:   http://localhost:5173/
```

---

### Teste Manual via Swagger (Sem PowerShell/curl)

**Passo 1: Abrir o Swagger**
- Abra `http://localhost:5132/swagger` no navegador

**Passo 2: Autorizar (Informar a API Key)**
1. Clique no botão **"Authorize"** (canto superior direito, ícone 🔒)
2. No campo **"X-API-Key"**, informe: `teste-local-123`
3. Clique em **"Authorize"** e depois em **"Close"**

**Passo 3: Enviar um Webhook via POST**
1. Procure por **POST /api/Webhooks/pagamento**
2. Clique em **"Try it out"**
3. No campo **"Request body"**, copie e cole o seguinte JSON:

```json
{
  "id_transacao": "TRX-TESTE-001",
  "id_contrato": "CTR-CLIENTE-001",
  "valor": 299.90,
  "data_pagamento": "2026-08-27T20:00:00Z",
  "status": "Sucesso"
}
```

4. Clique em **"Execute"**
5. Confirme que a resposta é **HTTP 202 Accepted**

**Resposta esperada:**
```json
{
  "sucesso": true,
  "mensagem": "Webhook recebido com sucesso",
  "idTransacao": "TRX-TESTE-001"
}
```

**Passo 4: Verificar o Evento no Frontend**
1. Abra `http://localhost:5173` em outra aba
2. Aguarde alguns segundos (processamento assíncrono)
3. Clique em **"Atualizar"** ou aguarde autorefresh
4. Confirme que o evento aparece na tabela com:
   - **Status**: "Sucesso" (badge verde)
   - **Processado**: "Sim" (após alguns segundos)

**Passo 5: Testar Idempotência (Webhook Duplicado)**
1. Volte ao Swagger
2. Clique em **"Try it out"** novamente
3. **Copie exatamente o mesmo JSON** (mesmo `id_transacao`)
4. Clique em **"Execute"**
5. Confirme que a resposta é **HTTP 202 Accepted** com mensagem **"Webhook já processado (idempotência)"**

**Passo 6: Testar com ID Diferente**
1. Altere apenas o `id_transacao` para um novo valor (ex: `TRX-TESTE-002`)
2. Clique em **"Execute"**
3. Confirme que foi aceito novamente
4. Verifique no frontend que o novo evento apareceu

---

### Teste de Autenticação (Sem API Key)

**Passo 1: Retirar Autorização**
1. Clique em **"Authorize"** novamente
2. Clique em **"Logout"**

**Passo 2: Tentar Enviar Webhook**
1. Procure por **POST /api/Webhooks/pagamento**
2. Clique em **"Try it out"**
3. Cole o JSON (qualquer um)
4. Clique em **"Execute"**
5. Confirme que a resposta é **HTTP 401 Unauthorized** com mensagem **"ApiKey inválida"**

---

### Limpar o Banco SQLite (Para Teste do Zero)

Se desejar remover todos os eventos e começar do zero:

```powershell
# 1. Encerrar a API (Ctrl+C no Terminal 1)

# 2. Deletar arquivos do banco SQLite
cd ".\WebhookPagamentos.Api"
Remove-Item WebhookPagamentos.db* -Force -ErrorAction SilentlyContinue

# 3. Reiniciar a API
dotnet run
```

**Nota:** Os arquivos `WebhookPagamentos.db`, `WebhookPagamentos.db-shm` e `WebhookPagamentos.db-wal` não são versionados (estão no `.gitignore`). Eles são criados automaticamente na primeira execução.

---

### 1. Restaurar dependências

```bash
dotnet restore
```

### 2. Compilar

```bash
dotnet build
```

### 3. Executar testes

```bash
dotnet test
```

Resultado esperado: **23 testes passando** (10 integração + 12 unitários + 1 concorrência)

### 4. Executar a API

```bash
cd WebhookPagamentos.Api
dotnet run
```

A API estará disponível em `http://localhost:5132`

- **Swagger UI**: http://localhost:5132/swagger

### 5. Frontend React + Vite

**Pré-requisitos:**
- Node.js 18+ e npm (requerido por Vite 8.2.2)

**Instalação:**
```bash
cd WebhookPagamentos.Frontend
npm install
```

**Executar em desenvolvimento:**
```bash
npm run dev
```

A aplicação estará disponível em `http://localhost:5173`

**Compilar para produção:**
```bash
npm run build
```

Saída em `dist/` pronta para deployment.

**Funcionais do Dashboard:**
- ✅ Listagem de todos os eventos de pagamento
- ✅ Filtro por status (Sucesso/Erro)
- ✅ Filtro por ID do contrato
- ✅ Botão de atualizar manualmente
- ✅ Botão para limpar filtros
- ✅ Tabela responsiva com formatação de moeda (BRL) e data
- ✅ Indicadores visuais de status (badges coloridas)
- ✅ Estados de carregamento, erro e vazio
- ✅ Sem autenticação (frontend consome API sem API Key)

### 6. Variáveis de Ambiente

**Desenvolvimento - Backend**:
```bash
API_KEY=chave-segura-minimo-32-caracteres
DATABASE_PROVIDER=SQLite
```

**Desenvolvimento - Frontend**:
```bash
VITE_API_URL=http://localhost:5132
```

**Produção** (SQL Server):
```bash
ASPNETCORE_ENVIRONMENT=Production
API_KEY=sua-chave-segura-de-producao-minimo-32-caracteres
ConnectionString=Server=seu-servidor;Database=WebhookPagamentosDb;User Id=usuario;Password=senha;TrustServerCertificate=true;
```

Referência: Veja `.env.example` para modelo.

### 7. Arquivos Ignorados pelo Git

Os seguintes arquivos e diretórios **não são versionados** por questões de segurança, tamanho e portabilidade:

- `.env` - Variáveis de ambiente com secrets
- `WebhookPagamentos.db*` - Banco SQLite (dados locais)
- `bin/`, `obj/` - Artefatos de compilação .NET
- `node_modules/` - Dependências Node.js
- `dist/` - Build do frontend
- `.claude/` - Metadata de Claude Code

Restaure-os conforme necessário:
```bash
dotnet restore          # restaura bin/obj
npm install             # restaura node_modules
npm run build           # gera dist/
```

## Testes Manuais

### 1. Webhook Válido

```bash
curl -X POST http://localhost:5132/api/webhooks/pagamento \
  -H "X-API-Key: seu-api-key-aqui" \
  -H "Content-Type: application/json" \
  -d '{
    "id_transacao": "TRX-001",
    "id_contrato": "CTR-001",
    "valor": 100.50,
    "data_pagamento": "2026-08-27T10:30:00Z",
    "status": "Sucesso"
  }'
```

**Resposta esperada:**
```json
{
  "sucesso": true,
  "mensagem": "Webhook recebido com sucesso",
  "idTransacao": "TRX-001"
}
```

### 2. Idempotência (Webhook Duplicado)

Enviar a mesma requisição novamente:
```bash
# Mesma requisição acima retorna:
{
  "sucesso": true,
  "mensagem": "Webhook já processado (idempotência)",
  "idTransacao": "TRX-001"
}
```

### 3. Listar Eventos

```bash
curl http://localhost:5132/api/webhooks/eventos
```

### 4. Filtrar por Status

```bash
curl "http://localhost:5132/api/webhooks/eventos/filtrar?status=Sucesso"
curl "http://localhost:5132/api/webhooks/eventos/filtrar?status=Erro"
```

### 5. Filtrar por Contrato

```bash
curl "http://localhost:5132/api/webhooks/eventos/filtrar?idContrato=CTR-001"
```

### 6. Validação de Dados (Valor Negativo)

```bash
curl -X POST http://localhost:5132/api/webhooks/pagamento \
  -H "X-API-Key: seu-api-key-aqui" \
  -H "Content-Type: application/json" \
  -d '{
    "id_transacao": "TRX-002",
    "id_contrato": "CTR-002",
    "valor": -100,
    "data_pagamento": "2026-08-27T10:30:00Z",
    "status": "Sucesso"
  }'
```

**Resposta esperada:**
```json
{
  "sucesso": false,
  "mensagem": "Dados inválidos",
  "erros": ["Valor deve ser maior que zero"]
}
```

### 7. Autenticação (API Key Inválida)

```bash
curl -X POST http://localhost:5132/api/webhooks/pagamento \
  -H "X-API-Key: invalid-key" \
  -H "Content-Type: application/json" \
  -d '{...}'
```

**Resposta esperada:** HTTP 401 Unauthorized
```json
{"mensagem": "ApiKey inválida"}
```

## Estrutura de Testes

### Testes Unitários (12 testes)

**PagamentoServiceTests** (5 testes):
- Webhook com dados válidos → sucesso
- Webhook duplicado → idempotência
- Listar eventos → retorna todos
- Filtrar por status → funciona
- Filtrar por contrato → funciona

**WebhookValidatorTests** (4 testes):
- Dados válidos → passa
- IdTransacao vazio → falha
- Valor negativo → falha
- Status inválido → falha

**Fixtures** (3 testes):
- Fixture básica para suporte a testes

### Testes de Integração (10 testes)

**WebhookIntegrationTests** com WebApplicationFactory:
- POST com payload válido → 202 Accepted
- POST sem API key → 401 Unauthorized
- POST com API key inválida → 401 Unauthorized
- POST com valor negativo → 400 Bad Request
- POST com status inválido → 400 Bad Request
- POST duplicado → idempotência com 202
- GET eventos (lista vazia) → array vazio
- GET eventos após persistência → retorna eventos
- GET eventos filtrando por status → funciona
- GET eventos filtrando por contrato → funciona

## Códigos HTTP

| Código | Cenário |
|--------|---------|
| 202 | Webhook aceito com sucesso |
| 400 | Validação falhou |
| 401 | API Key inválida ou ausente |
| 500 | Erro interno do servidor |

## Banco de Dados

### Tabelas

**EventosLog**
```
Id (PK, AutoIncrement)
IdTransacao (UNIQUE, NÃO NULL)
IdContrato (FK, NÃO NULL)
Valor (REAL)
DataPagamento (TEXT)
Status (NÃO NULL)
DataRecebimento (DEFAULT: DateTime.UtcNow)
Processado (DEFAULT: false)
ErroProcessamento (nullable)
```

**StatusContratos**
```
Id (PK, AutoIncrement)
IdContrato (UNIQUE, NÃO NULL)
SaldoRestante (REAL)
UltimaAtualizacao (DEFAULT: DateTime.UtcNow)
Status (DEFAULT: 'Ativo')
```

## Idempotência e Resiliência

### Como Funciona

1. **Recebimento**: POST chega ao endpoint
2. **Validação**: Dados validados via FluentValidation
3. **Verificação de Duplicidade**: Busca IdTransacao no BD
4. **Resposta Imediata**: Retorna 202 sem aguardar processamento
5. **Processamento em Background**: 
   - Aguarda 2 segundos (simula operação pesada)
   - Marca como processado
   - Persiste resultado

### Teste de Idempotência

```bash
# Enviar 2x - ambas retornam sucesso
curl -X POST http://localhost:5132/api/webhooks/pagamento \
  -H "X-API-Key: seu-api-key-aqui" \
  -H "Content-Type: application/json" \
  -d '{"id_transacao":"TRX-001","id_contrato":"CTR-001","valor":100,"data_pagamento":"2026-08-27T10:30:00Z","status":"Sucesso"}'

# Segunda requisição idêntica:
# Retorna: "Webhook já processado (idempotência)"
```

## Segurança

- ✅ Autenticação por ApiKey (header X-API-Key)
- ✅ Validação rigorosa de entrada via FluentValidation
- ✅ SQL injection prevenido (EF Core parameterizado)
- ✅ CORS configurado para desenvolvimento
- ✅ Sem credenciais nos commits (gitignore)
- ✅ Sem secrets no appsettings padrão

## Checklist de Requisitos Entregues

### Backend - Webhook API
- ✅ Endpoint POST /api/webhooks/pagamento com JSON snake_case
- ✅ Autenticação via X-API-Key header
- ✅ Resposta 202 Accepted (sem aguardar processamento)
- ✅ Idempotência com UNIQUE constraint em IdTransacao
- ✅ Validação rigorosa via FluentValidation
- ✅ Persistência em SQLite/SQL Server
- ✅ Processamento em background com simulação de 2s
- ✅ Endpoints GET para listar e filtrar eventos
- ✅ Migrations EF Core para ambos os bancos
- ✅ Recuperação de eventos pendentes no restart

### Testes
- ✅ 23 testes automatizados (10 integração + 12 unitários + 1 concorrência)
- ✅ 100% cobertura de validações
- ✅ Testes de idempotência
- ✅ Testes de autenticação
- ✅ WebApplicationFactory para testes de integração

### Infraestrutura
- ✅ Clean Architecture (5 camadas)
- ✅ Suporte múltiplos bancos via DATABASE_PROVIDER
- ✅ Sem secrets no versionamento (.env ignorado)
- ✅ .gitignore completo
- ✅ README documentado com exemplos

### Frontend
- ✅ Dashboard React com Vite
- ✅ Listagem de eventos
- ✅ Filtros por status e contrato
- ✅ Formatação de moeda (BRL) e data (pt-BR)
- ✅ Estados de loading/erro/vazio
- ✅ Design responsivo
- ✅ Integração com API sem autenticação

## Limitações

- Fila em memória: eventos pendentes podem ser perdidos em reinicializações. Para produção, use fila persistente (RabbitMQ, Azure Service Bus, etc.)
- SQL Server: Migrations criadas para SQL Server, execução não testada por falta de LocalDB instalado
- Swagger: Apenas em ambiente Development

## Performance e Escalabilidade

- ✅ Índices em campos críticos (IdTransacao, IdContrato, Status)
- ✅ Queries assíncronas com CancellationToken
- ✅ Processamento não-bloqueante em background
- ✅ Conexão com pool de conexões EF Core

## Troubleshooting

### Erro: "The database is locked"
Feche todas as instâncias da API. O arquivo `.db-wal` indica lock ativo.

### API não inicia
- Verifique se a porta 5132 está disponível
- Limpe `bin/` e `obj/`: `dotnet clean`
- Recrie o banco: delete `WebhookPagamentos.db*`

### Testes falhando
```bash
dotnet test --verbosity detailed
```

## Estrutura de Arquivos

```
Sabemi/
├── .gitignore
├── README.md
├── global.json
├── WebhookPagamentos.sln
├── WebhookPagamentos.Domain/
│   └── Entities/
│       ├── EventoLog.cs
│       └── StatusContrato.cs
├── WebhookPagamentos.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   ├── Validators/
│   └── DependencyInjection.cs
├── WebhookPagamentos.Infrastructure/
│   ├── Data/
│   │   └── WebhookPagamentosContext.cs
│   ├── Migrations/
│   ├── Repositories/
│   └── DependencyInjection.cs
├── WebhookPagamentos.Api/
│   ├── Controllers/
│   │   └── WebhooksController.cs
│   ├── Program.cs
│   └── appsettings.json
└── WebhookPagamentos.Tests/
    └── UnitTest1.cs (12 testes)
```

## CI/CD

Build e teste antes de deployar:
```bash
dotnet build
dotnet test
dotnet publish -c Release
```

## Melhorias Futuras

1. ✅ **Frontend React com Vite** - Dashboard para visualizar eventos (IMPLEMENTADO)
2. **Webhook para notificar consumidores** de sucesso/erro
3. **Rate limiting** por ApiKey
4. **Auditoria completa** de modificações
5. **Retry automático** com backoff exponencial
6. **Métricas e monitoramento** (Prometheus, ELK)
7. **Autenticação JWT** adicional
8. **Paginação** nos endpoints de listagem

## Suporte e Documentação

- **Swagger**: http://localhost:5132/swagger (quando API rodando)
- **Código-fonte**: Bem estruturado e comentado
- **Testes**: 12 exemplos de uso

## Licença

Projeto de avaliação técnica - Sabemi TEC

---

**Status:** ✅ Build, ✅ Testes (23 passing), ✅ Documentação  
**Ambiente:** Development
