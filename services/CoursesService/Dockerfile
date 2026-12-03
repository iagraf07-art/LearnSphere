FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY services/CoursesService/CoursesService.csproj services/CoursesService/
RUN dotnet restore services/CoursesService/CoursesService.csproj
COPY services/CoursesService/ services/CoursesService/
RUN dotnet publish services/CoursesService/CoursesService.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CoursesService.dll"]
