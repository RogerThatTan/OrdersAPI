# Testing APIs

Tests should be kept in a separate xUnit test project. This keeps the
production application clean and provides a dedicated environment for testing.

## 1. Add an xUnit Test Project

1. Open the solution in Visual Studio.
2. In **Solution Explorer**, right-click the solution.
3. Select **Add > New Project**.
4. Search for **xUnit Test Project**.
5. Select the xUnit template and click **Next**.
6. Enter a project name, such as `OrderAPI.Tests`.
7. Choose the location and target framework for the project.
8. Click **Create**.

The new test project will contain a separate test project file and the
dependencies required to run xUnit tests.

## 2. Add a Project Reference

The test project must reference the API project so that it can use the
application's classes and services.

1. In **Solution Explorer**, right-click `OrderAPI.Tests`.
2. Select **Add > Project Reference**.
3. Select `OrdersAPI` from the list.
4. Click **OK**.

The test project will now contain a project reference to `OrdersAPI`.

## 3. Install Required NuGet Packages

Open **Tools > NuGet Package Manager > Package Manager Console**, and run the
following commands from the test project directory:

```powershell
dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 10.0.7
dotnet add package AutoMapper --version 17.0.0
```

These packages are used for testing:

- `Microsoft.EntityFrameworkCore.InMemory` provides an in-memory database,
  allowing tests to run without a separate database server.
- `AutoMapper` supports mapping between request models and domain or response
  models in the tests.

The xUnit template should also include the required test runner packages. In
this project, the test project file will contain entries such as:

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="10.0.7" />
<PackageReference Include="AutoMapper" Version="17.0.0" />
```

## 4. Restore and Run the Tests

1. Restore the solution dependencies:

   ```powershell
   dotnet restore
   ```

2. Run all tests:

   ```powershell
   dotnet test
   ```

The test results will show how many tests passed or failed. A successful test
run confirms that the test project references the API project and that the
required NuGet packages are installed correctly.
