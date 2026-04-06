FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/AuthRole.Api/AuthRole.Api.csproj", "AuthRole.Api/"]
COPY ["src/AuthRole.Application/AuthRole.Application.csproj", "AuthRole.Application/"]
COPY ["src/AuthRole.Domain/AuthRole.Domain.csproj", "AuthRole.Domain/"]
COPY ["src/AuthRole.Infrastructure/AuthRole.Infrastructure.csproj", "AuthRole.Infrastructure/"]
RUN dotnet restore "AuthRole.Api/AuthRole.Api.csproj"
COPY . .
WORKDIR "/src/src/AuthRole.Api"
RUN dotnet build "AuthRole.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AuthRole.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AuthRole.Api.dll"]
