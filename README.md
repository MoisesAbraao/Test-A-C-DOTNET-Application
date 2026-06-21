# Gerenciador de Endereços

## Objetivo do Teste

Desenvolver uma aplicação web em C# que permita ao usuário realizar login e gerenciar um CRUD de endereços, ele poderá inserir o endereço manualmente ou informar um CEP para aplicação buscar os dados do endereço através da integração com a API do ViaCEP (https://viacep.com.br/), além disso ele também poderá exportar os seus endereços salvos para um arquivo CSV.

---

## Requisitos do Sistema

### Autenticação
- Autenticação de usuário com validação de credenciais
- Redirecionamento para a página de endereços após login bem-sucedido

### CRUD de Endereços
- Permitir que o usuário adicione, visualize, edite e exclua endereços
- Cada endereço deve conter: CEP, logradouro, complemento (opcional), bairro, cidade, UF e número
- Permitir que o usuário exporte seus endereços salvos para um arquivo CSV

### Banco de Dados
- **Tabela Usuários:** Id, Nome, Usuário, Senha
- **Tabela Endereços:** Id, CEP, Logradouro, Complemento, Bairro, Cidade, UF, Número, Id do Usuário

---

## Screenshots

### Login
![Login](docs/screenshots/01-login.png)

### Lista de Endereços (vazia)
![Lista vazia](docs/screenshots/02-lista-vazia.png)

### Cadastro com busca por CEP
![Novo endereço com CEP preenchido automaticamente](docs/screenshots/03-novo-endereco-cep.png)

### Lista de Endereços
![Lista com endereços cadastrados](docs/screenshots/04-lista-enderecos.png)

### Modal de Confirmação de Exclusão
![Modal de exclusão](docs/screenshots/05-modal-exclusao.png)

---

## Pré-requisitos

### .NET 10 SDK

<details>
<summary>🍎 macOS</summary>

Via Homebrew (recomendado):

```bash
brew install dotnet
echo 'export PATH="$PATH:/opt/homebrew/opt/dotnet/bin"' >> ~/.zshrc && source ~/.zshrc
```

Ou baixe o instalador `.pkg` diretamente em [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download) (escolha a versão **macOS Arm64** para chips M1/M2/M3/M4).

</details>

<details>
<summary>🪟 Windows</summary>

Baixe e execute o instalador `.exe` em [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download) (escolha **Windows x64**).

Após instalar, abra um novo terminal e verifique:

```powershell
dotnet --version
```

</details>

<details>
<summary>🐧 Linux (Ubuntu/Debian)</summary>

```bash
# Adiciona o repositório da Microsoft
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# Instala o SDK
sudo apt-get update && sudo apt-get install -y dotnet-sdk-10.0
```

Para outras distribuições, consulte [learn.microsoft.com/dotnet/core/install/linux](https://learn.microsoft.com/dotnet/core/install/linux).

</details>

Verifique a instalação em qualquer sistema:

```bash
dotnet --version   # deve exibir 10.x.x
```

---

### Docker Desktop

Necessário para rodar o SQL Server em contêiner.

| Sistema | Download |
|---------|----------|
| 🍎 macOS (Apple Silicon) | [Docker Desktop para Mac (Apple Chip)](https://www.docker.com/products/docker-desktop/) |
| 🪟 Windows | [Docker Desktop para Windows](https://www.docker.com/products/docker-desktop/) — requer WSL 2 habilitado |
| 🐧 Linux | Instale o **Docker Engine** (sem interface gráfica) via `sudo apt-get install docker.io` no Ubuntu, ou consulte [docs.docker.com/engine/install](https://docs.docker.com/engine/install/) |

> **Windows:** caso não tenha o WSL 2, abra o PowerShell como administrador e execute `wsl --install` antes de instalar o Docker.

Após instalar, verifique:

```bash
docker --version
```

---

## 1. Subir o banco de dados (SQL Server via Docker)

Execute o comando abaixo para iniciar o container do SQL Server (apenas na primeira vez — nas próximas basta iniciar o Docker Desktop):

```bash
docker run \
  -e "ACCEPT_EULA=1" \
  -e "MSSQL_SA_PASSWORD=Senha@123" \
  -e "MSSQL_PID=Developer" \
  -p 1433:1433 \
  --name sqlserver-addressmanager \
  -d mcr.microsoft.com/azure-sql-edge
```

> A imagem pesa ~1.5 GB e é baixada apenas na primeira execução.

Para verificar se o container está rodando:

```bash
docker ps --filter name=sqlserver-addressmanager
```

Para parar e reiniciar o container nas próximas vezes:

```bash
docker stop sqlserver-addressmanager   # parar
docker start sqlserver-addressmanager  # reiniciar
```

---

## 2. Rodar a aplicação

```bash
cd AddressManager
dotnet restore
dotnet run
```

Acesse no navegador: **http://localhost:5050**

> **Por que porta 5050?** O macOS (Monterey em diante) reserva a porta 5000 para o AirPlay Receiver, impedindo o app de subir na porta padrão do ASP.NET. A porta está configurada em `Properties/launchSettings.json`.

> Na **primeira execução**, o banco de dados e as tabelas são criados automaticamente pelo Entity Framework Core, e um usuário padrão é inserido.

---

## 3. Login padrão

| Campo   | Valor      |
|---------|------------|
| Usuário | `admin`    |
| Senha   | `admin123` |

---

## Funcionalidades

- **Autenticação** — login com validação de credenciais e sessão por cookie
- **CRUD de Endereços** — cadastrar, listar, editar e excluir endereços
- **Busca por CEP** — preenche o formulário automaticamente via [API ViaCEP](https://viacep.com.br/)
- **Exportar CSV** — baixa todos os endereços do usuário em arquivo `.csv`

---

## Estrutura do projeto

```
AddressManager/
├── Controllers/
│   ├── AccountController.cs       # Login e logout
│   └── AddressesController.cs     # CRUD, busca CEP e exportação CSV
├── Data/
│   ├── ApplicationDbContext.cs    # Contexto do Entity Framework
│   └── DbSeeder.cs                # Insere o usuário padrão na primeira execução
├── Models/
│   ├── User.cs                    # Entidade Usuário
│   ├── Address.cs                 # Entidade Endereço
│   └── ViewModels/                # Modelos para as telas de login e formulário
├── Services/
│   └── ViaCepService.cs           # Integração com a API ViaCEP
├── Views/
│   ├── Account/Login.cshtml       # Tela de login
│   └── Addresses/                 # Telas de listagem, cadastro e edição
├── Scripts/
│   └── create_tables.sql          # Script SQL de criação das tabelas
├── Program.cs                     # Configuração da aplicação
└── appsettings.json               # String de conexão e configurações
```

---

## String de conexão

Definida em `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=AddressManager;User Id=sa;Password=Senha@123;TrustServerCertificate=True;"
}
```

---

## Script SQL das tabelas

O script de criação manual das tabelas está em `Scripts/create_tables.sql`. Ele não é necessário para rodar a aplicação (o EF Core cria as tabelas automaticamente), mas está disponível para consulta ou execução manual em um banco existente.
