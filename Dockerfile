# Build and run the Booking Management API in a container (used by Render).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY BookingManagementService/BookingManagementService.csproj BookingManagementService/
RUN dotnet restore BookingManagementService/BookingManagementService.csproj

COPY BookingManagementService/ BookingManagementService/
RUN dotnet publish BookingManagementService/BookingManagementService.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Render routes traffic to port 10000 by default
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "BookingManagementService.dll"]
