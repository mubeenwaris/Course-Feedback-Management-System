FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/Coursefeedback.Web.Host/Coursefeedback.Web.Host.csproj", "src/Coursefeedback.Web.Host/"]
COPY ["src/Coursefeedback.Web.Core/Coursefeedback.Web.Core.csproj", "src/Coursefeedback.Web.Core/"]
COPY ["src/Coursefeedback.Application/Coursefeedback.Application.csproj", "src/Coursefeedback.Application/"]
COPY ["src/Coursefeedback.Core/Coursefeedback.Core.csproj", "src/Coursefeedback.Core/"]
COPY ["src/Coursefeedback.EntityFrameworkCore/Coursefeedback.EntityFrameworkCore.csproj", "src/Coursefeedback.EntityFrameworkCore/"]
WORKDIR "/src/src/Coursefeedback.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/Coursefeedback.Web.Host", "src/Coursefeedback.Web.Host"]
COPY ["src/Coursefeedback.Web.Core", "src/Coursefeedback.Web.Core"]
COPY ["src/Coursefeedback.Application", "src/Coursefeedback.Application"]
COPY ["src/Coursefeedback.Core", "src/Coursefeedback.Core"]
COPY ["src/Coursefeedback.EntityFrameworkCore", "src/Coursefeedback.EntityFrameworkCore"]
WORKDIR "/src/src/Coursefeedback.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "Coursefeedback.Web.Host.dll"]
