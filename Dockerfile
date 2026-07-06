FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY minimarket3b/*.csproj ./minimarket3b/
RUN dotnet restore ./minimarket3b/minimarket3b.csproj
COPY minimarket3b/. ./minimarket3b/
RUN dotnet publish ./minimarket3b/minimarket3b.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 10000
ENV ASPNETCORE_ENVIRONMENT=Production
CMD ASPNETCORE_URLS=http://+:$PORT dotnet minimarket3b.dll