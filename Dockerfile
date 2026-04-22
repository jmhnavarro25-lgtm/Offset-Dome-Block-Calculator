# --- Build stage -----------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY RoofBlockCalculator.csproj ./
RUN dotnet restore RoofBlockCalculator.csproj

COPY . ./
RUN dotnet publish RoofBlockCalculator.csproj -c Release -o /app/publish /p:UseAppHost=false

# --- Runtime stage ---------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./

# Render injects PORT; the app reads it in Program.cs.
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "RoofBlockCalculator.dll"]
