## Create projects

dotnet new blazorwasm -n ClientApp
dotnet new webapi -n ServerApp

dotnet new sln -n FullStackSolution
dotnet sln FullStackSolution.slnx add ClientApp ServerApp

## First implementation

Up to activity number 3 had 2 projects that had to run separately. Used copilot to create each of these projects based on the instructions from the activities.

## Second implementation merging the projects

Asked copilot step by step guide to migrate into one project.
Before this changes did a commit to be able to reverse in case needed

1. Create a New Hosted Blazor WebAssembly Project
Open a terminal in your solution directory and run:
```powershell
dotnet new blazorwasm -o FullStackAppCombined --hosted
```
This creates a new solution folder FullStackAppCombined with three projects:

- FullStackAppCombined.Client (Blazor WebAssembly)
- FullStackAppCombined.Server (ASP.NET Core)
- FullStackAppCombined.Shared (for shared models)

Need to adjust the endpoint used in the frontend so it can reach the controller returning the products response

2. Move Your Existing Code
- Copy your code from ClientApp into FullStackAppCombined.Client.
- Copy your code from ServerApp into FullStackAppCombined.Server.
- Move any shared models (like Product, Category, etc.) into FullStackAppCombined.Shared and update namespaces.

3. Update References
- In both Client and Server projects, reference the Shared project for shared models.
- Update all using statements in your code to use the new namespaces.

4. Update API Endpoints
- In both Client and Server projects, reference the Shared project for shared models.
- Update all using statements in your code to use the new namespaces.

6. Test the Combined Project
- Open the new solution in Visual Studio or VS Code.
- Set FullStackAppCombined.Server as the startup project.
- Run the solution and verify both the client and server work together.

```powershell
cd FullStackAppCombined
dotnet run --project Server/FullStackAppCombined.Server.csproj
```

7. Clean Up
- Once everything works, you can remove the old ClientApp and ServerApp folders and update your solution file to only include the new projects.

## requested additional information to better understand

How it works:

- dotnet new blazorwasm: Creates a new Blazor WebAssembly project (client-side web app using C# and .NET).
- -o FullStackAppCombined: Puts the new project in a folder named FullStackAppCombined.
- --hosted: Adds an ASP.NET Core server project to host the Blazor WebAssembly app and a shared project for common code/models.
Result:
You get a solution with three projects:

- Client: The Blazor WebAssembly app (runs in the browser).
- Server: The ASP.NET Core backend (serves the client app and provides APIs).
- Shared: A class library for code/models shared between client and server.
Official documentation:

- [Blazor WebAssembly Hosted Template](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/webassembly?view=aspnetcore-7.0#hosted-deployment-with-aspnet-core)
- [dotnet new blazorwasm docs](https://learn.microsoft.com/dotnet/core/tools/dotnet-new-sdk-templates#blazorwasm)


1. Project Reference:
The Server project references the Client project. This means the server has access to the client’s build output.

2. Static Files Middleware:
In the Server project’s Program.cs, you’ll find code like:
```csharp
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
```

3. UseBlazorFrameworkFiles() tells ASP.NET Core to serve the Blazor WebAssembly client files from the wwwroot directory of the Client project.
UseStaticFiles() enables serving static files (like JS, CSS, images).
Fallback Routing:
Also in Program.cs:
```csharp
app.MapFallbackToFile("index.html");
```
This ensures that any route not handled by the server API will serve the client’s index.html, enabling client-side routing.

Build Output:
When you build the solution, the client’s published files are copied into the server’s wwwroot folder, so the server can serve them.

## Copilot usage

my approach is to go by small iterations asking for step by step guides so i can understand the procedure.

copilot helped with the entire process is also good to ask for references to be able to read the docs.