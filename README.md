
# 📝 Tarefas API
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)


API REST para gerenciamento de **tarefas e usuários**, construída em **ASP.NET Core** com **Entity Framework Core** e banco de dados **SQL Server**. Fornece endpoints para operações de CRUD em tarefas e usuários, com relacionamento entre eles.

##  Pré-requisitos

-   .NET 6 SDK ou superior
    
-   SQL Server instalado e rodando
    
-   Ferramenta de migrations (`dotnet ef`) instalada globalmente
    

##  API Endpoints

### Tarefas



```
GET    /api/v1/tarefa           -> Lista todas as tarefas
GET    /api/v1/tarefa/{id}      -> Busca tarefa por ID
POST   /api/v1/tarefa           -> Adiciona nova tarefa (DTO)
PUT    /api/v1/tarefa/{id}      -> Atualiza tarefa existente
DELETE /api/v1/tarefa/{id}      -> Remove tarefa

```

### Usuários



```
GET    /api/v1/usuario          -> Lista todos os usuários
GET    /api/v1/usuario/{id}     -> Busca usuário por ID
POST   /api/v1/usuario          -> Adiciona novo usuário
PUT    /api/v1/usuario/{id}     -> Atualiza usuário existente
DELETE /api/v1/usuario/{id}     -> Remove usuário

```

##  Como rodar

1.  **Clonar repositório**
    


```
git clone https://github.com/miltonjss/tarefas-api.git

```

2.  **Configurar o banco SQL Server** No arquivo `appsettings.json`:
    



```
"ConnectionStrings": {
  "DataBase": "Server=localhost\\SQLEXPRESS;Database=DB_Tarefas;Trusted_Connection=True;TrustServerCertificate=True;"
}

```

3.  **Aplicar as migrations**
    



```
dotnet ef database update

```

4.  **Rodar a API**
    



```
cd tarefas-api
dotnet run

```

5.  **Acessar Swagger**
    

Código

```
https://localhost:7077/swagger

```


    

##  Tecnologias utilizadas

-   ASP.NET Core 
    
-   Entity Framework Core
    
-   SQL Server

    

##  Observações

-   O campo `Status` é um **enum** (`AFazer`, `EmAndamento`, `Concluida`).
    
-   O relacionamento entre `Tarefa` e `Usuario` é tratado no repositório: se o `UsuarioId` não existir, ele é definido como `null`.
    
-   O uso de **DTO** (`CriarTarefaDTO`) garante que o Swagger mostre apenas os campos necessários na criação de tarefas.