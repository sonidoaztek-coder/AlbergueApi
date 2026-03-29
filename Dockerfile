FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["AlbergueApi.csproj", "./"]
RUN dotnet restore "AlbergueApi.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "AlbergueApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AlbergueApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "AlbergueApi.dll"]
