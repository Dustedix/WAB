# Use Microsoft .NET 10 SDK for building
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["WAB.Backend.csproj", "./"]
RUN dotnet restore "WAB.Backend.csproj"

# Copy the remaining source code and publish
COPY . .
RUN dotnet publish "WAB.Backend.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Use .NET 10 ASP.NET runtime image for execution
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WAB.Backend.dll"]
