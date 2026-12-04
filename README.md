## Passos para inicialização (LER ANTES DE UTILIZAR)

1. Rodar o comando par criação do Container (caso ainda não exista no seu Docker)
``docker docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=xxxxxxxxxxx" -p 1433:1433 --name bd_infnet -d mcr.microsoft.com/mssql/server:2022-latest``
2. Criar a primeira Migration
``powershell Add-Migration SeedInitialData``
3. Criar as tabelas no banco de dados
``powershell Update-Database``
4. Remover o comentário no arquivo "root/Mocks/MockInit" para criar alguns Mocks (linha 13 e 24)
5. Conectar o "Pesquisar de Objetos do SQL Server" do Visual Studio ao "(localdb)\MSSQLLocalDB" criado
   
6. Rodar o sistema, os Mocks já vão estar criados e você poderá utilizar o sistema.

#### Obrigado! 
ᓚᘏᗢ
