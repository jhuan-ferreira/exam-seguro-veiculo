# Seguro de Veiculos

Projeto do exame pratico para calculo e registro de seguro de veiculos.

## Ambiente de implantacao

O projeto foi preparado para implantacao no Azure App Services, usando ASP.NET Core 8 e SQLite para o banco relacional do ambiente de exame. Em producao, a string `ConnectionStrings:DefaultConnection` pode ser trocada por um banco gerenciado, como Azure SQL.

## Arquitetura

- `SeguroVeiculos.Domain`: entidades e calculadora do seguro.
- `SeguroVeiculos.Application`: casos de uso, DTOs, relatorio e contrato de repositorio.
- `SeguroVeiculos.Infrastructure`: persistencia relacional com Dapper e SQLite.
- `SeguroVeiculos.Api`: API HTTP com controllers ASP.NET Core convencionais e tela web simplista de relatorio.
- `SeguroVeiculos.Tests`: testes automatizados do calculo.

## Calculo

- `MARGEM_SEGURANCA = 3%`
- `LUCRO = 5%`
- Taxa de risco: `(Valor do Veiculo * 5) / (2 * Valor do Veiculo)`, interpretada como percentual.
- Premio de risco: `Taxa de Risco * Valor do Veiculo`
- Premio puro: `Premio de Risco * (1 + MARGEM_SEGURANCA)`
- Premio comercial: `Premio Puro * (1 + LUCRO)`

Os valores monetarios do calculo sao truncados em duas casas para reproduzir o exemplo do enunciado: `257,50 * 1,05 = 270,37`.

## Como executar

```powershell
dotnet restore
dotnet test
dotnet run --project src\SeguroVeiculos.Api
```

A tela de relatorio fica na raiz da API:

```text
http://localhost:5000
```

A documentacao Swagger/OpenAPI fica em:

```text
http://localhost:5000/swagger
```

O banco SQLite e as tabelas serao criados automaticamente como `seguro-veiculos.db`.

## Endpoints

Criar seguro:

```http
POST /api/seguros
Content-Type: application/json

{
  "valorVeiculo": 10000,
  "marcaModeloVeiculo": "Honda Civic",
  "nomeSegurado": "Maria Silva",
  "cpfSegurado": "123.456.789-00",
  "idadeSegurado": 35
}
```

Pesquisar seguro:

```http
GET /api/seguros/{id}
```

Relatorio JSON de medias:

```http
GET /api/relatorios/medias-seguros
```

## Mock de segurados

Um arquivo de apoio para JSON Server esta em `mocks/db.json`.

```powershell
npx json-server mocks\db.json --port 3001
```
