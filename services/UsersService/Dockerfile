FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY services/UsersService/UsersService.csproj services/UsersService/
RUN dotnet restore services/UsersService/UsersService.csproj
COPY services/UsersService/ services/UsersService/
RUN dotnet publish services/UsersService/UsersService.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "UsersService.dll"]
