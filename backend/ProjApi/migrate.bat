@echo off
echo Creating and running migrations...

dotnet ef migrations add InitialCreate --output-dir Data/Migrations
dotnet ef database update

echo Database migration completed!
echo API is ready to run with: dotnet run
pause