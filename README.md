# Student Enrollment API

A robust and scalable **ASP.NET Core Web API** for managing the entire student enrollment workflow including personal details, document verification, course allocation, and fee processing.

---

## 🚀 Features

✅ Student Registration (Personal + Academic details)
✅ Document Upload & Verification (Aadhar, Marksheet, Community Certificate)
✅ Payment & Fee Processing Module
✅ Program/Course Allocation
✅ Acknowledgment / Receipt Generation
✅ Dashboard APIs for live + old data
✅ Real‑time Data Auto‑Refresh Support
✅ JWT‑based Authentication & Authorization (optional)
✅ RESTful API Standards
✅ Follows Clean Architecture & Repository Pattern *(if implemented)*

---

## 🛠 Tech Stack

| Technology                | Description                        |
| ------------------------- | ---------------------------------- |
| **ASP.NET Core**          | Backend Web API Framework          |
| **Entity Framework Core** | ORM for database access            |
| **SQL Server**            | Primary Database                   |
| **C#**                    | Backend Language                   |
| **JWT Auth**              | Secure authentication *(optional)* |
| **Swagger / Postman**     | API Documentation & Testing        |

---

## 📂 Project Structure (Expected)

```
StudentEnrollmentAPI/
 ├── Controllers/
 ├── Models/
 ├── DTOs/
 ├── Data/
 │   ├── ApplicationDbContext.cs
 ├── Services/
 ├── Repositories/
 ├── Migrations/
 ├── appsettings.json
 ├── Program.cs
 └── Startup.cs (if .NET 5 or older)
```

---

## ⚙️ Setup & Installation

### 1️⃣ Clone the Repository

```bash
git clone https://github.com/naveenkumar-vincent/student-enrollment-api.git
cd student-enrollment-api
```

### 2️⃣ Update Database Connection

Modify **appsettings.json** with your SQL Server connection:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=StudentEnrollmentDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### 3️⃣ Apply Migrations & Create Database

```bash
dotnet ef database update
```

### 4️⃣ Run the Project

```bash
dotnet run
```

OR via Visual Studio ▶️

---

## 📡 API Documentation

Use Swagger UI when project runs:

```
https://localhost:<port>/swagger
```

### Example Endpoints

| Method | Endpoint             | Description       |
| ------ | -------------------- | ----------------- |
| POST   | `/api/students`      | Register student  |
| GET    | `/api/students`      | Get all students  |
| GET    | `/api/students/{id}` | Get student by ID |
| PUT    | `/api/students/{id}` | Update student    |
| DELETE | `/api/students/{id}` | Delete student    |

---

## 🧪 Testing

Use **Postman**, **Swagger**, or API testing tools.

---

## 📦 Deployment

Supports deployment to

* IIS
* Azure App Services
* Docker *(future support)*

To publish:

```bash
dotnet publish -c Release
```

---

## 🔐 Environment & Secrets

Do **NOT** push these files:

```
appsettings.Development.json
.env
```

> Store secrets securely via Azure Key Vault or User‑Secrets.

---

## 🤝 Contribution Guidelines

* Create a feature branch before making changes
* Follow meaningful commit messages
* Submit Pull Requests

---

## 🧾 License

This project is licensed under MIT (or update if needed).

---

## 👤 Author

**Naveen Kumar Vincent**
Backend Developer
GitHub: [https://github.com/naveenkumar-vincent](https://github.com/naveenkumar-vincent)

---

## ⭐ Show Support

If you like this project

```
⭐ Star the repository
```

More features coming soon 🚀

---

> Feel free to raise issues or feature requests!
