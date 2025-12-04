# BankApi – Prueba técnica Backend .NET

Proyecto de API bancaria desarrollada con **ASP.NET Core 8**, **Entity Framework Core 8** y **SQLite**.

## Funcionalidad

La API permite:

- Crear perfil de cliente.
- Crear cuenta bancaria asociada a un cliente.
- Consultar el saldo de una cuenta.
- Registrar transacciones de:
  - Depósito.
  - Retiro (con validación de fondos).
- Consultar el historial de transacciones de una cuenta.
- Aplicar intereses mensuales al saldo de una cuenta (lógica probada mediante tests unitarios).

## Arquitectura

- `Domain/`
  - `Customer`, `Account`, `Transaction`, `TransactionType`.
- `Infrastructure/`
  - `BankDbContext` (EF Core + SQLite).
- `Services/`
  - `CustomerService`, `AccountService`, `TransactionService`, `InterestService`.
- `Controllers/`
  - `CustomersController`, `AccountsController`, `TransactionsController`.

Se usa **inyección de dependencias** para registrar los servicios y el `DbContext` en `Program.cs`.

## Base de datos

Se utiliza **SQLite** con conexión:

```
"ConnectionStrings": {
  "DefaultConnection": "Data Source=bank.db"
}
```

## Instrucciones de Ejecución del Proyecto

Luego de clonar la carpeta del proyecto se debe:

1. Abrir una terminal en la carpeta del proyecto API:
```
cd BankApi
```

2. Ejecutar la aplicación:
```
dotnet run
```

3. Abrir el navegador y acceder a swagger
```
https://localhost:xxxx/swagger
```
*Nota: El "xxxx" corresponde al puerto que aparece en consola al ejecutar el dotnet run.
	   Desde Swagger se pueden probar todos los endpoints del proyecto


## Instrucciones de Ejecución Pruebas Unitarias

1. Ir a la carpeta raíz de la solución:
```
cd /Banco/
```

2. Ejecutar todas las pruebas:
```
dotnet test
```

Si todo está correcto, se debería poder ver algo como:
```
9 pruebas ejecutadas, 9 correctas, 0 errores
```

Si se desea probar con datos diferentes, dirigirse a la ruta:
```
cd /Banco/BankApi.Tests/Services
```
y contendrá los archivos "AccountServiceTests.cs", "CustomerServiceTests.cs"
"InterestsServiceTests.cs" y "TransactionServiceTests.cs". Dentro de estos archivos,
se encuentra la variable "customer", el cual se pueden cambiar sus datos si se desean
probar datos diferentes.