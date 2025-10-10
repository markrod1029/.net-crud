@echo off
echo Resetting database...

dotnet ef database drop --force
dotnet ef migrations add InitialCreate --output-dir Data/Migrations
dotnet ef database update

echo Database reset completed!
pause