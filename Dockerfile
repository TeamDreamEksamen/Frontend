# Stage 1: Build Blazor WebAssembly
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Kopier projektfiler
COPY . .

# Restore dependencies
RUN dotnet restore

# Publish Frontend
RUN dotnet publish -c Release -o /app/publish

# Stage 2: NGINX
FROM nginx:alpine AS final

# Fjern standardindhold
RUN rm -rf /usr/share/nginx/html/*

# Kopier Blazor WebAssembly-filer
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html

# Eksponér port 80
EXPOSE 80

# Start NGINX
CMD ["nginx", "-g", "daemon off;"]
