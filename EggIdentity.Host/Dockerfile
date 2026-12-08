FROM mcr.microsoft.com/dotnet/aspnet:11.0.1
ARG BUILD_SHA
ENV GIT_SHA=$BUILD_SHA
WORKDIR /app
COPY . .

EXPOSE 8090
ENTRYPOINT ["dotnet", "EggIdentity.Host.dll"]
