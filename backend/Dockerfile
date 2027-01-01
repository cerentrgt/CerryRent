FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish WebAPI -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
# Resim yüklenebilsin diye dosyalar, uygulamayı çalıştıran kullanıcıya verilir.
COPY --from=build --chown=$APP_UID /app .
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "WebAPI.dll"]
