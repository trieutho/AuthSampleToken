# --- Build stage ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution
COPY AuthSampleToken.sln ./
COPY AuthSampleToken/*.csproj ./AuthSampleToken/

# Restore
#RUN dotnet restore AuthSampleToken/AuthSampleToken.csproj
WORKDIR /src/AuthSampleToken
RUN dotnet restore


# Copy the rest
#COPY AuthSampleToken/. ./AutheSampleToken/
COPY AuthSampleToken/. ./

# Publish
#RUN dotnet publish AuthSampleToken/AuthSampleToken.csproj -c Release -o /app/publish /p:UseAppHost=false
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false



# --- Runtime stage ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8088
ENV ASPNETCORE_URLS=http://+:8088

ENTRYPOINT ["dotnet", "AuthSampleToken.dll"]