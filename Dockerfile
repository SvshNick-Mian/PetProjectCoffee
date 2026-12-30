FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src 

COPY ["PetProjectCoffe/PetProjectCoffe.csproj", "PetProjectCoffe/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]

RUN dotnet restore "PetProjectCoffe/PetProjectCoffe.csproj"

COPY . .
WORKDIR "/src/PetProjectCoffe"
RUN dotnet publish "PetProjectCoffe.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS final
WORKDIR /app
EXPOSE 8080


COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PetProjectCoffe.dll"]