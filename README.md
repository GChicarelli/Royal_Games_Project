<h1 align="center" style="color:#7B3FE4;">🎮 Royal Games API</h1>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-ASP.NET_Core-7B3FE4?style=for-the-badge&logo=csharp&logoColor=white">
  <img src="https://img.shields.io/badge/MySQL-Database-7B3FE4?style=for-the-badge&logo=mysql&logoColor=white">
  <img src="https://img.shields.io/badge/Entity_Framework-Core-7B3FE4?style=for-the-badge">
  <img src="https://img.shields.io/badge/JWT-Autenticação-7B3FE4?style=for-the-badge">
  <img src="https://img.shields.io/badge/Swagger-OpenAPI-7B3FE4?style=for-the-badge&logo=swagger&logoColor=white">
</p>

---

## 🛠️ Tecnologias Utilizadas

As principais ferramentas e tecnologias utilizadas no desenvolvimento do projeto:

- **Linguagem:** C# com ASP.NET Core Web API  
- **Banco de Dados:** MySQL (Relacional)  
- **ORM:** Entity Framework Core  
- **Segurança:** Autenticação e autorização utilizando **JWT (JSON Web Token)**  
- **Documentação da API:** Swagger (OpenAPI)

---

## 🏗 Estrutura do Banco de Dados

A aplicação utiliza uma **estrutura relacional normalizada**, garantindo integridade e organização dos dados de inventário e usuários, permitindo uma gestão eficiente do catálogo.

---

## 📊 Modelagem Entidade-Relacionamento (DER)

| Entidade | Descrição |
|---------|-----------|
| **Usuario** | Armazena as credenciais e o status dos usuários do sistema (administradores e colaboradores). |
| **Jogo** | Entidade principal contendo título, preço, descrição, imagem e referências de classificação. |
| **Plataforma** | Identifica em qual plataforma o jogo está disponível. |
| **Genero** | Permite categorizar os jogos por gênero (Ação, RPG, Aventura, etc.). |
| **Classificacao** | Define a classificação indicativa ou faixa etária de cada jogo. |
| **Log_AlteracaoJogo** | Tabela de auditoria para registrar alterações históricas como mudança de nome ou preço. |

---

<p align="center">
  <b style="color:#7B3FE4;">Projeto desenvolvido para fins acadêmicos e de portfólio</b>
</p>
