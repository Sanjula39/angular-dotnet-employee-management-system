# Employee Management System

A full-stack employee management system built with Angular, .NET 8 Web API, and MS SQL Server with stored procedures. Features include employee CRUD operations, department management, JWT authentication, role-based authorization, and an interactive dashboard with charts.

## 🚀 Features

### Backend (.NET 8 Web API)
- **RESTful API** with .NET 8
- **JWT Authentication** with refresh tokens
- **Role-Based Authorization** (Admin, Manager, Employee)
- **Stored Procedures** for all database operations
- **Dapper ORM** for efficient data access
- **BCrypt** password hashing
- **Swagger/OpenAPI** documentation

### Frontend (Angular 17)
- **Angular Material** UI components
- **Responsive Design** with modern UI/UX
- **Interactive Dashboard** with Chart.js visualizations
- **Employee Management** (CRUD operations)
- **Department Management** (CRUD operations)
- **Role-Based Access Control**
- **JWT Token Management** with HTTP interceptors

### Database (MS SQL Server)
- **Normalized Database Schema** with proper relationships
- **Stored Procedures** for all CRUD operations
- **Indexes** for optimized queries
- **Soft Delete** functionality
- **Sample Data** for testing

## 📋 Prerequisites

- **Node.js** 18+ and npm
- **.NET 8 SDK**
- **SQL Server 2019+** or SQL Server Express
- **Visual Studio 2022** or **Visual Studio Code**
- **Angular CLI** 17+

## 🛠️ Installation & Setup

### 1. Database Setup

1. Open SQL Server Management Studio (SSMS)
2. Connect to your SQL Server instance
3. Execute the SQL scripts in order:
   ```sql
   Database/01_CreateDatabase.sql
   Database/02_CreateTables.sql
   Database/03_SeedData.sql
   Database/04_StoredProcedures_Employee.sql
   Database/05_StoredProcedures_Department.sql
   Database/06_StoredProcedures_Dashboard.sql
   ```

### 2. Backend Setup (.NET API)

1. Navigate to the API project directory:
   ```bash
   cd API/EmployeeManagementAPI
   ```

2. Update the connection string in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=EmployeeManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

4. Run the API:
   ```bash
   dotnet run
   ```

5. The API will be available at:
   - HTTPS: `https://localhost:7001`
   - HTTP: `http://localhost:5001`
   - Swagger UI: `https://localhost:7001/swagger`

### 3. Frontend Setup (Angular)

1. Navigate to the frontend directory:
   ```bash
   cd Frontend/employee-management-ui
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Update the API URL in `src/environments/environment.ts` if needed:
   ```typescript
   export const environment = {
     production: false,
     apiUrl: 'https://localhost:7001/api'
   };
   ```

4. Start the development server:
   ```bash
   npm start
   ```
   or
   ```bash
   ng serve
   ```

5. Open your browser and navigate to:
   ```
   http://localhost:4200
   ```

## 👤 Demo Credentials

Use these credentials to login and test different role permissions:

| Role | Email | Password |
|------|-------|----------|
| **Admin** | admin@company.com | Password123! |
| **Manager** | sarah.manager@company.com | Password123! |
| **Employee** | mike.johnson@company.com | Password123! |

## 🔑 Role Permissions

### Admin
- Full access to all features
- Create, Read, Update, Delete employees
- Create, Read, Update, Delete departments
- View dashboard and analytics

### Manager
- View all employees
- View and manage departments
- View dashboard and analytics
- Cannot create or delete employees

### Employee
- View dashboard (limited)
- View departments
- View own profile

## 📊 API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/refresh-token` - Refresh JWT token

### Employees
- `GET /api/employees` - Get all employees (Admin, Manager)
- `GET /api/employees/{id}` - Get employee by ID
- `POST /api/employees` - Create employee (Admin)
- `PUT /api/employees/{id}` - Update employee (Admin)
- `DELETE /api/employees/{id}` - Delete employee (Admin)
- `GET /api/employees/search?term={term}` - Search employees

### Departments
- `GET /api/departments` - Get all departments
- `GET /api/departments/{id}` - Get department by ID
- `POST /api/departments` - Create department (Admin)
- `PUT /api/departments/{id}` - Update department (Admin)
- `DELETE /api/departments/{id}` - Delete department (Admin)
- `GET /api/departments/{id}/employees` - Get department employees

