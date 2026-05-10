FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Prakant.csproj", "./"]
RUN dotnet restore "Prakant.csproj"

COPY . .
RUN dotnet publish "Prakant.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV PORT=8080
EXPOSE 8080

ENTRYPOINT ["sh", "-c", "dotnet Prakant.dll --urls http://0.0.0.0:${PORT:-8080}"]
