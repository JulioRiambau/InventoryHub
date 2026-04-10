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