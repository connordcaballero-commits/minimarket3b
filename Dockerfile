FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY *.csproj ./
RUN dotnet restore ./minimarket3b.csproj
COPY . ./
RUN dotnet publish ./minimarket3b.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 10000
ENV ASPNETCORE_ENVIRONMENT=Production
CMD ASPNETCORE_URLS=http://+:$PORT dotnet minimarket3b.dll