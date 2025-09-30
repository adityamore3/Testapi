# 🛠 Testapi - ASP.NET Core 9 Web API

[![.NET](https://img.shields.io/badge/.NET-9-blue)](https://dotnet.microsoft.com/) [![License](https://img.shields.io/badge/License-MIT-green)](LICENSE)

A lightweight **ASP.NET Core 9 Web API** demonstrating:

- 🔑 JWT authentication with role-based authorization  
- 🧑‍💼 Employee CRUD operations (in-memory database using EF Core)  
- ⚡ Minimal, clean architecture suitable for learning or small projects  

---

## ✨ Features

- **JWT Authentication**
  - Login endpoint `/api/Auth/login` generates a JWT token.  
  - Protected endpoints require the `Manager` role.  

- **Employee Management**
  - `GET /api/Employee` - List all employees (open)  
  - `GET /api/Employee/{id}` - Get employee by ID (open)  
  - `POST /api/Employee` - Create employee (Manager only)  
  - `PUT /api/Employee/{id}` - Update employee (Manager only)  
  - `DELETE /api/Employee/{id}` - Delete employee (Manager only)  

- **In-Memory Database**
  - Uses EF Core InMemory — no external database required.  

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)  
- API client: Postman, VS Code REST Client, etc.  

### Installation

```bash
git clone https://github.com/<your-username>/Testapi.git
cd Testapi
dotnet restore
dotnet run
The console will display the host URL, e.g., https://localhost:5001

Use this URL in your API client or .http file.

🔐 Usage
1. Login
http
Copy code
POST /api/Auth/login
Content-Type: application/json

{
  "username": "manager",
  "password": "password123"
}
Response:

json
Copy code
{
  "token": "<JWT_TOKEN_HERE>"
}
2. Use JWT Token
Add the token in the Authorization header for protected endpoints:

makefile
Copy code
Authorization: Bearer <JWT_TOKEN_HERE>
🧑‍💼 Employee Endpoints
Endpoint	Method	Role Required
/api/Employee	GET	Open
/api/Employee/{id}	GET	Open
/api/Employee	POST	Manager
/api/Employee/{id}	PUT	Manager
/api/Employee/{id}	DELETE	Manager

⚡ Testing with .http File
http
Copy code
# Set your local host URL (from dotnet run console output)
@Testapi_HostAddress = {{your_local_host_here}}
@jwtToken = 

### Get All Employees
GET {{Testapi_HostAddress}}/api/Employee
Accept: application/json

### Create Employee (Requires Auth)
POST {{Testapi_HostAddress}}/api/Employee
Authorization: Bearer {{jwtToken}}
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john.doe@test.com",
  "department": "HR",
  "dateOfJoining": "2023-01-01"
}
Replace @Testapi_HostAddress with the host URL from the console.
Copy the token from login into @jwtToken for protected endpoints.

📝 Notes
Data is stored in-memory — it resets when the API restarts.

JWT token is dynamically generated — no hardcoded tokens.

Localhost port may vary — check console output when running the API.

📄 License
MIT License 

