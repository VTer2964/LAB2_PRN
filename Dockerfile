FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY Lab2Prn.slnx ./
COPY Lab2Prn.Api/Lab2Prn.Api.csproj Lab2Prn.Api/
COPY Lab2Prn.Services/Lab2Prn.Services.csproj Lab2Prn.Services/
COPY Lab2Prn.Repositories/Lab2Prn.Repositories.csproj Lab2Prn.Repositories/
COPY Lab2Prn.Models/Lab2Prn.Models.csproj Lab2Prn.Models/
RUN dotnet restore Lab2Prn.Api/Lab2Prn.Api.csproj
COPY . .
RUN dotnet publish Lab2Prn.Api/Lab2Prn.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Lab2Prn.Api.dll"]
