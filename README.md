# 🚀 AppMonitor

![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-14.0-blue)
![Build](https://img.shields.io/badge/build-passing-brightgreen)

Um sistema de monitoramento de **APIs em tempo real**, construído com **.NET 8**, **EF Core** e **PostgreSQL**.

Com o AppMonitor, você pode:
- Monitorar endpoints de APIs externas.
- Registrar status e tempo de resposta.
- Gerar alertas caso algum endpoint fique fora do ar.
- Visualizar gráficos de status e histórico de endpoints.

---

## 🏗 Tecnologias

- **.NET 8**
- **C#**
- **Entity Framework Core 8**
- **PostgreSQL**
- **BackgroundWorker** para monitoramento contínuo
- **Swagger** para documentação da API
- Estrutura modular: `Domain`, `Application`, `Infrastructure`, `API`.

---

## 📁 Estrutura do Projeto

src/
├── AppMonitor.Api -> API + Controllers + Swagger
├── AppMonitor.Application -> Serviços de monitoramento
├── AppMonitor.Domain -> Entidades e interfaces
├── AppMonitor.Infrastructure -> DbContext, Repositories, Migrations


---

## ⚙ Configuração

No `appsettings.json` da API, configure sua conexão PostgreSQL:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=5432;Database=AppMonitor;User Id=postgres;Password=995736;"
}

▶️ Rodando o Projeto

Restaurar pacotes:
dotnet restore

Criar ou atualizar o banco de dados:
dotnet ef database update -p src/AppMonitor.Infrastructure/AppMonitor.Infrastructure.csproj -s src/AppMonitor.Api/AppMonitor.Api.csproj

Executar a API:
dotnet run --project src/AppMonitor.Api/AppMonitor.Api.csproj

Acesse a documentação em http://localhost:5102/swagger

💡 Contribuição

Contribuições são bem-vindas!
Abra issues, envie pull requests ou ideias para melhorar a versão PRO com notificações via RabbitMQ e gráficos avançados.

👨‍💻 Autor

Pedro Pereira Alves
LinkedIn