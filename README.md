<<<<<<< HEAD
# Arena - sistema de reservas de quadras

## Identificação

- **Autora:** Ketley Souza Lopes (trabalho individual)
- **Domínio:** reservas de quadras (futsal, vôlei e beach tennis)

Aplicação ASP.NET Core (MVC e API REST) com PostgreSQL e Entity Framework Core (Code-First). O atendente cadastra quadras e registra reservas em nome dos clientes.

| Projeto | Responsabilidade |
|---|---|
| `src/Arena.Domain` | Entidades, enum, exceções e interfaces dos repositórios |
| `src/Arena.Application` | Serviços com as regras de negócio |
| `src/Arena.Infrastructure` | DbContext, migrations e repositórios |
| `src/Arena.Web` | Telas MVC e API REST |

## Pré-requisitos

- SDK do .NET 10
- Docker Desktop em execução (usado só para o banco)
- Git
- Internet (pacotes NuGet, estilo e fontes das telas)

## Como executar

Na raiz do projeto, em ordem:

```powershell
# 1. Subir o PostgreSQL e aguardar ficar pronto (porta 5434)
docker compose up -d --wait

# 2. Instalar a ferramenta do EF Core (pule se já tiver a versão 10)
dotnet tool install --global dotnet-ef --version 10.*

# 3. Criar as tabelas com a migration
dotnet ef database update --project src/Arena.Infrastructure --startup-project src/Arena.Web

# 4. Iniciar a aplicação
dotnet run --project src/Arena.Web
```

Abra w cadastre primeiro uma quadra e depois faça reservas.

Sem Docker, crie um PostgreSQL local e ajuste `ConnectionStrings:DefaultConnection` em `src/Arena.Web/appsettings.json`. A senha do repositório é apenas um exemplo para uso local.

## Regras de negócio

1. Duas reservas da mesma quadra não se sobrepõem; uma pode começar quando a outra termina.
2. Não é possível criar nem mover uma reserva para o passado.
3. Quadra com reservas não pode ser excluída.
4. O preço por hora é maior que zero e a duração é de pelo menos 1 hora.
5. O valor total (preço por hora × duração) é calculado no servidor. Na edição, só muda se a quadra ou a duração mudarem.
6. Quadra inativa não aceita novas reservas.

7. A reserva deve começar e terminar no mesmo dia, dentro do horário de funcionamento da quadra.

Cada quadra tem capacidade, tipo de piso, horário de funcionamento e foto opcional (JPG ou PNG, até 5 MB, salva em `wwwroot/uploads`).

Além disso, uma reserva já iniciada não pode ser editada, mas pode ser excluída.

## API REST

| Método | Rota | Sucesso | Erros |
|---|---|---|---|
| GET | `/api/reservas` | 200 | |
| GET | `/api/reservas/{id}` | 200 | 404 |
| POST | `/api/reservas` | 201 com `Location` | 400 |
| PUT | `/api/reservas/{id}` | 200 | 400, 404 |
| DELETE | `/api/reservas/{id}` | 200 | 404 |

### Exemplos de requisição

Cadastre antes uma quadra ativa, ajuste o `quadraId` e use uma data futura, sem `Z` nem fuso horário.

`POST /api/reservas`

```json
{
  "quadraId": 1,
  "nomeCliente": "Maria Silva",
  "inicio": "2027-03-15T19:00:00",
  "duracaoHoras": 2
}
```

`PUT /api/reservas/1` (troque `1` pelo id devolvido no POST)

```json
{
  "quadraId": 1,
  "nomeCliente": "Maria Silva",
  "inicio": "2027-03-15T20:00:00",
  "duracaoHoras": 1
}
```

O arquivo `requests.http` traz essas e outras chamadas, para a extensão REST Client do VS Code.

## Limitações conhecidas

- Não há login: use apenas em ambiente local.
=======
# Trabalho-DesenvolvimentoSistemasInformacao
>>>>>>> 89ffe0c27b37a0ae4437c24709041d044c93c0f4
