## Create projects

dotnet new blazorwasm -n ClientApp
dotnet new webapi -n ServerApp

dotnet new sln -n FullStackSolution
dotnet sln FullStackSolution.slnx add ClientApp ServerApp

## First implementation

Up to activity number 3 had 2 projects that had to run separately. Used copilot to create each of these projects based on the instructions from the activities.

## Second implementation merging the projects