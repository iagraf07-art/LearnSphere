FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY services/AiTeacherService/AiTeacherService.csproj services/AiTeacherService/
RUN dotnet restore services/AiTeacherService/AiTeacherService.csproj
COPY services/AiTeacherService/ services/AiTeacherService/
RUN dotnet publish services/AiTeacherService/AiTeacherService.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AiTeacherService.dll"]
