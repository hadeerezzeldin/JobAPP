# JopApp.API

> A LinkedIn-like Web API built with ASP.NET Core using Onion Architecture, Entity Framework Core, and JWT Authentication.

## 🚀 Overview
**JopApp.API** is a RESTful Web API that allows users to create professional profiles including **Education**, **Experience**, **Projects**, **Languages**, **Organizations**, and **Certificates**.  
Users can also search for jobs based on their preferences.  
The project is built with **Onion Architecture** for clean separation of concerns and uses **ASP.NET Identity** with **JWT** for authentication.

---

## ✨ Key Features
- 🔐 User registration and login with ASP.NET Identity & JWT.
- 👤 Full profile management (Create, Update, Delete, View).
- 🧩 CRUD operations for: Education, Experience, Projects, Languages, Organizations, and Certificates.
- 🔎 Job & profile search with keyword filtering.
- 🧱 Clean architecture using Onion pattern.
- 🧰 Repository, Service, and UnitOfWork patterns.
- 📘 API documentation via Swagger UI.

---

## 🧩 Architecture Overview
The solution is structured following **Onion Architecture** principles for maintainability and scalability.

**Layers:**
1. **Presentation / API Layer** — Controllers, DTOs, ViewModels.  
2. **Application / Service Layer** — Business logic & service interfaces.  
3. **Domain Layer** — Core entities, value objects, domain interfaces.  
4. **Infrastructure Layer** — EF Core DbContext, repositories, Identity, external integrations.  

This structure ensures that the **Domain layer** remains independent of infrastructure or external frameworks.

---

## 🛠️ Technologies Used
- **.NET (ASP.NET Core Web API)**
- **C#**
- **Entity Framework Core (Code First)**
- **ASP.NET Core Identity**
- **JWT Bearer Authentication**
- **SQL Server**
- **AutoMapper**
- **Swagger / Swashbuckle**
- **FluentValidation** *(optional)*

---

## ⚙️ Prerequisites
- .NET SDK (latest compatible version)
- SQL Server or LocalDB
- EF Core CLI tools *(optional)*
- Postman or any REST client for testing

---

## 🔧 Configuration (`appsettings.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=HADEER_EZZELDIN;Initial Catalog=JopApp;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
  },
  "JwtSettings": {
    "SecretKey": "THISisA_SUPER_LONG_SECRET_KEY_123456789!",
    "Issuer": "http://localhost:5089/",
    "Audience": "http://localhost:4200",
    "ExpiryMinutes": 1440
  }
}


🧭 Getting Started
1️⃣ Clone the repository
git clone <repo-url>
cd JopApp.API

2️⃣ Apply migrations and create the database
dotnet ef database update --project JopApp.Infrastructure --startup-project JobAPP.API

3️⃣ Run the API
dotnet run

4️⃣ Open Swagger UI

Visit:
👉 https://localhost:{PORT}/swagger
to explore and test the API endpoints interactively.

🔐 Authentication

The API uses JWT Authentication with ASP.NET Identity.
After successful login, include your token in the header of secured requests:

Authorization: Bearer <your-jwt-token>

Example: Login Request
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "YourPassword123!"
}


Response:

{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6..."
}

🧠 Development Tips

Keep business logic inside Services, not Controllers.

Use DTOs and AutoMapper to isolate entities from external exposure.

Write Unit Tests for the main business logic.

Seed data for quick local testing.

📂 File Uploads

Files are saved in wwwroot/uploads by default.

Validate file type and size before saving.

Use Azure Blob Storage or AWS S3 for production environments.

🤝 Contributing

Contributions are welcome!
Please open a Pull Request or create an Issue to discuss proposed changes.

📄 License

This project is licensed under the MIT License.

📬 Contact

For inquiries or contributions, feel free to reach out or open an issue on GitHub.
If you’d like a version with Docker setup, Postman collection, or GitHub Actions CI/CD workflow, I can help generate one.

