FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["MicroServices/ProductService/ProductService.csproj", "MicroServices/ProductService/"]
COPY ["MicroServices/SharedKernel/SharedKernel.csproj", "MicroServices/SharedKernel/"]
RUN dotnet restore "MicroServices/ProductService/ProductService.csproj"
COPY . .
WORKDIR "/src/MicroServices/ProductService"
RUN dotnet build "ProductService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ProductService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProductService.dll"]