### Dashboard
- `GET /api/dashboard/stats` - Get dashboard statistics
- `GET /api/dashboard/employees-by-department` - Chart data
- `GET /api/dashboard/employees-by-role` - Chart data
- `GET /api/dashboard/salary-distribution` - Chart data
- `GET /api/dashboard/recent-hires` - Recent hires list
- `GET /api/dashboard/monthly-hiring-trend` - Hiring trend data

## 🗄️ Database Schema

### Tables

#### Employees
- EmployeeId (PK, Identity)
- FirstName, LastName, Email (Unique), Phone
- DepartmentId (FK), RoleId (FK)
- PasswordHash, DateOfBirth, HireDate, Salary
- IsActive, CreatedDate, ModifiedDate

#### Departments
- DepartmentId (PK, Identity)
- DepartmentName (Unique), Description
- ManagerId (FK to Employees)
- IsActive, CreatedDate, ModifiedDate

#### Roles
- RoleId (PK, Identity)
- RoleName (Unique), Description
- IsActive, CreatedDate

#### RefreshTokens
- TokenId (PK, Identity)
- EmployeeId (FK), Token, ExpiryDate
- IsRevoked, CreatedDate

## 🏗️ Project Structure

```
EmployeeManagementSystem/
├── Database/
│   ├── 01_CreateDatabase.sql
│   ├── 02_CreateTables.sql
│   ├── 03_SeedData.sql
│   ├── 04_StoredProcedures_Employee.sql
│   ├── 05_StoredProcedures_Department.sql
│   └── 06_StoredProcedures_Dashboard.sql
│
├── API/
│   └── EmployeeManagementAPI/
│       ├── Controllers/
│       ├── Services/
│       ├── Models/
│       ├── DTOs/
│       ├── Program.cs
│       └── appsettings.json
│
└── Frontend/
    └── employee-management-ui/
        └── src/
            └── app/
                ├── components/
                ├── services/
                ├── models/
                ├── guards/
                └── interceptors/
```

## 🔒 Security Features

- **JWT Authentication** with secure token generation
- **BCrypt Password Hashing** for secure password storage
- **Role-Based Authorization** at API and UI levels
- **HTTP-Only Cookies** support for refresh tokens
- **CORS Configuration** for cross-origin requests
- **SQL Injection Prevention** through stored procedures and parameterized queries
- **Input Validation** on both client and server sides

## 📈 Dashboard Features

- **Real-time Statistics**: Total employees, departments, average salary, new hires
- **Interactive Charts**:
  - Pie chart: Employees by department
  - Doughnut chart: Employees by role
  - Bar chart: Salary distribution
- **Recent Hires List**: Latest 5 employees hired
- **Responsive Design**: Mobile-friendly layout

## 🧪 Testing

### API Testing
Use Swagger UI at `https://localhost:7001/swagger` to test API endpoints.

### Frontend Testing
```bash
cd Frontend/employee-management-ui
ng test
```

## 🚀 Deployment

### Backend Deployment
1. Publish the .NET API:
   ```bash
   dotnet publish -c Release -o ./publish
   ```
2. Deploy to IIS, Azure App Service, or any hosting platform

### Frontend Deployment
1. Build for production:
   ```bash
   ng build --configuration production
   ```
2. Deploy the `dist/` folder to any static hosting service

### Database Deployment
- Execute SQL scripts on production SQL Server
- Update connection strings in `appsettings.json`

## 🛠️ Technologies Used

### Backend
- .NET 8.0
- ASP.NET Core Web API
- Dapper (Micro ORM)
- BCrypt.Net
- System.IdentityModel.Tokens.Jwt
- Swashbuckle (Swagger)

### Frontend
- Angular 17
- Angular Material 17
- RxJS
- Chart.js & ng2-charts
- TypeScript
- SCSS

### Database
- Microsoft SQL Server
- T-SQL Stored Procedures

## 📝 License

This project is for educational and demonstration purposes.

## 👨‍💻 Author

Created as part of the 30-Day Challenge project.

## 🤝 Contributing

Feel free to fork this project and submit pull requests for improvements.

## 📞 Support

For issues and questions, please create an issue in the repository.

---

**Happy Coding! 🎉**
