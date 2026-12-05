# Build the React app
FROM node:22 AS frontend
WORKDIR /src/Quoties.FE
COPY Quoties.FE/package*.json ./
RUN npm ci
COPY Quoties.FE/ ./
RUN npm run build

# Build the .NET app
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY QuotesProject.csproj ./
RUN dotnet restore
COPY . .
COPY --from=frontend /src/wwwroot/app ./wwwroot/app
RUN dotnet publish -c Release -o /app --no-restore

# Image
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "QuotesProject.dll"]
